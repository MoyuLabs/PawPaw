param([switch]$TestsOnly,[switch]$TestUI)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $fx = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
    $compiler = Join-Path $fx 'csc.exe'
    New-Item -ItemType Directory -Force -Path build | Out-Null
    $flags = @('/nologo','/codepage:65001','/optimize+','/platform:anycpu',
        '/resource:assets\support.png,PawPaw.support.png',
        "/lib:$fx\WPF",'/r:WindowsBase.dll','/r:PresentationCore.dll','/r:System.Xml.dll',
        '/r:PresentationFramework.dll','/r:System.Xaml.dll','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:Microsoft.CSharp.dll')
    & $compiler @flags '/define:TEST' '/main:Tests' '/out:build\Tests.exe' 'src\*.cs'
    if($LASTEXITCODE -ne 0){throw 'Test build failed'}
    Push-Location build
    try {
        & .\Tests.exe
        if($LASTEXITCODE -ne 0){throw 'Checks failed'}
        if($TestUI) {
            & .\Tests.exe --ui
            if($LASTEXITCODE -ne 0){throw 'UI checks failed'}
        }
    } finally {Pop-Location}
    if(!$TestsOnly){
        & $compiler @flags '/target:winexe' '/win32icon:build\PawPaw.ico' '/out:build\PawPaw.exe' 'src\*.cs'
        if($LASTEXITCODE -ne 0){throw 'Build failed'}
        Copy-Item build\preview.png docs\preview.png
        Copy-Item build\typing.png docs\typing.png
        Copy-Item build\companions.png docs\companions.png
        Copy-Item build\nap.png docs\nap.png
        Copy-Item build\newcomers.png docs\newcomers.png
        Copy-Item build\walk.png docs\walk.png
        if($TestUI){Copy-Item build\den.png,build\desk.png,build\settings.png,build\picker.png docs}
        Write-Host 'Built build\PawPaw.exe'
    }
} finally {Pop-Location}
