# Compilation développeur : le résultat portable reste bin\Release\SESU-Edge.exe.
# Utilise MSBuild et le pack de ciblage .NET Framework 4.8 de Visual Studio.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$msbuild = Get-Command MSBuild.exe -ErrorAction SilentlyContinue
if ($msbuild) {
    $compiler = $msbuild.Source
} else {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (!(Test-Path $vswhere)) {
        throw 'Installez la charge de travail Developpement Desktop .NET de Visual Studio.'
    }
    $compiler = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
    if (!$compiler) { throw 'MSBuild introuvable. Verifiez Visual Studio Installer.' }
}

& $compiler 'SESU-Edge.csproj' '/nologo' '/t:Rebuild' '/p:Configuration=Release' '/p:Platform=x86' '/m'
if ($LASTEXITCODE -ne 0) { throw "Echec de la compilation : $LASTEXITCODE" }
if (!(Test-Path 'bin\Release\SESU-Edge.exe')) { throw 'Executable de sortie introuvable.' }
Write-Host 'Compilation terminee : bin\Release\SESU-Edge.exe'
