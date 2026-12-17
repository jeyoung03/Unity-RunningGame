# 🏃  Running Game

> GPS 기반 **러닝 기록 측정**, **펫 육성**, **TO-DO 일정 관리**를 하나로 통합한 Android 모바일 애플리케이션입니다.
>
> 러닝 활동과 일정 완료를 통해 인앱 화폐인 **RP(Running Point)**를 획득하고, 알을 부화시켜 나만의 농장에 귀여운 펫들을 수집할 수 있습니다.

## 📱 타깃 환경

* **플랫폼:** Android 8.0 이상
* **해상도:** FHD (`1080 x 1920`) 기준 UI 설계
* **저장 방식:** 기기 내 로컬 저장 (`PlayerPrefs`, 외부 서버 연동 없음)

## ✨ 주요 기능

### 1. 러닝 (GPS 트래킹)
* **실시간 측정:** Android Location Services API를 활용하여 거리(km), 경과 시간, 페이스(분/km), 속도(km/h), 칼로리를 실시간으로 측정 및 표시합니다.
* **러닝 제어:** 시작, 일시정지/재개, 종료 기능을 제공하며 종료 시 결과 화면(`RunningResultScene`)으로 이동합니다.
* **보상 지급:** 러닝 완료 시 경험치(EXP)와 RP가 자동 계산되어 지급됩니다.
  * *러닝 RP 획득 규칙:* `시간(분) × (10 - 페이스)` (페이스가 10 이상인 경우 최소값 `1` 지급)

### 2. 알 & 펫 육성 시스템
* **상점 및 알 구매:** 획득한 RP를 소모하여 상점에서 알을 구매합니다. (RP 부족 시 오류 안내)
* **부화장 (타이머):** 구매한 알은 일정 시간(노말 기준 3시간)이 지나면 부화하며, 완료 시 보유 펫 목록에 추가됩니다.
* **펫 농장:** 수집한 펫(고양이, 강아지, 햄스터 등)들이 메인 화면(`MainMenuScene`)의 농장 배경 위에서 자유롭게 이동하는 애니메이션을 확인할 수 있습니다.

### 3. TO-DO 일정 관리
* **일정 CRUD:** 최대 6개까지 일정을 추가, 수정, 삭제할 수 있습니다.
* **일일 반복(매크로):** 매일 반복되는 일정을 매크로로 지정하여 자동으로 생성되도록 관리합니다.
* **완료 보상:** 일정을 완료하면 사용자가 설정한 보상 규칙(`10 ~ 50 RP`)에 따라 즉시 RP가 지급됩니다.

### 4. RP 및 데이터 관리
* **실시간 RP 반영:** 러닝 및 TO-DO 완료로 얻은 RP는 농장 및 상점 화면에 실시간으로 반영됩니다.
* **로컬 저장 및 복원:** Unity `PlayerPrefs`에 JSON 형태로 데이터를 저장하며, 앱 비정상 종료 후 재실행 시에도 이전 상태를 복원합니다.

## 🛠️ 기술 스택

| 분류 | 기술 | 버전 | 용도 |
| :--- | :--- | :--- | :--- |
| **Game Engine** | Unity | 6.4 (6 이상) | 2D 렌더링, 애니메이션, Android 빌드 관리 |
| **Language** | C# | .NET 4.x 호환 | 게임 로직, 상태 제어, 이벤트 처리 |
| **UI System** | Unity UI, Input System | Latest | 화면 구성, 메뉴 인터페이스 (`1080x1920`) |
| **Data Storage** | PlayerPrefs (JSON) | Built-in | 로컬 키-값 데이터 저장 및 불러오기 |
| **Data Structure** | ScriptableObject | Latest | 알/펫 데이터 정의 및 에셋 기반 확장 |
| **Hardware API** | Android Location API | Android 8+ | GPS 위치 좌표 수신 및 거리 계산 |

## 🏗️ 시스템 아키텍처

* **싱글톤(Singleton) 패턴:** 게임 내 유일하게 존재해야 하는 핵심 매니저 클래스(`GameManager`, `GPSManager`, `RunningManager`, `PetManager`, `PetFarmManager`, `PlayerManager`, `TODOManager`, `SaveManager`, `SceneLoader`)를 싱글톤으로 구현하여 전역에서 일관되게 상태를 관리합니다.
* **데이터 흐름:**
  1. `GPS 센서` → `GPSManager` → `RunningManager` → `RunningUI` (실시간 거리/페이스/속도/칼로리)
  2. `러닝 종료` → `SaveManager`(기록 저장), `PlayerManager`(EXP), `PetManager`(RP)
  3. `TODO 완료` → `TODOManager` → `PetManager`(RP)
  4. `알 구매/부화` → `PetManager` → `PetFarmManager`(농장 펫 생성)
  5. `앱 시작/종료` ↔ `SaveManager` ↔ `PlayerPrefs` (전체 데이터 직렬화/역직렬화)
