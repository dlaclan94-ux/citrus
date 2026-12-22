# Citrus — 끌어서 바로 바꾸는 파일 변환기

탐색기에서 파일을 끌어오면서 `Shift` 를 누르면 원형 메뉴가 뜨고, 고른 형식으로 바로 바꿔 주는 Windows 용 개인 프로젝트입니다.

> **English** — A drag-and-drop file converter. Start dragging files in File Explorer, press `Shift`,
> and a radial "citrus slice" menu appears under the cursor; drop on a slice and the converted file is saved
> next to the original. It handles images, video and audio (FFmpeg), Hangul/Word/Excel/PowerPoint → PDF,
> PDF merge, split and PDF → JPG/PNG, Excel ↔ CSV, subtitles (SRT ↔ VTT), ZIP and copying file paths.
> Everything runs locally; nothing is uploaded. Windows 10 (2004+) / 11, 64-bit.
> A personal project by **dlaclan**.

## 사용 방법

1. `Citrus.exe` 를 실행하면 창 없이 **알림 영역(작업 표시줄 오른쪽)** 에 귤 아이콘이 생깁니다.
2. 탐색기나 바탕화면에서 파일을 **끌어오는 도중 `Shift`** 를 누르면 커서 아래에 원형 메뉴가 뜹니다.
3. 원하는 형식 칸 위에 놓으면 **원본과 같은 폴더에 새 파일**이 생깁니다. 원본은 그대로 둡니다.
   - 같은 이름이 있으면 `사진 (1).jpg` 처럼 번호를 붙입니다.
   - 가운데나 메뉴 바깥에 놓으면 취소입니다. `Esc` 로 끌기 자체를 취소해도 됩니다.
4. 다 되면 Windows 알림이 뜨고, 알림을 누르면 탐색기에서 결과 파일을 보여 줍니다.

여러 파일을 한꺼번에 끌어 와도 됩니다. 모든 파일이 바뀔 수 있는 형식만 메뉴에 나오고,
이미 그 형식인 파일은 건너뜁니다 (JPG·PNG 를 같이 끌어 와 JPG 를 고르면 PNG 만 바뀜).

모든 변환은 이 PC 안에서만 합니다. 파일을 어디에도 올리지 않습니다.

### 바꿀 수 있는 형식

| 원본 | 바꿀 수 있는 형식 | 엔진 |
|---|---|---|
| 이미지 — JPG, PNG, WEBP, HEIC, AVIF, GIF, BMP, TIFF, ICO, SVG | JPG, PNG, WEBP, AVIF, GIF, BMP, TIFF, ICO(여러 크기), PDF | Magick.NET |
| GIF (위에 더해) | MP4, WEBM | FFmpeg |
| 영상 — MP4, MOV, M4V, MKV, AVI, WEBM, WMV, FLV, MPG, 3GP, TS, MTS | MP4, MOV, MKV(H.264), WEBM(VP9), AVI, GIF(움짤), MP3·WAV·M4A(소리만) | FFmpeg |
| 오디오 — MP3, WAV, M4A, AAC, FLAC, OGG, OPUS, WMA, AIFF | MP3, WAV, M4A, FLAC, OGG, OPUS, AIFF | FFmpeg |
| 문서 — HWP, HWPX | PDF | 설치된 한글 |
| 문서 — DOC, DOCX, TXT | PDF | 설치된 Word |
| 엑셀 — XLS, XLSX | PDF, CSV(시트마다, UTF-8) | 설치된 Excel |
| CSV | XLSX | 설치된 Excel |
| 발표 — PPT, PPTX | PDF, JPG·PNG(장마다 한 장) | 설치된 PowerPoint |
| 자막 — SRT, VTT | SRT, VTT, TXT(대사만) | 시트러스 자체 |
| PDF | 나누기 — 쪽마다 PDF 한 개 | PDFsharp |
| PDF | JPG, PNG — 쪽마다 한 장 | Windows 기본 PDF 렌더러 |
| PDF 여러 개 | 합치기 — PDF 하나로 | PDFsharp |
| 무엇이든 (파일·폴더, 여러 개) | ZIP — 끌어 온 것을 모두 묶어 하나로 | 반디집 (없으면 Windows 기본 ZIP) |
| 무엇이든 (파일·폴더, 여러 개) | 경로 복사 — 전체 경로를 한 줄에 하나씩 클립보드로 | 시트러스 자체 |
| 무엇이든 (파일·폴더, 여러 개) | 폴더 경로 복사 — 파일이 들어 있는 상위 폴더의 경로를 클립보드로 (같은 폴더는 한 번만) | 시트러스 자체 |

