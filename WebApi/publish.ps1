# Script de publicación para WebApi
Write-Host "Publicando proyecto WebApi..." -ForegroundColor Green

# Intentar encontrar MSBuild
$msbuildPath = $null

# Buscar MSBuild en diferentes ubicaciones
$possiblePaths = @(
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2017\Professional\MSBuild\15.0\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2017\Enterprise\MSBuild\15.0\Bin\MSBuild.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2017\Community\MSBuild\15.0\Bin\MSBuild.exe",
    "C:\Program Files (x86)\MSBuild\14.0\Bin\MSBuild.exe",
    "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe"
)

foreach ($path in $possiblePaths) {
    if (Test-Path $path) {
        $msbuildPath = $path
        break
    }
}

if (-not $msbuildPath) {
    Write-Host "ERROR: No se pudo encontrar MSBuild. Asegúrese de tener Visual Studio instalado." -ForegroundColor Red
    Read-Host "Presione Enter para continuar"
    exit 1
}

Write-Host "Usando MSBuild en: $msbuildPath" -ForegroundColor Yellow

# Publicar usando el perfil de carpeta
Write-Host "`nPublicando a carpeta local..." -ForegroundColor Cyan
$arguments = @(
    "WebApi.csproj",
    "/p:Configuration=Release",
    "/p:DeployOnBuild=true",
    "/p:PublishProfile=FolderProfile",
    "/p:PublishUrl=bin\PublishOutput",
    "/verbosity:minimal"
)

$process = Start-Process -FilePath $msbuildPath -ArgumentList $arguments -Wait -PassThru -NoNewWindow

if ($process.ExitCode -eq 0) {
    Write-Host "`nPublicación exitosa! Los archivos están en: bin\PublishOutput" -ForegroundColor Green
} else {
    Write-Host "`nERROR: La publicación falló." -ForegroundColor Red
}

Write-Host "`nPresione Enter para continuar..."
Read-Host
