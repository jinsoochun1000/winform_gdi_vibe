# winform_net10_gdi_tutorial_codex

C# / WinForms / .NET 10 기반의 GDI+ 학습 프로젝트입니다. 외부 NuGet 패키지나 이미지 파일 없이 실행합니다. Windows 전용입니다.

## 실행

Windows에서 .NET 10 SDK를 설치한 뒤 프로젝트 폴더에서 실행합니다.

```powershell
dotnet build
dotnet run
```

Visual Studio에서는 `.slnx` 또는 `.csproj` 파일을 열어 실행할 수 있습니다. .NET 10을 지원하는 Visual Studio와 .NET 데스크톱 개발 워크로드가 필요합니다.

## 사용 방법

1. 왼쪽에서 10개의 GDI+ 예제 중 하나를 선택합니다.
2. **실행 결과** 탭에서 결과를 확인하고 앤티앨리어싱을 켜거나 끕니다. 이 옵션은 도형과 선의 `SmoothingMode`를 변경하며, 이미지 보간과 텍스트 품질 설정은 별개입니다.
3. **C# 샘플 코드** 탭에서 실제 실행 메서드를 확인합니다. **코드 복사**로 복사할 수 있습니다.
4. **PNG 저장**으로 현재 예제를 흰색 배경의 800 × 500 이미지로 저장합니다.

## 예제 순서

| 예제 | 주요 API |
|---|---|
| 기본 도형 | DrawRectangle, FillEllipse, DrawPolygon, DrawArc |
| 펜과 선 스타일 | Pen, DashStyle, LineCap |
| 브러시 | SolidBrush, HatchBrush, LinearGradientBrush, PathGradientBrush |
| 텍스트 | Font, DrawString, StringFormat |
| 곡선과 패스 | DrawBezier, GraphicsPath |
| 좌표 변환 | TranslateTransform, RotateTransform, ScaleTransform |
| 클리핑 | SetClip, CombineMode, Save, Restore |
| 이미지 보간 | Bitmap, DrawImage, InterpolationMode |
| 투명도 | Color.FromArgb, CompositingMode.SourceOver |
| 색상 행렬 | ImageAttributes, ColorMatrix |

## 학습 및 확장

- `Samples.cs`: 예제 목록, 설명 및 실제 그리기 메서드. 이 파일을 리소스로 포함하므로 소스 탭과 실행 코드가 같은 빌드에서 일치합니다. 수정 후 다시 빌드하세요.
- `MainForm.cs`: 예제 선택, 코드 보기, 저장과 더블 버퍼링 캔버스. 크기를 변경해도 800 × 500 좌표의 비율을 유지합니다.
- `Program.cs`: 애플리케이션 시작점.
- `SmokeTest.cs`: 렌더링과 소스 리소스 검증.

예제 메서드를 수정하여 색상, 좌표, 선 두께를 바꾸어 보세요. 새 예제는 `Samples.All`에 등록하고 메서드를 `#region 메서드명` / `#endregion`으로 감싸면 코드 보기에도 표시됩니다.

복사한 메서드를 별도의 Form 클래스 안에 넣었다면 다음과 같이 호출합니다. 해당 예제의 using 문도 파일 상단에 추가하세요.

```csharp
protected override void OnPaint(PaintEventArgs e)
{
    base.OnPaint(e);
    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
    Shapes(e.Graphics); // 복사한 예제 메서드
}
```

`Graphics`는 그리기 대상의 상태를 보관합니다. Paint 이벤트로 받은 `Graphics`는 직접 Dispose하지 않습니다. 직접 만든 Pen, Brush, Font, Bitmap, GraphicsPath는 using으로 해제합니다. 변환과 클리핑은 Save/Restore로 복원하세요. 화면을 영구적으로 갱신하려면 OnPaint에서 그린 뒤 Invalidate로 다시 그리기를 요청합니다.

## 검증

```powershell
dotnet run -- --self-test
Get-Content self-test-results.txt
```

10개 예제의 소스 추출, 앤티앨리어싱 켜기/끄기 렌더링, 빈 이미지 검사, PNG 인코딩/디코딩 및 폼 생성을 확인합니다. 실패 시 종료 코드는 1입니다. 실제 화면의 배치와 클립보드·저장 대화상자 상호작용은 별도 확인 대상입니다.