- 메뉴의 마지막 세 조각은 늘 **ZIP → 경로 → 폴더** 입니다. `폴더` 는 파일 자체가 아니라 파일이 들어 있는 폴더의 경로를 복사합니다. 압축은 파일 하나면 `그이름.zip`, 여럿이면 들어 있던 `폴더이름.zip` 을 만듭니다.
- 발표 → 그림은 300dpi(16:9 면 4000×2250px) 로 `발표 1장.jpg`, `발표 2장.jpg` … 를 만듭니다.
- 엑셀 → CSV 는 시트가 하나면 `매출.csv`, 여럿이면 `매출 시트이름.csv` 를 시트마다 만듭니다 (UTF-8, 한글이 깨지지 않음).
  CSV → XLSX 는 UTF-8·ANSI(CP949) 를 가려 엽니다. Excel 이 숫자로 읽는 칸(예: 앞자리 0)은 Excel 규칙을 따릅니다.
- 자막은 UTF-8·ANSI 를 가려 읽고, SRT 는 BOM 을 붙인 UTF-8, VTT 는 BOM 없는 UTF-8 로 씁니다. TXT 는 꼬리표를 지운 대사만 모읍니다.
- SVG 는 300dpi 로 그리고, PNG·WEBP 등은 바탕을 투명하게 둡니다 (JPG 는 흰 바탕).
- 문서 변환은 한글·Office 를 보이지 않게 띄워 PDF 로 저장합니다. 매크로는 실행하지 않고, 암호가 걸린 문서는 변환하지 않습니다.
  Excel 은 모든 시트를, TXT 는 맑은 고딕으로 PDF 를 만듭니다. 문서는 한 번에 하나씩 차례로 바꿉니다.
- 한글이 OTF 글꼴(Pretendard 등)을 PDF 에 잘못 넣어 글자가 깨지면, 그 문서만 Windows 의 `Microsoft Print to PDF` 프린터로 다시 만듭니다.
  이 프린터가 없거나 다시 만들지 못하면 처음 저장한 PDF 를 두고 알려 줍니다.
- PDF → 그림은 300dpi(A4 면 2481×3509px), 흰 바탕입니다. 한 쪽이면 `문서.jpg`, 여러 쪽이면 `문서 1쪽.jpg`, `문서 2쪽.jpg` … 를 만듭니다.
  큰 도면도 긴 변이 10,000px 를 넘지 않게 줄입니다.
- PDF 합치기는 PDF 만 2개 이상 끌어 왔을 때 메뉴 첫 조각에 나옵니다. 선택한 순서대로 합쳐 `첫파일 외 N개.pdf` 를 만듭니다.
  탐색기는 끌기를 시작할 때 잡은 파일을 맨 앞에 두므로, 처음 고른 파일을 잡고 끌어오면 고른 순서 그대로 합쳐집니다. 실제 순서는 기록 파일에 남습니다.
  쪽을 그림으로 바꾸지 않아 글자 선택과 벡터 품질이 그대로입니다. 책갈피(목차)는 옮기지 않습니다. 열 때 암호가 필요한 PDF 는 합칠 수 없습니다.
  합치는 동안에는 숨긴 임시 파일에 만들고, 다 쓴 뒤에야 `첫파일 외 N개.pdf` 가 나타나므로 덜 만들어진 파일을 열 일이 없습니다.
