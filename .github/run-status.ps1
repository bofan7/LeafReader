# Prints the jobs and current steps of a GitHub Actions run (development helper).
param([Parameter(Mandatory)][string]$Run, [string]$Repo = 'bofan7/LeafReader')
$json = gh run view $Run --repo $Repo --json status,conclusion,jobs | ConvertFrom-Json
"run: $($json.status) $($json.conclusion)"
foreach ($j in $json.jobs) {
    $now = ($j.steps | Where-Object { $_.status -eq 'in_progress' -or $_.conclusion -eq 'failure' } | ForEach-Object { $_.name }) -join ', '
    "  $($j.name): $($j.status) $($j.conclusion)  $now"
}
