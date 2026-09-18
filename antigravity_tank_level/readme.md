산업현장 물탱크 수위 모니터링 프로그램 완료 보고서

C#, WinForms, .NET 10, GDI+ 기술 스택을 기반으로 산업현장(SCADA/HMI) 스타일의 물탱크 수위 모니터링 및 제어 시스템 구축을 완료했습니다.
---

1. 구현 내용 요약


1.1 아키텍처 및 기술 스택

- 프레임워크: .NET 10(net10.0-windows)
- UI 플랫폼: C# Windows Forms
- 그래픽 엔진: GDI+(System.Drawing, System.Drawing.Drawing2D)
- 깜빡임 방지: 더블 버퍼링(DoubleBuffered = true, OptimizedDoubleBuffer) 및 안티앨리어싱(SmoothingMode.AntiAlias) 적용
---

2. 주요 기능 구현 상세


기능 1: 물탱크 3기 배치 (SCADA HMI 스타일)

- T-101 원수 공급 탱크: 기본 용량 10,000 L (청록색 계열 수위)
- T-102 공정 정제수 탱크: 기본 용량 15,000 L (스카이블루 계열 수위)
- T-103 비상 소화수 탱크: 기본 용량 20,000 L (에메랄드 틸 계열 수위)
- 각 수조별 실시간 알람 배지 (정상 가동 / 저수위 경고 / 갈수 위험 / 고수위 경고 / 만수 과충전) 탑재

기능 2: 0~100% TrackBar 조작계 배치

- 각 수조마다 0~100% 범위의 정밀 슬라이더(TrackBar, TickFrequency = 10) 배치
- 원클릭 프리셋 버튼 제공: 0% 비움, 25%, 50%, 75%, 100% 만수
- 상단 헤더의 전체 균등 버튼: 전체 50% 균등

기능 3: 수위 변화값(TrackBar)과 물탱크 수위 표시 실시간 연동

- 양방향 연동:
	- TrackBar를 드래그하여 움직이면 GDI+ 수조 액체 높이가 즉각적으로 변화
	- 프리셋 버튼 또는 자동 시뮬레이션으로 수위가 바뀔 때도 TrackBar 및 수치 라벨이 동기화
- 정밀 수위 표시:
	- 10% 단위 눈금선 및 20% 단위 수치 라벨 (0%, 20%, 40%, 60%, 80%, 100%)
	- 알람 한계 점선 가이드 (HH: 95%, H: 85%, L: 15%, LL: 5%)
	- 고대비 디지털 백분율(XX.X %) 및 실제 유체 체적(XXXX / XXXXX L) 표기

부가 기능 (산업용 SCADA 편의 기능)

- 자동 시뮬레이션 모드: ▶ 시뮬레이션 시작버튼을 클릭하면 실제 급수/배수 공정처럼 탱크 3기의 수위가 유기적으로 자동 변동
- 실시간 디지털 시계: 상단 헤더에 현재 일시 실시간 갱신
- 전체 시스템 경보 요약: 3개 수조 중 경보 발생 시 상단 헤더 배지 및 하단 StatusStrip에 종합 경보 카운트 및 메시지 표기
---

3. 파일 구조

- IndustrialTankLevel.csproj: .NET 10 WinForms 프로젝트 설정
- Controls/WaterTankControl.cs: GDI+ 기반의 원통형 산업용 물탱크 커스텀 컨트롤
- Forms/MainForm.cs: 3개 탱크 배치, TrackBar 연동, 시뮬레이터 및 대시보드 UI
- Program.cs: 프로그램 진입점 및 고해상도 DPI 초기화
---

4. 빌드 및 검증 결과

- 컴파일 검증:
	- dotnet build수행 결과: 경고 0개, 오류 0개로 빌드 성공 (net10.0-windows)
	- .NET 10의 WinForms 디자이너 직렬화 경고(WFO1000) 완벽 해결
- 실행 검증:
	- 백그라운드 스모크 테스트를 통해 antigravity_tank_level.exe정상 구동 및 이벤트 루프 진입 확인 완료
---

5. 실행 방법

프로젝트 디렉터리(c:\Data\github_com\temp\antigravity_tank_level)에서 다음 명령어로 즉시 실행할 수 있습니다:
```
powershell
dotnet run
```
또는 빌드된 실행 파일을 직접 실행:
```
powershell
.\bin\Debug\net10.0-windows\antigravity_tank_level.exe
```
