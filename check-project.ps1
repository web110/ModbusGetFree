param([ValidatePattern('^[a-fA-F0-9]{40}$')][string]$Base, [switch]$RunTests)
$ErrorActionPreference = 'Stop'
function Invoke-ProjectGit {
    $result = & git -c core.quotepath=false @args
    if ($LASTEXITCODE -ne 0) { throw "Git failed: $args" }
    $result
}
Push-Location $PSScriptRoot
try {
    if ($Base) {
        $head = Invoke-ProjectGit rev-parse HEAD
        $baseline = $Base
        if (Invoke-ProjectGit status --porcelain) { throw 'CI requires a clean checkout' }
        $delta = @($Base,$head)
    } else {
        $baseline = Invoke-ProjectGit rev-parse HEAD
        $delta = @('--cached',$baseline)
        if (Invoke-ProjectGit diff --name-only -- src assets tests '*.ps1' docs/requirements docs/releases Release/RTUDesk.exe RTUDesk.exe) {
            throw 'Unstaged project changes: review and stage intended files first'
        }
    }
    $paths = @(Invoke-ProjectGit diff --name-only --no-renames @delta --)
    if (!$paths.Count) { throw 'No changes to check' }
    # Allow removing a previously tracked preferences file without admitting personal data.
    $incoming = @(Invoke-ProjectGit diff --name-only --no-renames --diff-filter=d @delta --)
    if ($incoming -match '(^|/)preferences\.xml$|^tests/run/|_Codex_.*\.txt$') { throw 'Personal or generated files in change set' }
    $reqs = @($paths | Where-Object { $_ -match '^docs/requirements/[^/]+\.md$' -and
        $_ -notmatch '/(README|PLAN-.*)\.md$' -and (Test-Path -LiteralPath $_) })
    # README screenshots ship with the documentation and do not change the executable.
    $guideImage = '^(?:Release/)?assets/screenshots/main-window-(?:de|en|es|fr|ja|ko|pl|pt|ru|zh-CN)\.png$'
    $screenshots = $paths -match $guideImage
    $software = ($paths -notmatch $guideImage) -match '^(src/|assets/|(?:Release/)?RTUDesk\.exe$)'
    if (($software -or $screenshots -or ($paths -match '^(tests/|[^/]+\.ps1$|\.github/workflows/)')) -and !$reqs.Count) {
        throw 'Missing changed requirement'
    }
    $fields = @(Get-Content docs/requirements/README.md -Encoding UTF8 | Where-Object { $_ -match '^- .+?：' })
    if ($fields.Count -lt 19) { throw 'Incomplete template' }
    foreach ($req in $reqs) {
        $id = [IO.Path]::GetFileNameWithoutExtension($req)
        if ($id -cnotmatch '^REQ-(\d{8})-[\p{L}\p{Nd}][\p{L}\p{Nd}_-]{0,63}$') { throw "Invalid name: $req" }
        $date = [datetime]::ParseExact($Matches[1], 'yyyyMMdd', [cultureinfo]::InvariantCulture)
        $lines = Get-Content -LiteralPath $req -Encoding UTF8
        foreach ($field in $fields) {
            $prefix = $field.Split('：')[0] + '：'
            $items = @($lines | Where-Object { $_.StartsWith($prefix) })
            if ($items.Count -ne 1) { throw "Missing or duplicate: $req $prefix" }
            $value = $items[0].Substring($prefix.Length).Trim()
            if (!$value -or $value -match '^(待填写|待实现|待执行|TODO|TBD)[。.]?$') { throw "Incomplete: $req $prefix" }
            if ($prefix -eq '- 编号及名称：' -and !$value.StartsWith($id)) { throw "Wrong ID: $req" }
            if ($prefix -eq '- 提出日期：' -and $value -ne $date.ToString('yyyy-MM-dd')) { throw "Wrong date: $req" }
        }
    }
    if ($software) {
        $previous = (Invoke-ProjectGit show "${baseline}:src/AppBrand.cs") -join "`n"
        if ($previous -notmatch 'const string Version\s*=\s*"(\d+\.\d+)"') { throw 'Missing baseline version' }
        $old = [version]$Matches[1]
        $current = Get-Content src/AppBrand.cs -Raw -Encoding UTF8
        if ($current -notmatch 'const string Version\s*=\s*"(\d+\.\d+)"' -or [version]$Matches[1] -le $old) { throw 'Version must increase' }
        if ($paths -notcontains "docs/releases/v$($Matches[1]).md") { throw 'Release notes must change' }
    }
    if ($software -or $screenshots) {
        & ./verify-release.ps1 -RepositoryOnly:([bool]$Base)
    }
    if ($RunTests) {
        if (!$Base) { throw 'Use -RunTests in a clean CI checkout with -Base; tests rebuild binaries' }
        & ./test.ps1
        & ./test-ui-regression.ps1
        & ./test-updates.ps1
        & ./make-update-package.ps1
        & ./verify-release.ps1
    }
    Write-Output "Project checks passed: $($paths.Count) paths, $($reqs.Count) requirements"
} finally { Pop-Location }
