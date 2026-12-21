using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HaberturkAnakumandaTicker.Data
{
    // Tek bağlantıda tek kısa satır. Ağdan haber metni, SQL veya Viz komutu alınmaz.
    internal sealed class NewscastTcp : IDisposable
    {
        internal const int Port = 5000;
        private readonly TcpListener _server;
        private readonly Func<bool> _enqueue;
        private volatile bool _closed;
        private int _clients;

        internal NewscastTcp(Func<bool> enqueue, int port = Port)
        {
            _enqueue = enqueue;
            _server = new TcpListener(IPAddress.Loopback, port);
            _server.ExclusiveAddressUse = true;
            _server.Start(16);
            BoundPort = ((IPEndPoint)_server.LocalEndpoint).Port;
            _ = AcceptAsync();
        }

        internal int BoundPort { get; }

        private async Task AcceptAsync()
        {
            while (!_closed)
            {
                try
                {
                    var client = await _server.AcceptTcpClientAsync().ConfigureAwait(false);
                    if (_closed || Volatile.Read(ref _clients) >= 16) { client.Dispose(); continue; }
                    Interlocked.Increment(ref _clients);
                    _ = HandleAsync(client);
                }
                catch (ObjectDisposedException) { return; }
                catch (SocketException) { if (!_closed) await Task.Delay(250).ConfigureAwait(false); }
                catch (InvalidOperationException) when (_closed) { return; }
            }
        }

        private async Task HandleAsync(TcpClient client)
        {
            try
            {
                using (client)
                using (var deadline = new Timer(_ => client.Close(), null, 2000, Timeout.Infinite))
                using (var stream = client.GetStream())
                {
                    byte[] data = new byte[64];
                    int used = 0;
                    while (used < data.Length)
                    {
                        int n = await stream.ReadAsync(data, used, data.Length - used).ConfigureAwait(false);
                        if (n == 0 || _closed) return;
                        used += n;
                        if (Array.IndexOf(data, (byte)10, 0, used) < 0) continue;
                        string line = Encoding.ASCII.GetString(data, 0, used).TrimEnd('\r','\n');
                        string reply = line == "NEWSCAST/1 PING" ? "PONG" :
                            line == "NEWSCAST/1 REFRESH" ? (_enqueue() ? "QUEUED" : "OFF") : "INVALID";
                        var bytes = Encoding.ASCII.GetBytes(reply + "\n");
                        await stream.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
                        return;
                    }
                }
            }
            catch (IOException) { }
            catch (SocketException) { }
            catch (InvalidOperationException) { }
            finally { Interlocked.Decrement(ref _clients); }
        }

        public void Dispose()
        {
            _closed = true;
            _server.Stop();
        }
    }
}
