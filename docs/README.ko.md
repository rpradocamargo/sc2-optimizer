<p align="center"><img src="logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">StarCraft II를 성능 코어에서 실행합니다. 스위치 하나, 더 배울 것은 없습니다.</p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.ru.md">Русский</a> · <a href="README.ja.md">日本語</a> · <b>한국어</b> · <a href="README.zh-Hans.md">简体中文</a></p>

<p align="center">
  <img src="screenshots/ko/2-optimized-dark.png" width="420" alt="StarCraft II를 P 코어에서 실행 중인 SC2 Optimizer, 다크 테마">
  <img src="screenshots/ko/3-optimized-light.png" width="420" alt="같은 화면의 라이트 테마">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/ko%20dark.svg" width="200" alt="Microsoft에서 다운로드"></a>
</p>

## 하는 일

12세대 이후 Intel CPU는 빠른 **P 코어**와 작은 **E 코어**를 함께 씁니다. StarCraft II는 한두 개의 스레드에 크게 의존하는데, Windows가 이 스레드를 E 코어에 배치하면 큰 교전에서 끊김이 생깁니다.

SC2 Optimizer는 `SC2_x64.exe`가 시작되기를 기다렸다가 게임을 P 코어에 고정합니다. 많은 사람이 매 게임 전에 직접 실행하는 다음 명령과 같은 일입니다.

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F: P 코어는 논리 프로세서 0-11
```

차이점은 앱이 **사용자의** CPU의 P 코어를 Windows에서 직접 알아내고(`GetSystemCpuSetInformation`), 게임이 시작될 때마다 적용하며, 끄면 원래 선호도로 되돌린다는 것입니다.

E 코어가 없는 CPU(대부분의 AMD Ryzen, 구형 Intel)에서는 옮길 것이 없으므로, 앱이 그렇다고 솔직하게 알려 줍니다.

## 인터페이스 전체

| 설정 | 하는 일 |
|---|---|
| **최적화** 켬 / 끔 | 켬: StarCraft II가 시작하는 즉시 P 코어로 옮겨집니다. 끔: 게임이 바로 원래 선호도로 돌아갑니다. |
| **Windows 시작 시 실행** | 로그인하면 트레이에서 조용히 실행되어, 게임을 켜기 전에 준비를 마칩니다. 기본값은 꺼짐입니다. |
| **StarCraft II가 종료되면 닫기** | 켬: 게임과 함께 앱도 종료합니다. 끔: 트레이에 남아 다음 게임을 기다립니다. 기본값은 꺼짐입니다. |
| **자동 업데이트**(GitHub 버전) | GitHub에서 새 버전을 설치하고, 창이 닫혀 있고 게임이 실행 중이 아닐 때만 다시 시작합니다. 기본값은 켜짐입니다. Store 버전은 Store가 업데이트합니다. |
| **언어** (상단 바) | English, Español, Português (Brasil), Deutsch, Français, Italiano, Русский, 日本語, 한국어, 简体中文. 직접 고르기 전까지는 Windows 언어를 따릅니다. |
| **테마** (상단 바) | 달은 다크, 해는 라이트. 건드리지 않으면 Windows 설정을 따릅니다. |
| **후원하기** (상단 바) | 프로젝트를 응원하고 싶다면 PayPal이 열립니다. |

창을 닫아도 앱은 트레이에서 계속 감시합니다. 종료하려면 트레이 아이콘을 마우스 오른쪽 버튼으로 클릭하세요.

## 설치

- **Microsoft Store (권장)**: [Microsoft에서 다운로드](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct). Store 버전은 Microsoft 서명이 되어 있어 SmartScreen 경고가 뜨지 않고, 자동으로 업데이트됩니다.
- **GitHub**: [Releases](https://github.com/rpradocamargo/sc2-optimizer/releases)에서 `SC2Optimizer.exe`를 내려받아 실행하세요. 설치 프로그램도, 추가 런타임도 필요 없습니다(.NET Framework 4.8은 Windows 10과 11에 포함). 옆의 `.sha256` 파일로 다운로드를 확인할 수 있습니다.

> **Windows SmartScreen 경고.** GitHub 버전은 아직 코드 서명이 없어서, 처음 실행할 때 *"Windows의 PC 보호"* 창이 나타날 수 있습니다. **추가 정보**를 누른 뒤 **실행**을 누르세요. 서명되지 않은 새 앱이라면 모두 겪는 일이며, 다운로드당 한 번뿐입니다. Microsoft Store 버전은 Microsoft가 서명했기 때문에 이 경고가 나타나지 않습니다.

StarCraft II가 관리자 권한으로 실행 중이면, Windows는 일반 앱이 건드리지 못하게 합니다. 앱이 이를 알려 주고 관리자 권한으로 다시 시작하도록 제안합니다.

## 절대 하지 않는 일

인젝션, 후킹, 오버레이가 없고, 게임의 메모리나 파일을 건드리지 않습니다. 프로세스 하나에 Windows 표준 속성(`ProcessorAffinity`) 하나만 설정하며, 작업 관리자의 *선호도 설정*과 같은 항목입니다. 서비스나 전원 관리 옵션 변경도 없습니다. 네트워크 접근은 GitHub 버전의 업데이트 확인뿐이며, 끌 수 있습니다. Windows에 추가하는 것은 시작 프로그램 등록뿐이며, *Windows 시작 시 실행*을 켰을 때만 추가합니다.

설정은 `%APPDATA%\SC2Optimizer\settings.ini`에 저장됩니다.

## 후원

SC2 Optimizer는 무료이며 광고도 추적도 없습니다. 게임이 더 부드러워졌다면
[**PayPal로 후원**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6)해 주세요. *후원하기* 버튼은 앱 상단과 트레이 메뉴에도 있습니다.

## 라이선스

MIT. StarCraft는 Blizzard Entertainment, Inc.의 상표입니다. 이 프로젝트는 Blizzard와 제휴하거나 Blizzard의 보증을 받지 않았습니다.
