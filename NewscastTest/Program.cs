using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using MySqlConnector;

const string origin = "http://127.0.0.1:5080";
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(server => {
    server.Listen(IPAddress.Loopback, 5080);
    server.Limits.MaxRequestBodySize = 16384;
});
var app = builder.Build();
string[] paths = {
    Path.Combine(AppContext.BaseDirectory, "HaberturkAnakumandaTicker.exe.config"),
    Path.Combine(AppContext.BaseDirectory, "..", "HaberturkAnakumandaTicker.exe.config"),
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "HaberturkAnakumandaTicker", "App.config")
};
var config = paths.FirstOrDefault(File.Exists) ?? throw new FileNotFoundException("Anakumanda bağlantı dosyası bulunamadı.");
var cs = XDocument.Load(config).Descendants("connectionStrings").Elements("add")
    .Single(x => (string?)x.Attribute("name") == "HtTicker").Attribute("connectionString")!.Value;
var settings = new MySqlConnectionStringBuilder(cs);
if (settings.Server != "127.0.0.1" && settings.Server != "localhost")
    throw new InvalidOperationException("Prova sitesi yalnızca yerel MySQL kullanır.");
var page = typeof(Program).Assembly.GetManifestResourceStream("NewscastTest.index.html")!;
using var reader = new StreamReader(page);
var html = reader.ReadToEnd();
var layers = new Dictionary<string,string> {
    ["SonDakikaTicker"] = "BirazdanTicker", ["BirazdanTicker"] = "SonDakikaTicker",
    ["AzSonraLogolu"] = "AzSonraCanli", ["AzSonraCanli"] = "AzSonraLogolu",
};
app.Use(async (ctx,next) => {
    var r = ctx.Request;
    if (r.Host.Value != "127.0.0.1:5080" ||
        (r.Method == "POST" && (r.Headers.Origin != origin || !r.HasJsonContentType()))) {
        ctx.Response.StatusCode = 403;
        return;
    }
    ctx.Response.Headers.CacheControl = "no-store";
    ctx.Response.Headers.ContentSecurityPolicy = "default-src 'self'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; frame-ancestors 'none'; base-uri 'none'";
    try { await next(); }
    catch (MySqlException ex) {
        ctx.Response.StatusCode = 503;
        await ctx.Response.WriteAsJsonAsync(new { error = ex.Number == 1146 ?
            "Newscast tablosu bulunamadı. veritabani/5_newscast_demo.sql dosyasını çalıştırın." :
            "MySQL işlemi başarısız. Hata kodu " + ex.Number });
    }
});
app.MapGet("/", () => Results.Content(html, "text/html; charset=utf-8"));
app.MapGet("/api/desk", async () => {
    var ping = Signal(true);
    await using var db = new MySqlConnection(cs);
    await db.OpenAsync();
    var categories = await Rows(db,"SELECT id,title FROM categories WHERE is_active=1 ORDER BY sort_order,id");
    var states = await Rows(db,"SELECT sd_type,sd_value1,sd_value2,status FROM tbl_son_dakika_state WHERE is_debug=1 AND sd_type IN ('SonDakikaTicker','BirazdanTicker','KJSonDakika','AzSonraLogolu','AzSonraCanli') ORDER BY sd_type");
    var news = await Rows(db,@"SELECT m.id,m.text1,c.title,DATE_FORMAT(m.created_at,'%d.%m %H:%i') AS stamp,
        m.is_active FROM ticker_messages m JOIN categories c ON c.id=m.category_id
        WHERE m.message_type='MAIN' ORDER BY m.created_at DESC,m.id DESC LIMIT 30");
    return Results.Ok(new { categories, states, news, connected = await ping });
});
app.MapPost("/api/notify", async () => Results.Ok(new { notified = await Signal(false) }));
app.MapPost("/api/write", async (Edit edit) => {
    string key = edit.Type ?? "", text = (edit.Text ?? "").Trim(), bottom = (edit.Bottom ?? "").Trim();
    bool main = key == "MAIN", kj = key == "KJSonDakika", two = kj || key.StartsWith("AzSonra", StringComparison.Ordinal);
    if (!main && !kj && !layers.ContainsKey(key)) return Invalid("Geçersiz tür.");
    if (edit.Action != "on" && edit.Action != "off") return Invalid("İşlem seçin.");
    bool on = edit.Action == "on";
    if (on && (!Valid(text, kj ? 40 : 500) ||
        (two && bottom.Length != 0 && !Valid(bottom, kj ? 62 : 500))))
        return Invalid("Metni ve karakter sınırını kontrol edin.");
    await using var db = new MySqlConnection(cs);
    await db.OpenAsync();
    await using var tx = await db.BeginTransactionAsync();
    using var cmd = db.CreateCommand();
    cmd.Transaction = tx;
    if (main && on) {
        cmd.CommandText = @"INSERT INTO ticker_messages(message_type,category_id,text1,is_active)
            SELECT 'MAIN',id,@text,1 FROM categories WHERE id=@category AND is_active=1";
        cmd.Parameters.AddWithValue("@category", edit.Category);
        cmd.Parameters.AddWithValue("@text", text);
    } else if (main) {
        cmd.CommandText = "UPDATE ticker_messages SET is_active=0 WHERE message_type='MAIN' AND id=@id";
        cmd.Parameters.AddWithValue("@id", edit.Id);
    } else {
        if (on) {
            cmd.Parameters.AddWithValue("@key", key);
            if (!kj) {
                // Ana katmandaki iki isteği tek işlemde değiştir.
                cmd.CommandText = @"UPDATE tbl_son_dakika_state SET status=0
                    WHERE is_debug=1 AND sd_type IN (@key,@other) ORDER BY sd_type";
                cmd.Parameters.AddWithValue("@other", layers[key]);
                await cmd.ExecuteNonQueryAsync();
            }
            cmd.CommandText = @"UPDATE tbl_son_dakika_state SET status=1,sd_value1=@text,sd_value2=@bottom
                WHERE is_debug=1 AND sd_type=@key";
            cmd.Parameters.AddWithValue("@text", JsonSerializer.Serialize(new[]{text}));
            cmd.Parameters.AddWithValue("@bottom", two ? JsonSerializer.Serialize(new[]{bottom}) : DBNull.Value);
        } else {
            cmd.CommandText = "UPDATE tbl_son_dakika_state SET status=0 WHERE is_debug=1 AND sd_type=@key";
            cmd.Parameters.AddWithValue("@key", key);
        }
    }
    if (await cmd.ExecuteNonQueryAsync() != 1) return Invalid("Kayıt bulunamadı. Listeyi yenileyin.");
    await tx.CommitAsync();
    return Results.Ok(new { notified = await Signal(false) });
});
app.Run();

static bool Valid(string text, int max) => text.Length > 0 && text.Length <= max && !text.Any(char.IsControl);
static IResult Invalid(string error) => Results.BadRequest(new { error });

static async Task<List<object[]>> Rows(MySqlConnection db, string sql) {
    using var command = new MySqlCommand(sql, db);
    using var rows = await command.ExecuteReaderAsync();
    var result = new List<object[]>();
    while (await rows.ReadAsync()) {
        var row = new object[rows.FieldCount];
        for (int i=0; i<row.Length; i++) row[i] = rows.IsDBNull(i) ? "" : rows.GetValue(i);
        result.Add(row);
    }
    return result;
}

static async Task<bool> Signal(bool ping) {
    using var client = new TcpClient();
    using var timeout = new CancellationTokenSource(1500);
    try {
        await client.ConnectAsync(IPAddress.Loopback,5000,timeout.Token);
        using var wire = client.GetStream();
        await wire.WriteAsync(Encoding.ASCII.GetBytes(ping ? "NEWSCAST/1 PING\n" : "NEWSCAST/1 REFRESH\n"),timeout.Token);
        var expected = Encoding.ASCII.GetBytes(ping ? "PONG\n" : "QUEUED\n");
        var response = new byte[expected.Length];
        await wire.ReadExactlyAsync(response,timeout.Token);
        return response.SequenceEqual(expected);
    } catch (Exception ex) when (ex is SocketException or IOException or OperationCanceledException) { return false; }
}

record Edit(string? Type, string? Action, string? Text, string? Bottom, int? Category, int? Id);
