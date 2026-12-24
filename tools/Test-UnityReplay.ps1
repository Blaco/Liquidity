[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string] $UnityEditor
)

$ErrorActionPreference = 'Stop'
$UnityEditor = (Resolve-Path -LiteralPath $UnityEditor).Path
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'unity'
$log = Join-Path $project 'Logs/LiquidityParity.log'
$report = Join-Path $project 'Logs/LiquidityUnityReplay.txt'
New-Item -ItemType Directory -Path (Split-Path -Parent $log) -Force | Out-Null
if (Test-Path -LiteralPath $report) { Remove-Item -LiteralPath $report }

Push-Location -LiteralPath $root
try {
    dotnet build Liquidity.sln --configuration Release --nologo
    if ($LASTEXITCODE -ne 0) { throw 'The .NET build failed.' }
    $cli = dotnet run --project src/Liquidity.Cli --configuration Release --no-build -- demo
    if ($LASTEXITCODE -ne 0) { throw 'The CLI replay failed.' }

    $arguments = "-batchmode -nographics -quit -projectPath `"$project`" " +
        "-executeMethod Liquidity.Editor.BoardBuild.WriteReplay -liquidityReplayReport `"$report`" -logFile `"$log`""
    $editor = Start-Process -FilePath $UnityEditor -ArgumentList $arguments -WindowStyle Hidden -Wait -PassThru
    if ($editor.ExitCode -ne 0 -or !(Test-Path -LiteralPath $report)) {
        throw "Unity replay verification failed. See $log"
    }

    $actual = Get-Content -LiteralPath $report
    if (($cli -join "`n").TrimEnd() -cne ($actual -join "`n").TrimEnd()) {
        $difference = Compare-Object -ReferenceObject $cli -DifferenceObject $actual -SyncWindow 0 | Out-String
        throw "CLI and Unity replay reports differ.`n$difference"
    }

    $actual
    Write-Output 'Replay parity passed for all settlements.'
}
finally {
    Pop-Location
}
