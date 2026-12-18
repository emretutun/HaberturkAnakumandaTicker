$ErrorActionPreference = 'Stop'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (!$msbuild) { throw 'Visual Studio MSBuild bulunamadı.' }
$csc = Join-Path (Split-Path $msbuild) 'Roslyn\csc.exe'
$app = Join-Path (Split-Path $PSScriptRoot) 'HaberturkAnakumandaTicker'
$project = Join-Path $app 'HaberturkAnakumandaTicker.csproj'
& $msbuild $project /nologo /v:minimal /p:Configuration=Debug
if ($LASTEXITCODE -ne 0) { throw 'Debug derlemesi başarısız.' }

# Ana programı ve yönetici manifestini çalıştırmadan aynı kaynakları test başlangıç noktasıyla derle.
$out = Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$items = ([xml](Get-Content -LiteralPath $project -Raw)).Project.ItemGroup
$sources = @($items.Compile |
    Where-Object { $_.Include } | ForEach-Object { Join-Path $app $_.Include })
$sources += (Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs').FullName
$references = foreach ($name in 'MySql.Data.dll', 'Interop.VIZTICKERLib.dll') {
    Copy-Item -LiteralPath (Join-Path $app "bin\Debug\$name") -Destination $out
    "/reference:$(Join-Path $out $name)"
}
$framework = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
$references += @('mscorlib') + @($items.Reference.Include | Where-Object { $_ -and $_ -ne 'Interop.VIZTICKERLib' }) |
    ForEach-Object { "/reference:$(Join-Path $framework "$_.dll")" }
$exe = Join-Path $out 'OfflineTests.exe'
& $csc /nologo /noconfig /nostdlib /target:exe /platform:x86 /main:OfflineTests "/out:$exe" @references @sources
if ($LASTEXITCODE -ne 0) { throw 'Test derlemesi başarısız.' }
& $exe
if ($LASTEXITCODE -ne 0) { throw 'Çevrimdışı testlerde hata var.' }
