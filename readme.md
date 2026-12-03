# winform_gdi_vibe — 개발자 가이드

![산업현장 물탱크 수위 모니터링 시스템 (antigravity_tank_level)](antigravity_tank_level/screen_shot_2026-09-18%20181950.png)

C# **WinForms + GDI+(System.Drawing)** 학습용 샘플 프로젝트 모음입니다.
같은 요구사항(“GDI+ 기능을 확인할 수 있는 샘플코드 학습 프로그램”, “물탱크 수위 모니터링”)을 여러 AI 코딩 도구(Claude, Codex, Cursor, Antigravity)로 각각 생성하여, **결과물의 구조·품질을 비교**하고 **GDI+를 학습**하는 것이 목적입니다.

- 각 하위 폴더는 **서로 독립된 솔루션**입니다. 공통 라이브러리나 프로젝트 간 참조는 없습니다.
- 외부 NuGet 패키지나 이미지 리소스 없이 동작합니다(예외: `net45_gdi_tutorial_cursor`는 빌드용 참조 어셈블리 패키지 1개 사용).
- AI에 사용한 요구사항 프롬프트 기록은 [prompt.md](prompt.md)에 있습니다.

---

## 1. 프로젝트 한눈에 보기

| 폴더 | 내용 | 대상 프레임워크 | csproj 형식 | 샘플 수 | 생성 도구 | 문서 |
|---|---|---|---|---|---|---|
| [antigravity_net100/](antigravity_net100/) | GDI+ 대화형 튜토리얼 (6개 카테고리, 마우스 인터랙션·애니메이션 포함) | .NET 10 (`net10.0-windows`) | SDK | 19 | Antigravity | [README](antigravity_net100/README.md) |
| [antigravity_tank_level/](antigravity_tank_level/) | 산업현장 물탱크 수위 모니터링 (SCADA/HMI 스타일, 탱크 3기) | .NET 10 | SDK | — | Antigravity | [readme](antigravity_tank_level/readme.md) |
| [net10_gdi_codex/](net10_gdi_codex/) | GDI+ 튜토리얼 + 소스 보기 + PNG 저장 + 셀프 테스트 | .NET 10 | SDK | 10 | Codex | [README](net10_gdi_codex/README.md) |
| [net10_gdi_tutorial_codex/](net10_gdi_tutorial_codex/) | 단일 폼(Form1) 기반의 간단한 GDI+ 데모 | .NET 10 | SDK | 6 | Codex | 없음 |
| [net45_gdi_tutorial_claude/](net45_gdi_tutorial_claude/) | 샘플마다 옵션 컨트롤(TrackBar·ComboBox 등)로 파라미터를 바꿔보는 튜토리얼 | .NET Framework 4.5.2 | 구형(Legacy) | 12 | Claude | [README](net45_gdi_tutorial_claude/README.md) |
| [net45_gdi_tutorial_codex/](net45_gdi_tutorial_codex/) | 최소 구성 튜토리얼 (샘플 = 정적 `Draw(Graphics)` 메서드) | .NET Framework 4.5.2 | 구형(Legacy) | 8 | Codex | [README](net45_gdi_tutorial_codex/README.md) |
| [net45_gdi_tutorial_cursor/](net45_gdi_tutorial_cursor/) | 카테고리별 폴더 구조의 튜토리얼 + 소스 파일 뷰어 | .NET Framework 4.5 (`net45`) | SDK | 14 | Cursor | 없음 |

> ⚠️ `net10_gdi_codex`와 `net10_gdi_tutorial_codex`는 **프로젝트/어셈블리 이름이 같습니다**(`winform_net10_gdi_tutorial_codex`). 같은 솔루션에 함께 넣거나 같은 출력 폴더로 빌드하지 마세요.

---

## 2. 개발 환경 준비

| 대상 | 필요 항목 |
|---|---|
| 공통 | Windows (GDI+/WinForms는 Windows 전용) |
| .NET 10 프로젝트 | .NET 10 SDK 이상 (`dotnet --list-sdks`로 확인). VS 사용 시 “.NET 데스크톱 개발” 워크로드 |
| `net45_gdi_tutorial_cursor` | .NET SDK + NuGet 접근(참조 어셈블리 패키지 `Microsoft.NETFramework.ReferenceAssemblies.net45` 복원). 실행에는 .NET Framework 4.5 이상 런타임 |
| `net45_gdi_tutorial_claude`, `net45_gdi_tutorial_codex` | Visual Studio 또는 MSBuild + **.NET Framework 4.5.2 Developer Pack(Targeting Pack)** |

