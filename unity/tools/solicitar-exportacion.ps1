$ErrorActionPreference = 'Stop'
$raizProyecto = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$salidaWeb = Join-Path $raizProyecto 'build'
New-Item -ItemType Directory -Path $salidaWeb -Force | Out-Null
[IO.File]::WriteAllText((Join-Path $salidaWeb 'unity-web.solicitud'), 'exportar-salinas-web')
Write-Host 'Exportación solicitada. Unity debe estar abierto y fuera de Play. Consulta build/unity-web-informe.json al terminar.'