- PDF 나누기는 원본 옆에 `문서 1쪽.pdf`, `문서 2쪽.pdf` … 를 만듭니다. 여러 PDF 를 끌어 오면 각각 나누고, 1쪽짜리는 건너뜁니다.
  합치기와 같이 쪽을 그대로 옮겨 글자와 품질이 유지됩니다.

### 알림 영역 메뉴 (아이콘 오른쪽 클릭)

| 항목 | 설명 |
|---|---|
| 변환 취소 | 변환하는 동안에만 보입니다. 영상·오디오·PDF 는 바로 멈추고, Office 문서는 지금 바꾸는 파일까지만 마칩니다 |
| Shift 끌기로 변환 켜기 | 끄면 Shift 를 눌러도 메뉴가 뜨지 않습니다 |
| 탐색기·바탕화면에서만 작동 | 기본 켜짐. 끄면 브라우저 등 다른 프로그램에서 끌어 온 파일에도 반응합니다 (글자를 Shift+끌어 선택할 때 메뉴가 같이 뜰 수 있음) |
| Windows 시작 시 실행 | 로그인할 때 자동으로 켭니다 (`HKCU\...\Run`) |
| 기록 폴더 열기 | `%LOCALAPPDATA%\Citrus\citrus.log` — 실패한 변환의 이유가 남습니다 |

변환하는 동안 화면 오른쪽 아래(작업 표시줄 위)에 `Citrus 작업 중` 창이 진행률과 함께 떠 있다가 끝나면 사라집니다 (클릭은 아래 창으로 통과).
알림 영역 아이콘도 진행된 만큼 시계 방향으로 밝게 차오르고, 마우스를 올리면 `변환 중 37%` 처럼 보입니다.

설정은 `%APPDATA%\Citrus\settings.json` 에 저장됩니다.

## 설치

[Releases](../../releases) 에서 내려받습니다. 설명서는 `Citrus-Guide-v*.pdf` (원본: [docs/guide.html](docs/guide.html)) 입니다.

- **설치 파일 `Citrus-Setup-v*.exe` (추천)**: 내 계정(`%LOCALAPPDATA%\Programs\Citrus`)에 설치해 관리자 권한이 필요 없습니다.
  바탕화면 바로가기와 로그인 시 자동 실행은 설치할 때 고르고, 시작 메뉴에 시트러스·시트러스 설명서가 생깁니다. 제거는 Windows 설정 → 앱.
- **묶음 `Citrus-v*-win-x64.zip`**: 원하는 폴더에 풀고 `Citrus.exe` 를 실행합니다. `tools\ffmpeg.exe` 는 영상·오디오 변환에 쓰므로 같이 두세요.
- .NET 설치는 필요 없습니다. 서명하지 않은 프로그램이라 "Windows 의 PC 보호" 창이 뜰 수 있습니다.
  설치 파일 오른쪽 클릭 → **속성** → **차단 해제** 체크 후 실행하면 뜨지 않고, 이미 떴다면 **추가 정보 → 실행** 을 누르세요.
- Windows 10 (2004 이상) / 11, 64비트
- 관리자 권한으로 실행한 프로그램에서 끌어 온 파일은 Windows 보안 정책 때문에 받을 수 없습니다.

제작: **dlaclan**. 개인 프로젝트입니다.

## 개발

```powershell
dotnet test tests/Citrus.Core.Tests     # 형식 목록·파일 이름·ffmpeg 인자 테스트 (맥에서도 실행됨)
.\scripts\fetch-ffmpeg.ps1                  # src\Citrus\tools\ffmpeg.exe 받기 (처음 한 번)
.\scripts\fetch-hancom.ps1                  # 한글 보안 승인 모듈 받기 (처음 한 번, 없으면 HWP 변환 때 확인 창이 뜸)
dotnet run --project src/Citrus          # 실행
.\scripts\install-local.ps1                 # 이 PC 에 설치: %LOCALAPPDATA%\Programs\Citrus, 로그인 시 자동 실행, 바탕화면·시작 메뉴 바로가기
.\scripts\build-guide.ps1                   # docs\guide.html → docs\citrus-guide.pdf (Edge 필요)
```

