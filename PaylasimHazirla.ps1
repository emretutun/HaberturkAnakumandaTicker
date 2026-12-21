# Proje kökünden çalıştırın. Varsayılan olarak yalnızca geçici bir klasörde paket üretir.
[CmdletBinding()]
param([switch]$MasaustunuGuncelle)

$ErrorActionPreference = 'Stop'
$project = 'HaberturkAnakumandaTicker'
$app = Join-Path $PSScriptRoot $project
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (!$msbuild) { throw 'Visual Studio MSBuild bulunamadı.' }
& $msbuild (Join-Path $app "$project.csproj") /nologo /v:minimal /t:Rebuild /p:Configuration=Release /warnaserror
if ($LASTEXITCODE -ne 0) { throw 'Release derlenemedi. Önce Visual Studio ile NuGet paketlerini geri yükleyin.' }

$release = Join-Path $app 'bin\Release'
$stamp = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N').Substring(0,8)
$stage = Join-Path ([IO.Path]::GetTempPath()) "HT-Paylasim-$stamp"
$bin = Join-Path $stage 'derlenmis_uygulama'
$source = Join-Path $stage 'kod'
$copy = Join-Path $source $project
$archive = 'HT_Anakumanda_Kullanim.zip'
New-Item -ItemType Directory -Path $stage, $bin, $source, $copy | Out-Null

# Paket kişisel bağlantı bilgilerini içerir.
Get-ChildItem -LiteralPath $release -File -Filter '*.dll' | Copy-Item -Destination $bin
Copy-Item -LiteralPath (Join-Path $release "$project.exe") -Destination $bin
Copy-Item -LiteralPath (Join-Path $release "$project.exe.config") -Destination (Join-Path $bin "$project.exe.config")
$web = Join-Path $PSScriptRoot 'NewscastTest'
$webBin = Join-Path $bin 'NewscastTest'
& dotnet publish (Join-Path $web 'NewscastTest.csproj') -c Release -o $webBin --no-restore --nologo
if ($LASTEXITCODE -ne 0 -or !(Test-Path (Join-Path $webBin 'NewscastTest.exe'))) {
    throw 'Prova sitesi derlenemedi. Önce dotnet restore NewscastTest çalıştırın.'
}
$webSource = New-Item -ItemType Directory -Path (Join-Path $source 'NewscastTest')
$webProperties = New-Item -ItemType Directory -Path (Join-Path $webSource.FullName 'Properties')
Copy-Item -LiteralPath (Join-Path $web 'Properties\launchSettings.json') -Destination $webProperties.FullName
foreach ($file in 'Program.cs','NewscastTest.csproj','index.html') {
    Copy-Item -LiteralPath (Join-Path $web $file) -Destination $webSource.FullName
}
foreach ($name in 'ILK_OKU.txt', 'ht_ticker_db.sql', 'bist_demo.sql', 'newscast_demo.sql', 'BILGI_GEREKENLER.md') {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $stage
}

# Projede kullanılan kaynaklar, testler ve çözüm. Kişisel IDE klasörleri ile bin/obj dışarıda kalır.
foreach ($name in '.editorconfig', '.gitattributes', '.gitignore', "$project.slnx", 'BILGI_GEREKENLER.md',
        'README.md', 'ILK_OKU.txt', 'ht_ticker_db.sql', 'bist_demo.sql', 'newscast_demo.sql', 'PaylasimHazirla.ps1') {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $source
}
$newTests = New-Item -ItemType Directory -Path (Join-Path $source 'tests')
Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'tests') -File |
    Where-Object { $_.Extension -in '.cs','.ps1' } | Copy-Item -Destination $newTests.FullName