솔루션 파일 형식: .NET 10 프로젝트는 신형 `.slnx`, .NET Framework 구형 프로젝트는 `.sln`을 사용합니다. `.slnx`는 최신 Visual Studio / .NET SDK에서 열 수 있습니다.

---

## 3. 빌드 및 실행

모든 명령은 **각 프로젝트 폴더**에서 실행합니다.

### .NET 10 프로젝트

```powershell
# antigravity_net100 (솔루션 하위에 프로젝트 폴더가 있음)
cd antigravity_net100
dotnet run --project winform_net100_gdi_tutorial_antigravity

# antigravity_tank_level / net10_gdi_codex / net10_gdi_tutorial_codex
cd antigravity_tank_level
dotnet run
```

`net10_gdi_codex`의 `NuGet.Config`는 패키지 소스를 모두 비워(`<clear />`) **오프라인 빌드**를 전제로 합니다.

### .NET Framework 4.5 (SDK 형식) — cursor

```powershell
cd net45_gdi_tutorial_cursor
dotnet build winform_net45_gdi_tutorial_cursor.sln
dotnet run --project winform_net45_gdi_tutorial_cursor
```

### .NET Framework 4.5.2 (구형 csproj) — claude, codex

`dotnet build`가 아닌 **MSBuild(Visual Studio)** 로 빌드합니다. VS에서 `.sln`을 열고 F5가 가장 간단합니다.

```powershell
cd net45_gdi_tutorial_claude
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" winform_net45_gdi_tutorial_claude.sln /p:Configuration=Debug
.\winform_net45_gdi_tutorial_claude\bin\Debug\winform_net45_gdi_tutorial_claude.exe
```