* **확장성 및 유지보수:**
  * 펫 및 알 데이터는 `ScriptableObject`로 모듈화되어 있어 코드 수정 없이 에셋 파일 추가만으로 확장이 가능합니다.
  * TO-DO 최대 개수(기본 6개)는 상수값 변경으로 손쉽게 확장할 수 있습니다.
  * 향후 클라우드 저장(Google Play Games API 등) 연동 시 `SaveManager.cs`만 수정하여 전체 시스템에 반영할 수 있습니다.

## 📂 디렉터리 구조

```text
Rplanner/
└── Assets/
    ├── Scenes/                 # 게임 씬 (BootScene, MainMenuScene, RunningScene, RunningResultScene)
    ├── PreFabs/                # 프리팹 (PetInfo, PetObject, RecordItem, TODOPreFabs)
    ├── Sprites/                # 이미지 에셋 (Egg/NormalEgg, Pet/common/Cat, Dog, Hamster)
    └── Script/
        ├── Core/               # 핵심 매니저 (GameManager.cs, SceneLoader.cs)
        ├── Data/               # 데이터 모델 및 저장 (SaveManager, TODOManager, *Data.cs, RunningRecord.cs)
        ├── Pet/                # 펫 시스템 (PetController.cs, PetFarmManager.cs, PetManager.cs)
        ├── Player/             # 플레이어 관리 (PlayerManager.cs)
        ├── Running/            # 러닝 및 GPS (GpsManager.cs, RunningManager.cs)
        └── UI/                 # UI 컨트롤러 (MainMenuUI, RunningUI, ResultUI, ShopUI, HatcheryUI, TODOUI 등)
```

## 🗄️ 데이터 모델 (PlayerPrefs & ScriptableObject)

| 클래스명 | 주요 속성 | 설명 |
| :--- | :--- | :--- |
| **`PlayerData`** | `playerName`, `currentExp`, `level`, `totalExp`, `totalDistance`, `totalRunCount` | 플레이어 레벨, 경험치, 누적 러닝 통계 |
| **`RunningRecord`** | `date`, `totalDistance`, `avgSpeed`, `avgPace`, `calories`, `route` | 개별 러닝 기록 및 GPS 경로 좌표(`List<Vector2>`) |
| **`EggData`** | `eggName`, `grade`, `eggSprite`, `price`, `hatchTime`, `possiblePets` | 알 종류, 가격, 부화 시간, 부화 가능 펫 목록 |
| **`PetData`** | `petName`, `description`, `grade` | 펫 이름, 설명, 등급(`PetGrade`) |
| **`TODOData`** | `id`, `content`, `rewardRP`, `isComplete`, `isRepeat`, `createDate` | 일정 내용, 완료/반복 여부, 지급 RP |

## ⚡ 비기능 요구사항 (성능 및 보안)

* **GPS 수집 주기:** 초당 1회 이상 위치 데이터 수집 및 거리 누적 계산 (`<= 1초`)
* **반응 속도:** 데이터 저장/로드 `0.5초` 이내, 화면 전환 `2초` 이내
* **자원 및 용량:** 앱 설치 용량 `500MB` 이하, 백그라운드 GPS 측정 배터리 소모 시간당 `10%` 이하
* **보안:** 모든 사용자 데이터는 기기 내 로컬(`PlayerPrefs`)에만 저장되며 외부 서버로 전송되지 않음
<img width="157" height="312" alt="image07" src="" />


## 실행화면
<p align="center">
  <img src="https://github.com/user-attachments/assets/2b2ab320-2ffb-411b-acd4-5bdcf3e1e093" width="24%" />
  <img src="https://github.com/user-attachments/assets/c295b549-71bd-4e86-bb4f-959bcf8b3a6d" width="24%" />
 <img src="https://github.com/user-attachments/assets/267501e2-b269-4af3-9be1-b6afc90bcb40" width="24%" />
</p>

<br>

<p align="center">
  <img src="https://github.com/user-attachments/assets/323f5123-a44c-46bb-867c-4077e92e7aed" width="35%" />

</p>

## 프로젝트 산출물(Docs)
* [ 요구사항 명세서 바로가기](./docs/러닝게임_요구사항명세서.pdf)
* [ 시스템 설계서 바로가기](./docs/러닝게임_설계서.pdf)
