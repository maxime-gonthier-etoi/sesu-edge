# Compilation développeur uniquement : l'utilisateur final reçoit un EXE.
# Compatible avec le compilateur fourni par .NET Framework 4.8.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$compiler = Join-Path $env:SystemRoot 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (!(Test-Path $compiler)) { throw '.NET Framework 4.8 est nécessaire.' }
New-Item -ItemType Directory -Force dist | Out-Null
$sources = @(Get-ChildItem -Path src -Recurse -Filter *.cs | Sort-Object FullName | ForEach-Object { $_.FullName })
$arguments = @(
    '/nologo', '/target:winexe', '/platform:x86', '/optimize+', '/langversion:5',
    '/codepage:65001', '/reference:System.dll', '/reference:System.Core.dll',
    '/reference:System.Windows.Forms.dll', '/reference:System.Drawing.dll',
    '/reference:System.Xml.dll',
    '/win32icon:src/Assets/App.ico', '/win32manifest:src/Properties/app.manifest',
    '/resource:src/Assets/ETOI.png,SesuEdge.Brand.png', '/out:dist/SESU-Edge.exe'
)
& $compiler $arguments $sources
if ($LASTEXITCODE -ne 0) { throw "Compilation échouée : $LASTEXITCODE" }
Write-Host 'Compilation terminée : dist\SESU-Edge.exe'
