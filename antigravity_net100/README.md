# GDI+ Interactive Tutorial (.NET 10 WinForms)

**winform_net100_gdi_tutorial_antigravity**는 C# 및 Windows Forms (.NET 10) 환경에서 GDI+ 그래픽스 프로그래밍의 핵심 개념부터 고급 기술까지 단계별로 직접 실습하고 학습할 수 있도록 제작된 대화형 튜토리얼 프로젝트입니다.

---

## 📌 주요 특징

1. **실시간 GDI+ 렌더링 캔버스**: 
   - `DoubleBufferedPanel`을 자체 구현하여 화면 깜빡임(Flickering) 없이 부드러운 그래픽 렌더링 제공
2. **동기화된 C# 소스 코드 뷰어**:
   - 좌측 목차에서 샘플을 선택하면 중앙 캔버스에 렌더링 결과가 표시되고, 우측/하단에 해당 그래픽을 그린 실제 C# GDI+ 핵심 소스코드가 제공되며, 원클릭 복사 기능 지원
3. **체계적인 6대 학습 카테고리 구성**:
   - 기본 도형/펜 스타일부터 브러시, 타이포그래피, 이미지/ColorMatrix, 좌표계 변환, 고급 경로 및 인터랙션까지 총망라
4. **대화형 마우스 인터랙션 & 실시간 애니메이션**:
   - 마우스 드래그로 제어점을 조작하는 3차 베지에 곡선 시뮬레이터
   - 실시간 초침 구동 아날로그 시계 및 태양계 계층적 공전/자전 모델(`Graphics.Save/Restore`)

---

## 🏗️ 학습 커리큘럼 및 샘플 목록

### 01. 기본 도형 및 펜 (Primitives & Pens)
- **선과 다양한 펜 스타일 (`LinesAndPenStylesSample`)**: `DashStyle`(실선, 점선, 대시점선, 커스텀 대시 패턴), `LineCap`(화살표, 원형 앵커 등), `LineJoin`(Miter, Bevel, Round)
- **기본 도형 및 호/파이/다각형 (`BasicShapesSample`)**: 직사각형, 원, 타원, `DrawArc`, `FillPie`, 다각형(별 모양, 육각형), `GraphicsPath`를 활용한 둥근 사각형(Rounded Rect)
- **스플라인 및 베지에 곡선 (`CurvesSample`)**: 카디널 스플라인(`DrawCurve`)과 `Tension`(장력 0.0~1.2) 비교, `FillClosedCurve`, 3차 베지에 곡선 기본

### 02. 브러시 및 채우기 (Brushes & Fills)
- **단색 및 해시 패턴 브러시 (`SolidAndHatchBrushSample`)**: 알파 투명도 합성(Alpha Blending), `HatchBrush`의 6가지 대표 패턴(Cross, DiagonalBrick, Wave, ZigZag 등)
- **선형 그래디언트 브러시 (`LinearGradientBrushSample`)**: `LinearGradientMode` 4방향 전환, `ColorBlend`를 사용한 7색 무지개 그라데이션 및 3D 원기둥 메탈릭 쉐이딩
- **경로 그래디언트 브러시 (`PathGradientBrushSample`)**: `PathGradientBrush`의 `CenterPoint`, `CenterColor`, `SurroundColors`를 활용한 3D 입체 구체 및 다채로운 방사형 광원 효과
- **텍스처 브러시와 타일링 (`TextureBrushSample`)**: 프로그래밍 방식으로 생성한 패턴 비트맵(체커보드, 도트) 타일링 및 `RotateTransform` 회전 타일

### 03. 텍스트 및 폰트 (Typography & Fonts)
- **폰트 패밀리 및 스타일 (`FontAndStylesSample`)**: `FontStyle` 비트 플래그 조합(`Bold | Italic | Underline`), 다양한 폰트 패밀리 비교
- **텍스트 정렬 및 트리밍 (`StringFormatSample`)**: 9방향 정렬 그리드(`Alignment` x `LineAlignment`), 긴 문장 말줄임표(`StringTrimming`), `DirectionVertical` 세로쓰기
- **텍스트 렌더링 힌트 (`TextRenderingHintSample`)**: `SingleBitPerPixelGridFit`(도트) vs `AntiAliasGridFit`(회색조) vs `ClearTypeGridFit`(LCD 서브픽셀) 선명도 비교
- **텍스트 크기 측정 (`MeasureStringSample`)**: `Graphics.MeasureString`을 활용한 유동적 배지/태그 박스 생성 및 자동 줄바꿈(Word-wrap) 높이 사전 계산

### 04. 이미지 및 색상 변환 (Images & ColorMatrix)
- **이미지 렌더링, 크롭 및 왜곡 (`ImageDrawAndTransformSample`)**: 이미지 축소/확대, 특정 영역 잘라내기(Crop), `RotateFlip`(대칭 반전), 3점 평행사변형 왜곡 투영
- **ColorMatrix 색상 필터 (`ColorMatrixEffectsSample`)**: `ColorMatrix`와 `ImageAttributes`를 활용한 5x5 행렬 기반 고속 필터 (원본, 흑백 Grayscale, 색상 반전 Invert, 40% 반투명 Opacity, 세피아 Sepia)

### 05. 좌표 변환 및 상태 관리 (Transforms & State)
- **좌표 변환 기본 (`AffineTransformationsSample`)**: `TranslateTransform`, `RotateTransform`, `ScaleTransform`, `Matrix.Shear`(기울이기), 변환 곱셈 순서의 중요성
- **아날로그 시계 (`AnalogClockSample`)**: 원점 중심 이동 및 `RotateTransform` 반복을 이용한 12시간 눈금 및 실시간 시/분/초침 구동
- **계층적 변환 및 GraphicsState (`GraphicsStateSample`)**: `Graphics.Save()` / `Restore()` 스택을 활용한 태양계 공전 및 자전 계층적 변환 모델링

### 06. 고급 그래픽스 및 인터랙션 (Advanced & Interactive)
- **복합 경로와 Region 클리핑 (`GraphicsPathAndRegionSample`)**: `FillMode.Alternate` vs `Winding` 비교(구멍 뚫린 도넛), 텍스트 경로를 이용한 Region 클리핑(`SetClip`)
- **안티앨리어싱 비교 및 돋보기 (`SmoothingModeSample`)**: `SmoothingMode.None`과 `SmoothingMode.AntiAlias`의 렌더링 결과 및 픽셀 그리드 돋보기 8배 확대 비교
- **대화형 베지에 곡선 (`InteractiveBezierSample`)**: 4개의 제어점(P0~P3)을 마우스로 직접 드래그하여 실시간 곡률 변화를 확인하는 대화형 시뮬레이터

---

## 🚀 실행 방법

### 요구 사양
- **.NET 10.0 SDK** 이상 (Windows OS)

### 빌드 및 실행
터미널에서 아래 명령을 실행합니다:

```powershell
# 솔루션 빌드
dotnet build

# 프로젝트 실행
dotnet run --project winform_net100_gdi_tutorial_antigravity
```

Visual Studio 또는 Rider 등 IDE를 사용하는 경우 루트의 `winform_net100_gdi_tutorial_antigravity.slnx`를 열고 F5 키를 눌러 바로 디버깅 실행할 수 있습니다.