- .NET 10 SDK 필요. 맥에서도 `dotnet build src/Citrus/Citrus.csproj` 로 컴파일까지는 확인할 수 있습니다 (실행은 Windows 에서만).
- `main` 에 올리면 GitHub Actions 가 Windows 에서 테스트·빌드합니다.
- `v1.0.0` 처럼 태그를 올리면 설치 파일(Inno Setup, `installer/Citrus.iss`)·zip·설명서 PDF 를 Releases 에 올립니다.
  Actions 에서 Release 를 손으로 돌리면 Releases 에 올리지 않고 만든 파일만 Artifacts 에 남겨 시험할 수 있습니다.

### 구조

| 위치 | 내용 |
|---|---|
| `src/Citrus.Core/` | Windows 와 무관한 규칙 — 형식 목록(`FormatCatalog`), 결과 파일 이름(`OutputPaths`), ffmpeg 인자(`FfmpegArguments`), 자막 변환(`SubtitleConverter`) |
| `src/Citrus/Interop/DragWatcher.cs` | 전역 저수준 마우스 훅. 왼쪽 버튼으로 끌어오는 중 Shift 가 눌리면 메뉴를 띄움 |
| `src/Citrus/Ui/RadialMenuWindow.*` | 귤 단면 모양 원형 메뉴 창 (Liquid Glass 풍 유리). 이 창이 드롭 대상이며, 항상 "복사" 로 답해 탐색기가 원본을 옮기지 않게 함 |
| `src/Citrus/Ui/TrayIcon.cs` | 알림 영역 아이콘·메뉴·알림 |
| `src/Citrus/Conversion/` | Magick.NET 이미지 변환, ffmpeg.exe 실행, 한글·Office 문서 → PDF (`DocumentConverter`), PDF → 그림 (`PdfPages`), PDF 합치기·나누기 (`PdfMerger`, `PdfSplitter`), 반디집 압축 (`Archiver`), 동시 변환 관리 |

### 다음에 할 일

아래 기능은 아직 없습니다.

- `Ctrl` + 끌기: 파일 도구 — 압축(비율·목표 용량), 자르기, 영상 자르기·나누기, PDF 쪽 골라 빼기, 메타데이터 삭제, QR 읽기
- `Alt` + 끌기: 파일 동작 — 복사, 이동, 경로 복사, 터미널 열기
- 한글·Office 가 없는 PC 를 위한 문서 변환 (LibreOffice 등), EPUB
- 탐색기 오른쪽 클릭 "변환" 메뉴

## 라이선스

이 저장소의 코드는 [MIT](LICENSE) 라이선스입니다. 함께 쓰는 외부 구성 요소는 아래처럼 각자의 라이선스를 따릅니다.

- 배포 zip 의 `tools\ffmpeg.exe` 는 [BtbN/FFmpeg-Builds](https://github.com/BtbN/FFmpeg-Builds) 의 GPL 빌드이며 라이선스는 `tools\FFMPEG-LICENSE.txt` 에 있습니다.
- 한글 보안 승인 모듈 `hancom\FilePathCheckerModuleExample.dll` 은 한컴이 공개한 예제([hancom-io/devcenter-archive](https://github.com/hancom-io/devcenter-archive))로, 저장소에 넣지 않고 빌드할 때 받습니다.
- 이미지 변환은 [Magick.NET](https://github.com/dlemstra/Magick.NET) (Apache-2.0) 을 씁니다.
- PDF 합치기·나누기는 [PDFsharp](https://docs.pdfsharp.net/) 6.2.4 (MIT) 를 씁니다. 6.5.0 부터 AGPL-3.0 이라 올리기 전에 라이선스를 확인해야 합니다.
