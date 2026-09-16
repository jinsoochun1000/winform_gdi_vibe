
빌드 후 실행하는 명령어입니다 (PowerShell 기준, 프로젝트 루트에서):

빌드:
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" "winform_net45_gdi_tutorial_claude.sln" /p:Configuration=Debug

실행:
& ".\winform_net45_gdi_tutorial_claude\bin\Debug\winform_net45_gdi_tutorial_claude.exe"


두 줄을 이어서 한 번에:
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" "winform_net45_gdi_tutorial_claude.sln" /p:Configuration=Debug; if ($?) { & ".\winform_net45_gdi_tutorial_claude\bin\Debug\winform_net45_gdi_tutorial_claude.exe" }


Visual Studio(풀버전)가 설치되어 있다면 .sln 파일을 더블클릭해서 열고 F5로 실행하는 게 가장 간단합니다. VSCode에서는 별도의 C# 디버그 설정(launch.json) 없이는 F5가 안 되므로, 위 MSBuild 명령이 가장 확실합니다.