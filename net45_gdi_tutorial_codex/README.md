# winform_net45_gdi_tutorial_codex

C# / Windows Forms / **.NET Framework 4.5.2** 기반 GDI+ 학습 프로젝트입니다. NuGet 패키지나 외부 이미지 파일이 필요하지 않습니다.

## 실행

1. Windows에서 Visual Studio와 .NET Framework 4.5.2 Developer Pack(대상 지정 팩)을 준비합니다.
2. `winform_net45_gdi_tutorial_codex.sln`을 엽니다.
3. Debug 또는 Release / Any CPU로 빌드하고 F5를 누릅니다.

Developer Command Prompt에서 빌드할 수도 있습니다.

```bat
msbuild winform_net45_gdi_tutorial_codex.sln /p:Configuration=Release
```

실행 파일: `bin\Release\winform_net45_gdi_tutorial_codex.exe`

## 학습 방법

- 왼쪽 목록에서 8가지 예제를 선택합니다.
- **실행 결과** 탭에서 렌더링을 확인합니다. 창 크기에 맞춰 종횡비를 유지합니다.
- **샘플 소스 코드** 탭에서 실제 실행되는 예제 파일 전체를 확인하고 복사할 수 있습니다.
- **안티앨리어싱**을 껐다 켜서 도형 가장자리 차이를 비교합니다. 이 옵션은 SmoothingMode를 제어하며 텍스트 렌더링과 이미지 보간은 별개입니다.
- **PNG 저장**으로 현재 예제를 800 × 520 크기로 저장합니다.
- `Samples` 폴더의 `Draw(Graphics g)`를 수정하고 다시 빌드하면 결과와 내장 소스가 함께 갱신됩니다.

| 파일 | 학습 API |
| --- | --- |
| Shapes.cs | 선, 사각형, 타원, 호, 다각형 |
| Pens.cs | 선 굵기, 점선, 선 끝 모양 |
| Brushes.cs | 단색, 해치, 그라데이션, 알파 합성 |
| Text.cs | 글꼴, 문자열, 영역 정렬 |
| Transforms.cs | 이동, 회전, 확대, 상태 복원 |
| Paths.cs | GraphicsPath, 베지어 곡선 |
| Images.cs | Bitmap, 이미지 확대, 보간 |
| Clipping.cs | 영역 제한, 클리핑 상태 복원 |

## 코드 구조와 주의점

`Program.cs`가 폼을 실행하고 `MainForm.cs`가 예제 선택, 내장 소스 표시, PNG 저장을 담당합니다. 폼은 코드로 구성하므로 별도 Designer 파일이 없습니다.

`DrawingCanvas.OnPaint`에서 다시 그리며 더블 버퍼링으로 깜빡임을 줄입니다. 일시적인 `CreateGraphics()` 출력에 의존하지 않아 창을 가렸다 다시 열어도 유지됩니다. 샘플은 800 × 520 논리 좌표를 사용합니다.

직접 생성한 Pen, Brush, Font, Bitmap, GraphicsPath는 `using`으로 해제합니다. Paint 이벤트가 전달한 Graphics는 해제하지 않습니다. 좌표 변환과 클리핑을 바꿀 때에는 `Save()` / `Restore()`로 원래 상태를 복원합니다.
