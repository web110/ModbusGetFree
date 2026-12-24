param([Parameter(Mandatory, Position=0)]
    [ValidatePattern('^[\p{L}\p{Nd}][\p{L}\p{Nd}_-]{0,63}$')][string]$Name)
$ErrorActionPreference = 'Stop'
$dir = Join-Path $PSScriptRoot 'docs/requirements'
$fields = @(Get-Content "$dir/README.md" -Encoding UTF8 | Where-Object { $_ -match '^- .+?：' })
if ($fields.Count -lt 19) { throw 'Incomplete requirement template' }
$today = Get-Date
$id = 'REQ-' + $today.ToString('yyyyMMdd') + '-' + $Name
$path = Join-Path $dir "$id.md"
$lines = @("# $id", '')
foreach ($field in $fields) {
    $key = $field.Split('：')[0]
    $value = switch ($key) {
        '- 编号及名称' { $id }
        '- 提出日期' { $today.ToString('yyyy-MM-dd') }
        '- 状态' { '待确认' }
        default { '待填写' }
    }
    $lines += $key + '：' + $value
}
$stream = [IO.File]::Open($path, 'CreateNew', 'Write', 'None')
try {
    $writer = [IO.StreamWriter]::new($stream, [Text.UTF8Encoding]::new($true))
    try { $writer.WriteLine(($lines -join [Environment]::NewLine)) } finally { $writer.Dispose() }
} finally { $stream.Dispose() }
Write-Output $path