> `net45_gdi_tutorial_claude`는 `LangVersion=5`(C# 5)로 고정되어 있습니다. `=>` 식 본문 멤버, `$""` 보간 문자열, `?.` 등 C# 6+ 문법을 쓰면 빌드가 실패합니다. `net45_gdi_tutorial_cursor`도 동일하게 C# 5입니다.

### 셀프 테스트 (net10_gdi_codex 전용)

```powershell
cd net10_gdi_codex
dotnet run -- --self-test
Get-Content self-test-results.txt
```

UI 없이 10개 샘플의 소스 추출, 안티앨리어싱 on/off 렌더링, 빈 이미지 검사, PNG 왕복, `MainForm` 생성을 검증합니다(실패 시 종료 코드 1). 저장소 내 유일한 자동 검증 수단이며, 별도의 단위 테스트 프로젝트는 없습니다.

---

## 4. 공통 아키텍처

모든 튜토리얼은 거의 같은 구조를 따릅니다.

```
Program.Main
  └─ MainForm
       ├─ 샘플 목록 (ListBox / TreeView / ComboBox)   ← 샘플 카탈로그에서 채움
       ├─ 캔버스 (더블 버퍼링 Panel/Control)          ← Paint 시 선택된 샘플의 그리기 메서드 호출
       └─ 설명 / 소스 코드 보기 (TextBox, 탭)          ← 샘플 메타데이터 + 소스 텍스트
```

핵심 공통 패턴:

1. **더블 버퍼링 캔버스** — `ControlStyles.AllPaintingInWmPaint | UserPaint | OptimizedDoubleBuffer (| ResizeRedraw)`로 깜빡임을 제거합니다.
2. **OnPaint/Paint에서만 그리기** — `CreateGraphics()`에 의존하지 않고, 갱신이 필요하면 `Invalidate()`를 호출합니다.
3. **샘플 = 메타데이터 + 그리기 메서드** — 제목·설명·소스 코드와 `Draw/Render(Graphics, Rectangle)`를 한 단위로 묶습니다.
4. **실행 코드와 표시 소스의 일치** — 화면에 보여주는 C# 코드가 실제 실행 코드와 어긋나지 않도록 프로젝트별로 다른 방법을 사용합니다(아래 표의 “소스 표시 방식”).

---

## 5. 프로젝트별 구조와 확장 방법

### 5.1 antigravity_net100 — 인터페이스 + 베이스 클래스 + 카탈로그

```
winform_net100_gdi_tutorial_antigravity/
├─ Common/IGdiSample.cs        # 샘플 계약 (Category, Title, Description, SourceCode, Render, 마우스 이벤트, RequestRedraw)
├─ Common/SampleBase.cs        # 추상 베이스 (Invalidate(), Activate()/Deactivate() 훅)
├─ Controls/DoubleBufferedPanel.cs
├─ Samples/0N_<카테고리>/*Samples.cs   # 카테고리별 한 파일에 여러 샘플 클래스
├─ Samples/SampleCatalog.cs    # GetAllSamples() — 표시 순서 정의
└─ MainForm.cs                 # 목록·캔버스·소스 뷰어, 마우스 이벤트를 현재 샘플로 전달
```

- **소스 표시 방식:** 각 샘플의 `SourceCode` 프로퍼티에 문자열로 직접 작성(실행 코드와 수동 동기화 필요).
- **새 샘플 추가:** `SampleBase` 상속 → `Category/Title/Description/SourceCode/Render` 구현 → `SampleCatalog.GetAllSamples()`에 등록.
- **애니메이션/인터랙션:** `Activate()`에서 타이머 시작, `Deactivate()`에서 정지·해제, 상태 변경 시 `Invalidate()`(→ `RequestRedraw`) 호출. 마우스는 `OnMouseDown/Move/Up` 재정의.

### 5.2 net10_gdi_codex — record + 임베디드 리소스 소스 추출

```
Samples.cs     # DrawingSample record 배열(Samples.All) + 그리기 메서드들 (800×500 논리 좌표)
MainForm.cs    # 목록, 결과/소스 탭, 안티앨리어싱 토글, PNG 저장, DrawingCanvas
SmokeTest.cs   # --self-test 진입점
```

- **소스 표시 방식:** `Samples.cs` 자체를 `EmbeddedResource`로 포함하고, `#region <메서드명>` ~ `#endregion` 구간을 잘라 보여줍니다. 실행 코드와 항상 일치합니다.
- **새 샘플 추가:** `static void Xxx(Graphics g)` 작성 → `#region Xxx` / `#endregion`(들여쓰기 4칸)으로 감싸기 → `Samples.All`에 `new(제목, 설명, nameof(Xxx), Xxx)` 추가 → `--self-test`로 검증.

### 5.3 net10_gdi_tutorial_codex — 단일 폼

- `Form1.cs` 하나에 UI 구성, 데모 목록(튜플 배열), 내부 `DrawingCanvas`, 그리기 메서드가 모두 들어 있습니다. `OnPaint`의 `switch (Demo)`로 분기합니다.
- **새 데모 추가:** `demos` 배열에 항목 추가 → 그리기 메서드 작성 → `switch`에 `case` 추가.
- 구조가 단순해 GDI+ 코드만 빠르게 보기에 적합하지만, 확장성은 가장 낮습니다.

### 5.4 net45_gdi_tutorial_claude — 샘플 = UserControl

```
Infrastructure/SampleControl.cs  # BufferedPanel + 추상 SampleControl(UserControl): Title/Description/SourceCode, BuildOptions, DrawContent, Redraw
Infrastructure/UiHelper.cs       # AddTrackBar / AddCombo / AddEnumCombo<T> / AddCheckBox / AddColorButton / AddButton
Samples/S01_*.cs ~ S12_*.cs      # 샘플 하나당 파일 하나
MainForm.cs                      # 샘플 팩토리 목록(() => new S01_...()), 선택 시 컨트롤 교체
```

- 네임스페이스는 `GdiTutorial.*`입니다(어셈블리 이름과 다름).
- **소스 표시 방식:** `SourceCode` 프로퍼티에 문자열로 작성.
- **새 샘플 추가:** `SampleControl` 상속 → `BuildOptions`에서 `UiHelper`로 옵션 컨트롤 추가(값 변경 시 `Redraw()`) → `DrawContent` 구현 → `MainForm`의 팩토리 목록에 등록 → **구형 csproj이므로 `<Compile Include="Samples\S13_....cs" />`를 직접 추가**.

### 5.5 net45_gdi_tutorial_codex — 최소 구성

- 샘플은 `Samples/*.cs`의 정적 클래스 `Xxx.Draw(Graphics g)`(800×520 논리 좌표). 목록과 캔버스는 `MainForm.cs`(Designer 파일 없음, 코드로 UI 구성).
- **소스 표시 방식:** csproj에서 `Samples\*.cs`를 `Compile`과 `EmbeddedResource`로 **동시에** 포함하여 파일 전체를 보여줍니다.
- **새 샘플 추가:** `Samples/` 에 파일 추가(와일드카드로 자동 포함) → `MainForm.cs`의 샘플 배열에 `new Sample(제목, 설명, "파일명(확장자 제외)", Xxx.Draw)` 추가.

### 5.6 net45_gdi_tutorial_cursor — 카테고리 폴더 + 파일 로더

```
Samples/IGdiSample.cs        # Title, Category, Description, SourceFileName, Draw(Graphics, Rectangle)
Samples/SampleCatalog.cs     # All() — 표시 순서
Samples/SourceLoader.cs      # 실행 폴더에서 상위로 최대 6단계 탐색하여 Samples\<SourceFileName> 읽기
Samples/<카테고리>/*Sample.cs # Shapes, Brushes, Text, Images, Transforms, Paths, Quality
Controls/CanvasPanel.cs
MainForm.cs / MainForm.Designer.cs
```

- **소스 표시 방식:** csproj가 `Samples\**\*.cs`를 출력 폴더로 복사(`CopyToOutputDirectory`)하고, `SourceLoader`가 런타임에 파일을 읽습니다.
- **새 샘플 추가:** 카테고리 폴더에 `IGdiSample` 구현 클래스 추가 → `SourceFileName`을 `Samples` 기준 상대 경로(예: `Shapes\\XxxSample.cs`)로 지정 → `SampleCatalog.All()`에 등록.

### 5.7 antigravity_tank_level — 커스텀 컨트롤 응용 예제

```
Controls/WaterTankControl.cs  # GDI+ 원통형 탱크 UserControl (Value 0~100, ValueChanged 이벤트, TankAlarmState)
Forms/MainForm.cs             # 탱크 3기(T-101~103), TrackBar 양방향 바인딩, 프리셋 버튼, 시계/시뮬레이션 타이머, 경보 요약
Program.cs
```

- `WaterTankControl.OnPaint`는 `DrawHeader → DrawTankVessel → DrawLiquid → DrawScale → DrawAlarmLines → DrawReadout` 순서로 그립니다. 시각 요소를 수정할 때 해당 메서드만 보면 됩니다.
- 경보 임계값: HH 95% / H 85% / L 15% / LL 5%.
- `MainForm.BindTankTrackBar`가 TrackBar ↔ 탱크 값을 양방향으로 연결합니다. 탱크를 늘리려면 컨트롤 생성 후 이 메서드로 바인딩하고 `UpdateGlobalAlarmStatus`의 집계 대상에 포함시키면 됩니다.
- 타이머(`_clockTimer` 1초, `_simTimer` 100ms)는 폼 `Dispose`에서 해제합니다.

---

## 6. GDI+ 코딩 규칙 (모든 프로젝트 공통)

샘플을 수정·추가할 때 다음 규칙을 지켜 주세요. 기존 코드도 이 규칙을 따르고 있습니다.

- `Paint` 이벤트로 받은 `Graphics`는 **Dispose하지 않습니다**(소유자가 해제).
- 직접 생성한 `Pen`, `Brush`, `Font`, `Bitmap`, `GraphicsPath`, `Region`, `Matrix`, `ImageAttributes`는 **`using`으로 해제**합니다. 매 프레임 생성되므로 누수 시 GDI 핸들이 빠르게 고갈됩니다.
- 변환(`Translate/Rotate/ScaleTransform`)이나 클리핑(`SetClip`)을 바꿀 때는 `Graphics.Save()` / `Restore()`로 상태를 복원합니다.
- 화면 갱신은 `Invalidate()`로 요청하고, 그리기는 Paint 경로에서만 수행합니다.
- `SmoothingMode`는 도형/선에만 영향을 줍니다. 텍스트는 `TextRenderingHint`, 이미지 확대는 `InterpolationMode`가 별도로 제어합니다.
- 샘플은 외부 이미지 파일에 의존하지 않고, 필요한 비트맵은 코드로 생성합니다(배포·실행 단순화).

---

## 7. 저장소 관리

- 빌드 산출물(`bin/`, `obj/`), `.vs/`, `*.user`, NuGet 복원 산출물 등은 루트 [.gitignore](.gitignore)에서 제외됩니다.
- 일부 프로젝트는 자체 `.gitignore`를 추가로 가지고 있습니다.
- VS Code 설정은 `.vscode/settings.json` 등 일부 파일만 커밋 대상입니다.
- 스크린샷은 각 프로젝트 폴더에 있습니다(`antigravity_net100`, `antigravity_tank_level`, `net45_gdi_tutorial_claude`).

## 8. 새 비교용 프로젝트 추가 시

1. 루트 아래에 `<대상프레임워크>_gdi_tutorial_<도구명>` 형식의 폴더를 만듭니다(영문 소문자 + 언더바).
2. 솔루션·프로젝트·어셈블리 이름이 **기존 프로젝트와 겹치지 않게** 합니다.
3. 사용한 프롬프트를 [prompt.md](prompt.md)에 기록하고, 위 1장의 표에 한 줄 추가합니다.
4. 프로젝트 폴더에 실행 방법을 담은 README를 둡니다.
