param([switch]$RepositoryOnly, [string]$Tag)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$brand = Get-Content "$root/src/AppBrand.cs" -Raw -Encoding UTF8
if ($brand -notmatch 'const string Version\s*=\s*"(\d+\.\d+)"') { throw 'Missing display version' }
$v = $Matches[1]
if ($Tag -and $Tag -cne "v$v") { throw "Expected tag v$v" }
$source = Get-Content "$root/src/UpdateService.cs" -Raw -Encoding UTF8
foreach ($attr in 'AssemblyVersion','AssemblyFileVersion') {
    if (!$source.Contains($attr + '("' + $v + '.0.0")')) { throw "Wrong $attr" }
}
if (!(Get-Content "$root/docs/releases/v$v.md" -Raw -Encoding UTF8).Trim()) { throw 'Missing release notes' }
$exe = "$root/ModbusGetFree.exe"
$hash = (Get-FileHash $exe).Hash
if ([Reflection.AssemblyName]::GetAssemblyName($exe).Version.ToString() -ne "$v.0.0" -or
    [Diagnostics.FileVersionInfo]::GetVersionInfo($exe).FileVersion -ne "$v.0.0") { throw 'EXE version mismatch' }
$files = @('ModbusGetFree.exe','LICENSE','UPDATES.md')
$files += @(Get-ChildItem $root -Filter 'README*.md' -File | ForEach-Object Name)
foreach ($file in $files) {
    if ((Get-FileHash "$root/$file").Hash -ne (Get-FileHash "$root/Release/$file").Hash) { throw "Portable mismatch: $file" }
}
Write-Output "Portable v$v SHA256 $hash"
if ($RepositoryOnly) { return }
Add-Type -AssemblyName System.IO.Compression.FileSystem
$package = "$root/Release/ModbusGetFree-update.zip"
$zip = [IO.Compression.ZipFile]::OpenRead($package)
try {
    $files += @(Get-ChildItem "$root/assets" -File -Recurse | Where-Object Extension -in '.png','.ico','.svg' |
        ForEach-Object { $_.FullName.Substring($root.Length + 1).Replace('\','/') })
    $expected = @{}
    foreach ($file in $files) { $expected[$file] = $true }
    foreach ($entry in $zip.Entries) {
        $name = $entry.FullName
        if (!$expected.ContainsKey($name)) { throw "Unexpected or duplicate ZIP entry: $name" }
        $expected.Remove($name)
        $stream = $entry.Open()
        try { $actual = (Get-FileHash -InputStream $stream).Hash } finally { $stream.Dispose() }
        if ($actual -ne (Get-FileHash -LiteralPath "$root/$name").Hash) { throw "ZIP mismatch: $name" }
    }
    if ($expected.Count) { throw "Missing ZIP entries: $($expected.Keys -join ', ')" }
} finally { $zip.Dispose() }
Write-Output "Package verified: $((Get-FileHash $package).Hash)"