foreach ($folder in '.', 'Data', 'Models', 'Properties', 'UI', 'Viz', 'lib') {
    $target = Join-Path $copy $folder
    if ($folder -ne '.') { New-Item -ItemType Directory -Path $target | Out-Null }
    Get-ChildItem -LiteralPath (Join-Path $app $folder) -File |
        Where-Object { $_.Extension -in '.cs','.csproj','.resx','.settings','.manifest' -or $_.Name -eq 'Interop.VIZTICKERLib.dll' } |
        Copy-Item -Destination $target
}
Copy-Item -LiteralPath (Join-Path $app 'App.config') -Destination (Join-Path $copy 'App.config')
$items = ([xml](Get-Content -LiteralPath (Join-Path $copy "$project.csproj") -Raw)).Project.ItemGroup
foreach ($item in @($items.Compile) + @($items.EmbeddedResource) + @($items.None)) {
    if ($item.Include -and !(Test-Path -LiteralPath (Join-Path $copy $item.Include) -PathType Leaf)) {
        throw "Eksik proje dosyası $($item.Include)"
    }
}
foreach ($name in "$project.exe","$project.exe.config",'MySql.Data.dll','Interop.VIZTICKERLib.dll') {
    if (!(Test-Path -LiteralPath (Join-Path $bin $name) -PathType Leaf)) { throw "Eksik dosya $name" }
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
$zipPath = Join-Path $stage $archive
$zip = [IO.Compression.ZipFile]::Open($zipPath, 'Create')
try {
    foreach ($file in Get-ChildItem -LiteralPath $bin -File) {
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $file.FullName, "derlenmis_uygulama/$($file.Name)") | Out-Null
    }
    foreach ($file in Get-ChildItem -LiteralPath $webBin -File) {
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $file.FullName, "derlenmis_uygulama/NewscastTest/$($file.Name)") | Out-Null
    }
    foreach ($name in 'ILK_OKU.txt', 'ht_ticker_db.sql', 'bist_demo.sql', 'newscast_demo.sql') {
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $stage $name), $name) | Out-Null
    }
} finally { $zip.Dispose() }

if (!$MasaustunuGuncelle) {
    Write-Output $stage
    return
}

# Sadece oluşturduğumuz sekiz öğeyi değiştir. VIA arşivlerine ve analizlere dokunma.
$desktop = [Environment]::GetFolderPath('DesktopDirectory')
$root = Join-Path $desktop 'htanakumanda'
if ($PSScriptRoot.StartsWith($root + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Güncellemeyi Masaüstündeki kopyadan değil, asıl proje klasöründen başlatın.'
}
$backup = Join-Path $env:LOCALAPPDATA "$project\Yedekler\$stamp"
New-Item -ItemType Directory -Path $backup | Out-Null
if (!(Test-Path -LiteralPath $root)) { New-Item -ItemType Directory -Path $root | Out-Null }
$names = @('derlenmis_uygulama','kod','ILK_OKU.txt','ht_ticker_db.sql', 'bist_demo.sql', 'newscast_demo.sql','BILGI_GEREKENLER.md',$archive)
foreach ($path in $stage,$root,$backup) {
    $dir = Get-Item -LiteralPath $path -Force
    if (!$dir.PSIsContainer -or ($dir.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        $dir.FullName -ne [IO.Path]::GetFullPath($path)) { throw "Hedef dizin doğrulanamadı $path" }
}
function Move-ShareItem([string]$From, [string]$To, [string]$Name) {
    if ($Name -notin $names -or $From -notin $stage,$root,$backup -or $To -notin $stage,$root,$backup) {
        throw 'Geçersiz paket yolu.'
    }
    $item = Get-Item -LiteralPath (Join-Path $From $Name) -Force
    $dest = [IO.Path]::GetFullPath((Join-Path $To $Name))
    if ((Split-Path -Parent $item.FullName) -ne $From -or (Split-Path -Parent $dest) -ne $To -or
        ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -or (Test-Path -LiteralPath $dest)) {
        throw "Taşıma yolu doğrulanamadı $Name"
    }
    Move-Item -LiteralPath $item.FullName -Destination $dest
}
$saved = @()
$installed = @()
try {
    foreach ($name in $names) {
        if (Test-Path -LiteralPath (Join-Path $root $name)) {
            Move-ShareItem $root $backup $name
            $saved += $name
        }
        Move-ShareItem $stage $root $name
        $installed += $name
    }
} catch {
    foreach ($name in $installed) { Move-ShareItem $root $stage $name }
    foreach ($name in $saved) { Move-ShareItem $backup $root $name }
    throw
}
Write-Output "Önceki sürüm $backup"
Write-Output (Join-Path $root $archive)
