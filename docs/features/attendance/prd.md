# 출석체크 PRD

- 기준 문서: [spec.md](spec.md) (확정스펙), [spec-original.md](spec-original.md) (원본 기능 정의서)

> **정의서와 다르면 이 문서를 따른다.** 정의서([spec.md](spec.md))와 다른 곳은 아래와 같다.
>
> - **앱 복귀 갱신:** 정의서는 `RedDot`을 씬 진입, 받기, 팝업 닫기 때만 갱신한다. 이 문서는 앱이 돌아올 때도 매니저가 변경 이벤트를 한 번 내서 `RedDot`과 열린 팝업을 다시 그린다(ADR-5).
> - **오늘 날짜 출처:** 정의서의 코드 배치에 없는 `IDateProvider`와 `DeviceDateProvider`를 `4.Domain`에 더한다. 매니저가 오늘 날짜를 물어 엔티티에 넘긴다(ADR-7).
> - **보상 표 검사:** 정의서는 "7줄이 아니면 오류"만 정했다. 이 문서는 재화 종류와 금액도 검사하고, 검사는 `AttendanceRewardTableSO`에 둔다. 매니저가 시작할 때 불러 틀리면 예외를 던진다(ADR-3).
> - **연출과 칸 표시:** 정의서는 받을 때 `Confetti`, `FxGlow`, `FxRays`를 재생한다고만 적었다. 이 문서는 프리팹에 켜져 있는 연출을 팝업이 시작할 때 끄고, 받을 때 켠다. 받은 칸은 `Check` 하나를 켜서 표시한다(`DoneCover`와 `CheckIcon`이 그 안에 있다)(ADR-4).
> - **추가 파일:** 보상 표 한 줄인 `AttendanceReward`, "HUD 출석 버튼"의 스크립트 `UI_AttendanceButton`(ADR-6)
> - **테스트:** 정의서의 엔티티 테스트 다섯 가지에 보상 표 검사 테스트를 더하고, 앱 복귀 갱신은 Play로 확인한다(ADR-10).
> - **수령 순서 확인:** 정의서는 지급 순서(검사 → 출석 기록 → 재화 지급)만 정했다. 이 문서는 그 순서를 EditMode가 아니라 Play로 확인한다. 유스케이스가 매니저 싱글톤에 기대기 때문이다. 재화 지급 직전에 Play를 멈추고 다시 들어와, 출석 기록만 남고 재화는 늘지 않았는지 본다(ADR-9, ADR-10).

## 1. 개요

플레이어가 하루에 한 번 출석 보상을 받는 기능이다. 보상은 7일 단위로 반복된다.

- **목표:** 매일 게임에 들어올 이유를 만든다.
- **핵심 흐름:** 로그인 후 GameScene에 들어오면, 받을 보상이 있을 때 출석 팝업이 자동으로 열린다. 받기 버튼을 누르면 오늘 칸의 보상을 받는다.
- **출석 방식:** 누적 출석이다. 하루를 빠져도 진행이 유지되고, 7일째 다음은 다시 1일째다.
- **하루 기준:** 기기 현지 시간의 자정이다.
- **저장:** 계정마다 이 기기의 `PlayerPrefs`에 저장한다.

## 2. 사용자 스토리


| #    | 사용자 스토리                                    | 인수 조건                                                                   |
| ---- | ------------------------------------------ | ----------------------------------------------------------------------- |
| US-1 | 플레이어로서, 게임에 들어왔을 때 오늘 출석 보상이 있으면 바로 알고 싶다. | 받을 보상이 있으면 GameScene에 들어올 때 팝업이 자동으로 열린다. 이미 받은 날에는 열리지 않는다.            |
| US-2 | 플레이어로서, 버튼을 눌러 직접 보상을 받고 싶다.               | `ClaimButton`을 누르면 오늘 칸의 재화가 지급되고 연출이 재생된다. 그 칸은 받음으로 표시되고 버튼은 꺼진다.     |
| US-3 | 플레이어로서, 하루를 빠져도 진행이 사라지지 않았으면 좋겠다.         | 며칠 빠진 뒤 받으면 마지막으로 받은 칸의 다음 칸을 받는다.                                      |
| US-4 | 플레이어로서, 7일을 다 받은 뒤에도 계속 보상을 받고 싶다.         | 7일째를 받은 다음 출석은 1일째 칸부터 다시 시작한다.                                         |
| US-5 | 플레이어로서, 언제든 출석 현황을 보고 싶다.                  | HUD `AttendanceButton`을 누르면 받을 수 있든 없든 팝업이 열린다. 받은 칸, 오늘 칸, 남은 칸이 구분된다. |
| US-6 | 플레이어로서, 받을 보상이 남아 있으면 알림을 보고 싶다.           | 오늘 받을 보상이 남아 있으면 `RedDot`이 켜지고, 받으면 꺼진다.                                |
| US-7 | 플레이어로서, 게임을 켜 둔 채 자정이 지나도 새 날 보상을 받고 싶다.   | 자정이 지난 뒤 팝업을 열거나 버튼을 누르면 새 날로 판정한다.                                     |
| US-8 | 기획자로서, 코드를 고치지 않고 보상 수치를 바꾸고 싶다.           | 7일 보상은 `AttendanceRewardTable.asset`에서 바꾸며, 팝업 칸의 아이콘과 금액이 표를 따라 그려진다.  |
| US-9 | 운영자로서, 같은 날 보상이 두 번 지급되지 않기를 원한다.          | 같은 날 두 번 받을 수 없다. 기기 날짜를 과거로 되돌려도 받을 수 없다.                              |


## 3. 기술 결정

### ADR-1. 출석 방식: 누적 출석

- **Context:** 원본 기능 정의서는 "출석체크 횟수 별 보상 리스트"와 "7일마다 반복"만 정했다. 하루를 빠졌을 때 진행을 유지할지 처음으로 돌릴지는 정하지 않았다.
- **Decision:** 누적 출석으로 한다. 보상을 받은 횟수로 진행하고, 빠진 날은 진행에 영향을 주지 않는다. 7일째를 받은 다음은 1일째부터 다시 시작한다.
- **Alternatives:**
  - 연속 출석: 하루라도 빠지면 1일째로 돌아간다. 원본이 "횟수"라고 적은 것과 맞지 않고, 진행이 끊긴 플레이어가 돌아올 동기를 잃는다.
- **Consequences:**
  - 저장할 값이 마지막으로 받은 날짜와 총 횟수 둘로 줄어든다(ADR-8). 빠진 날을 계산할 필요가 없다.
  - 매일 들어오게 만드는 압박은 연속 출석보다 약하다.

### ADR-2. 하루 기준: 기기 현지 시간과 시간 되돌리기 방지

- **Context:** 원본은 "00시 00분 ~ 23시 59분 59초"를 하루로 정했지만 어느 시계로 잴지는 정하지 않았다. 프로젝트에는 아직 서버가 없고, 저장은 모두 `PlayerPrefs`다.
- **Decision:** 기기 현지 시간의 자정으로 하루를 나눈다. 기기 날짜가 마지막으로 받은 날짜보다 과거면 받을 수 없다. 오늘 날짜를 어디서 얻는지는 ADR-7에서 정한다.
- **Alternatives:**
  - 한국 시간(UTC+9) 고정: 해외 시간대 플레이어의 "하루"와 어긋난다.
  - 서버 시간: 조작을 막을 수 있지만 지금 서버가 없다.
- **Consequences:**
  - 같은 날 두 번 받기와 날짜를 되돌려 다시 받기는 막힌다.
  - 기기 시간을 앞으로 돌려 미리 받는 것은 막지 못한다. 로컬 저장의 한계로 받아들인다.

### ADR-3. 보상 데이터: ScriptableObject 7일 표

- **Context:** 보상 수치는 기획이 자주 바꾸는 값이다. 업그레이드는 이미 `UpgradeSpecTableSO`로 기획 값을 데이터로 빼 두었다. 프리팹 `UI_AttendancePopup`에는 칸마다 예시 보상이 적혀 있다.
- **Decision:**
  - `Assets/07_Data/AttendanceRewardTable.asset`(`AttendanceRewardTableSO`)에 재화 종류와 금액 7줄을 둔다. 초깃값은 프리팹 예시를 따른다(100 골드 / 100 골드 / 젬 5 / 100 골드 / 100 골드 / 젬 5 / 젬 5). 매 주기 같은 표를 쓴다. 칸의 아이콘과 금액은 표를 보고 그린다.
  - 표 검사는 `AttendanceRewardTableSO`에 둔다. 줄이 정확히 7개인지, 줄마다 재화 종류가 골드나 젬인지, 금액이 0보다 큰 유한한 수인지 본다.
  - `AttendanceManager`가 시작할 때(`OnAwake`) 검사를 부르고, 틀리면 무엇이 틀렸는지 적어 예외를 던진다. `UpgradeManager`가 업그레이드 표를 확인하는 방식과 같다.
- **Alternatives:**
  - 코드에 상수로 박기: 수치를 바꿀 때마다 코드 수정과 빌드가 필요하다.
  - 프리팹 글자를 그대로 쓰기: 값의 출처가 화면에 묶여 지급 로직이 읽을 수 없다.
  - 주기마다 보상이 커지는 표: 원본에 없는 규칙이다.
  - 검사를 매니저 안에 두기(`UpgradeManager` 방식): 매니저는 `MonoBehaviour`라 검사 규칙만 떼어 EditMode로 테스트할 수 없다.
  - 검사 없이 받을 때 실패시키기: 잘못된 표가 플레이어가 받는 순간에야 드러난다.
- **Consequences:**
  - 좋은 점: 기획이 Inspector에서 수치를 바꾸면 지급과 화면이 함께 바뀐다.
  - 좋은 점: 표가 틀리면 GameScene을 여는 순간 예외로 드러나고, 검사 규칙은 EditMode로 테스트할 수 있다(ADR-10).
  - 단점: 표가 틀리면 출석뿐 아니라 매니저 초기화가 멈춰, 출석 기능 전체가 동작하지 않는다.
  - 단점: 업그레이드는 검사가 매니저에 있어, 두 기능의 검사 위치가 다르다.

### ADR-4. 화면 흐름: 자동으로 열고 버튼으로 받기

- **Context:** 프리팹에는 `ClaimButton`, 칸별 `Highlight`·`DoneCover`·`Check`, 연출(`Confetti`, `FxGlow`, `FxRays`)이 있고, HUD에는 `AttendanceButton`과 `RedDot`이 있다. 프로젝트 규칙은 제공된 프리팹을 그대로 쓰라고 한다.
- **Decision:**
  - 로그인 후 GameScene에 들어왔을 때 오늘 받을 보상이 있으면 팝업을 자동으로 연다.
  - 보상은 `ClaimButton`을 눌러야 받는다.
  - HUD 버튼은 언제나 팝업을 연다.
  - `RedDot`은 받을 보상이 남아 있을 때만 켠다.
  - 받지 않고 닫으면 그 접속 동안 자동으로 다시 열지 않는다.
  - **프리팹 시작 상태:** `UI_AttendancePopup` 프리팹은 1일째를 받고 2일째가 오늘인 예시 상태로 저장돼 있다. 연출 오브젝트(`Confetti`, `Slot7/FxGlow`, `Slot7/FxRays`)도 켜진 채다. `UI_AttendancePopup`은 시작할 때 이 연출을 끄고, 7칸의 `Check`와 `Highlight`를 출석 기록에 맞춰 모두 다시 켜고 끈다.
  - **칸 표시:** 받은 칸은 `Check`를 켠다. `DoneCover`와 `CheckIcon`은 `Check` 안에 있어 함께 켜진다. 오늘 받을 칸은 `Highlight`를 켠다.
  - **받을 때 연출:** `Confetti`, `FxGlow`, `FxRays`를 켠다. 프리팹에 Animator나 ParticleSystem이 없으므로 연출은 오브젝트를 켜고 끄는 것으로 한다.
  - `Slot7/FxSparkle`은 정의서의 연출 목록에 없어 7일째 칸의 장식으로 보고 건드리지 않는다.
- **Alternatives:**
  - 로그인 순간 자동 지급: 직접 받는 순간의 연출과 손맛이 없다.
  - 자동으로 열지 않음: 출석을 놓치기 쉬워 기능의 목적이 약해진다.
  - 프리팹에서 연출을 꺼서 저장하기: 프리팹은 Unity Editor에서 고쳐야 하고, 누가 다시 켜서 저장하면 문제가 돌아온다. 코드가 시작할 때 끄면 프리팹 상태와 상관없이 같은 화면이 나온다.
- **Consequences:**
  - 좋은 점: 접속만 한 날은 출석으로 세지 않는다. 출석 기록은 보상을 받은 순간에만 바뀐다.
  - 좋은 점: 준비된 UI 에셋을 모두 쓰고, 프리팹에 남은 예시 상태가 화면에 새어 나오지 않는다.
  - 단점: 연출이 켜고 끄기뿐이라 움직임이 없다. 움직이는 연출은 별도 작업이 필요하다.
  - 단점: `FxSparkle`을 장식으로 본 것은 프리팹 이름과 위치로 짐작한 것이다. 디자인 의도가 다르면 다시 정해야 한다.

### ADR-5. 자정 처리: 열 때, 누를 때, 앱이 돌아올 때 다시 판정

- **Context:** 게임을 켜 둔 채 자정이 지날 수 있고, 모바일에서는 앱을 백그라운드에 둔 채 날이 바뀌는 경우가 흔하다. 아웃게임 규칙은 `Update`에서 값을 읽지 않고 이벤트로만 다시 그리라고 한다.
- **Decision:**
  - 받을 수 있는지는 팝업을 열 때와 `ClaimButton`을 누를 때 그 순간의 날짜로 다시 판정한다.
  - `AttendanceManager`가 `OnApplicationFocus(true)`로 앱 복귀를 감지해 `OnAttendanceChanged`를 한 번 낸다. `RedDot`과 열린 팝업은 이 이벤트 하나를 받아 다시 그린다.
  - `RedDot`은 그 밖에 씬에 들어올 때, 보상을 받을 때, 팝업을 닫을 때 갱신한다.
  - 실시간 자정 타이머는 두지 않는다.
- **Alternatives:**
  - 화면마다 앱 복귀 감지: `RedDot`과 출석 팝업이 각자 감지하면 서로 다른 때에 바뀐다. 매니저 한 곳에서 이벤트를 내면 둘이 같은 순간에 바뀐다.
  - 자정 감지 타이머: 주기적으로 시간을 봐야 해서 `Update`를 쓰지 않는 규칙과 맞지 않는다. 얻는 것은 앱을 켜 둔 채 자정을 넘긴 경우의 `RedDot` 몇 분 차이뿐이다.
  - 앱 복귀 처리 없음: 밤새 백그라운드에 둔 앱으로 돌아왔을 때 `RedDot`이 꺼진 채로 남는다.
- **Consequences:**
  - 좋은 점: 판정이 실행 순간마다 엔티티 한 곳에서 일어나므로 하루 한 번 규칙이 어떤 경우에도 지켜진다.
  - 좋은 점: 백그라운드에서 날이 바뀐 뒤 돌아오면 `RedDot`과 팝업이 함께 새 날로 바뀐다.
  - 단점: 앱을 켜 둔 채 자정을 넘기면 팝업을 열기 전까지 `RedDot`이 바로 켜지지 않는다.
  - 단점: 앱 복귀 이벤트는 출석 기록이 바뀌지 않아도 나간다. "바뀌면 이벤트를 한 번 부른다"는 매니저 규칙을 "다시 판정할 때가 됐다"까지 넓혀 쓰는 셈이다.
  - 단점: `OnApplicationFocus`는 앱 시작 직후나 에디터 창을 오갈 때도 불린다. 그때마다 화면을 한 번 더 그리지만 결과는 같다.
  - 단점: Unity 콜백에 묶여 EditMode로 확인할 수 없어 Play로 확인한다(ADR-10).

### ADR-6. 코드 구조: 파일, 폴더, 이름 구성

- **Context:** 업그레이드를 엔티티, 읽기 전용 인터페이스, 매니저, 유스케이스로 만들어 봤다. 출석도 같은 모양이어야 받은 코드를 읽고 검수할 수 있다. 아웃게임 규칙은 엔티티가 상태 변경 메서드를 갖되 바깥에는 `IReadOnly…`만 내보내고, Manager만 상태를 바꾸게 한다.
- **Decision:** 업그레이드와 같은 모양으로 만든다. 이름은 확정스펙(`spec.md`)의 코드 배치 표를 따른다. `AttendanceRecord` 엔티티가 총 횟수와 마지막으로 받은 날짜를 들고, 규칙 메서드는 오늘 날짜를 인자로 받는다. 오늘 날짜는 매니저가 `IDateProvider`에 물어서 넘긴다(ADR-7).
  
  | 계층         | 경로                                                  | 파일                                   | 하는 일                                                                                                                          |
  | ---------- | --------------------------------------------------- | ------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------- |
  | Domain     | `Assets/01_Script/Outgame/Attendance/4.Domain/`     | `AttendanceRecord.cs`                | 엔티티. `ClaimCount`, `LastClaimDate`, `NextDay`(= `ClaimCount % 7 + 1`), `CanClaim(DateTime today)`, `TryClaim(DateTime today)` |
  | Domain     | 같음                                                  | `IReadOnlyAttendanceRecord.cs`       | 읽기 전용 약속. 상태 변경 메서드 없음                                                                                                        |
  | Domain     | 같음                                                  | `IAttendanceRepository.cs`           | 저장소 약속(ADR-8)                                                                                                                 |
  | Domain     | 같음                                                  | `IDateProvider.cs`                   | 오늘 날짜를 주는 약속(ADR-7)                                                                                                           |
  | Domain     | 같음                                                  | `DeviceDateProvider.cs`              | 기기 현지 날짜(`DateTime.Now.Date`)를 돌려줌(ADR-7)                                                                                     |
  | Domain     | 같음                                                  | `AttendanceReward.cs`                | 보상 표 한 줄(재화 종류, 금액). `UpgradeSpec`과 같은 역할                                                                                     |
  | Domain     | 같음                                                  | `AttendanceRewardTableSO.cs`         | 7일 보상 표와 표 검사(ADR-3). `UpgradeSpecTableSO`와 같은 모양                                                                             |
  | Repository | `Assets/01_Script/Outgame/Attendance/5.Repository/` | `PlayerPrefsAttendanceRepository.cs` | 계정별 `PlayerPrefs` 저장                                                                                                          |
  | Manager    | `Assets/01_Script/Outgame/Attendance/3.Manager/`    | `AttendanceManager.cs`               | 엔티티와 보상 표를 들고, 받으면 저장 후 `OnAttendanceChanged`를 한 번 부름. 앱 복귀 때도 한 번 부름(ADR-5)                                                  |
  | UseCase    | `Assets/01_Script/Outgame/Attendance/2.UseCase/`    | `ClaimAttendanceUseCase.cs`          | `CanClaim()`, `Execute()`. 지급 순서는 ADR-9                                                                                       |
  | UI         | `Assets/01_Script/UI/Attendance/`                   | `UI_AttendancePopup.cs`              | 7칸 그리기, 받기, 연출, 자동 열기                                                                                                         |
  | UI         | 같음                                                  | `UI_AttendanceButton.cs`             | HUD 버튼으로 팝업 열기, `RedDot`                                                                                                      |
  | 테스트        | `Assets/01_Script/Tests/Editor/Attendance/`         | `AttendanceRecordTests.cs`           | 엔티티 규칙(ADR-10)                                                                                                                |
  | 테스트        | 같음                                                  | `AttendanceRewardTableTests.cs`      | 보상 표 검사(ADR-10)                                                                                                               |
  | 데이터        | `Assets/07_Data/`                                   | `AttendanceRewardTable.asset`        | 보상 표 값(ADR-3)                                                                                                                 |
  
  - 유스케이스 폴더는 아웃게임 규칙과 Upgrade를 따라 `2.UseCase`로 쓴다. Account의 `02.UseCase`는 따르지 않는다.
  - `AttendanceManager`는 `CurrencyManager`, `UpgradeManager`처럼 GameScene의 `--- Manager ---` 아래에 두고, 로그인한 이메일이 없으면 LoginScene을 연다.
- **Alternatives:**
  - 불변 값 객체 `AttendanceState`를 통째로 바꿔 끼우기(Currency 방식): 테스트는 조금 더 쉽지만, 업그레이드와 모양이 달라 검수할 때 두 방식을 오가야 한다. 계정마다 이어지는 상태라 규칙상으로도 값 객체보다 엔티티에 가깝다.
  - `IAttendanceService`에 판정과 저장을 맡기기(Account의 `IAuthService` 방식): 날짜 규칙이 Repository 계층에 들어가 Domain이 비고, `PlayerPrefs`와 묶여 EditMode 테스트가 어렵다. 서버 전환이 깔끔하다는 장점은 있지만, 서버 전환은 어느 안이든 수령 유스케이스를 서버 응답을 기다리게 바꿔야 하므로 고르는 기준으로 삼지 않았다.
- **Consequences:**
  - 좋은 점: 파일 구성과 이름이 Upgrade와 짝을 이뤄 읽고 검수하기 쉽다. 날짜 규칙이 Unity를 모르는 엔티티에 있어, 날짜를 넣어 가며 EditMode로 바로 테스트할 수 있다.
  - 단점: 출석 기록은 계정마다 하나뿐인데도 엔티티, 읽기 전용 인터페이스, 저장소 약속, 날짜 약속까지 테스트를 빼고도 코드 파일이 12개로 늘어난다. 업그레이드보다 상태가 단순한 기능에 같은 무게의 구조를 쓰는 셈이다.
  - 단점: 유스케이스 메서드가 `CanClaim`이라 업그레이드의 `CanExecute`와 이름이 다르다. 확정스펙의 이름을 따랐다.
  - 참고: 확정스펙의 코드 배치 표에 없는 파일 네 개를 더했다. `IDateProvider`, `DeviceDateProvider`(ADR-7), 보상 표 한 줄인 `AttendanceReward`, 스펙에서 "HUD 출석 버튼"으로만 적은 `UI_AttendanceButton`이다.

### ADR-7. 오늘 날짜: 매니저가 IDateProvider에 묻기

- **Context:** 엔티티의 규칙 메서드는 오늘 날짜를 인자로 받는다(ADR-6). 누군가는 실제 날짜를 얻어 넘겨야 한다. 기존 코드에서 상태를 들고 저장소를 만드는 곳은 매니저다.
- **Decision:** `IDateProvider`(오늘 날짜를 돌려주는 약속)와 구현 `DeviceDateProvider`를 둘 다 `4.Domain`에 둔다. `AttendanceManager`가 시작할 때(`SingletonBehaviour`의 `Awake`가 부르는 `OnAwake`) 구현을 한 줄로 만들어 들고, 판정과 수령 때마다 오늘 날짜를 물어 엔티티에 넘긴다. `DateTime.Now`는 `DeviceDateProvider` 한 곳에서만 읽는다.
- **Alternatives:**
  - 구현을 `5.Repository`에 두기: 아웃게임 규칙상 바깥 자원을 읽는 구현의 자리지만, `DeviceDateProvider`는 기기 시계를 읽는 짧은 코드다. 이것 하나 때문에 저장소가 아닌 구현을 Repository에 두는 예외를 규칙 문서에 더할 일이 아니다.
  - 유스케이스가 `DateTime.Now`를 읽어 넘기기: UI가 받을 수 있는지 물을 때(`RedDot`, 칸 강조)마다 날짜를 직접 구해야 해서, 날짜를 읽는 곳이 여러 군데로 흩어진다.
  - 엔티티가 `DateTime.Now`를 직접 읽기: 테스트에서 날짜를 바꿀 수 없다.
  - UI가 날짜를 구해 넘기기: 화면이 규칙에 필요한 값을 만들게 되어 계층이 거꾸로 선다.
- **Consequences:**
  - 좋은 점: 날짜를 읽는 곳이 한 곳이라, 다른 날짜 출처로 바꿀 때 구현 하나만 갈아 끼우면 된다.
  - 좋은 점: 엔티티 테스트에는 날짜를 직접 넣으므로 `IDateProvider`의 가짜 구현이 필요 없다.
  - 단점: 파일이 두 개(약속, 구현) 는다.
  - 단점: Domain에 `DateTime.Now`를 읽는 코드가 생긴다. "Domain은 Unity와 저장 방법을 모른다"는 규칙에는 어긋나지 않지만, Domain의 다른 파일과 달리 바깥 상태(기기 시계)에 기댄다.
  - 단점: 매니저가 엔티티 규칙에 날짜를 넘겨 판정을 부르는 자리가 된다. "어떤 일이 허락되는지는 정하지 않는다"는 매니저 규칙에 어긋나지 않도록, 판정 자체는 엔티티가 하고 매니저는 결과만 전한다.
  - TODO: 매니저 자체를 EditMode에서 테스트할지는 정하지 않았다. 매니저는 `MonoBehaviour`라 `IDateProvider`를 바꿔 끼울 주입 방법이 따로 필요하다. 업그레이드도 매니저 테스트가 없으므로, 엔티티 테스트로 충분한지 구현 후 판단한다.

### ADR-8. 저장 구조: 마지막으로 받은 날짜와 총 횟수

- **Context:** 원본은 "계정 별로 하나의 로그인 정보 저장"을 요구한다. 기존 저장소는 모두 `{email}_기능_항목` 키로 `PlayerPrefs`에 계정별로 저장하고, 업그레이드 저장소는 원시 값(레벨)만 읽고 쓰며 엔티티는 매니저가 만든다.
- **Decision:** 계정마다 두 값을 저장한다.
  - `{email}_Attendance_LastClaimDate`: `yyyy-MM-dd` 고정 형식
  - `{email}_Attendance_ClaimCount`: 지금까지 받은 총 횟수

  `IAttendanceRepository`는 업그레이드 저장소처럼 원시 값만 다룬다(총 횟수와 마지막으로 받은 날짜를 읽고 쓰기). 매니저가 읽은 값으로 `AttendanceRecord`를 만든다. 다음 칸은 `ClaimCount % 7 + 1`로 계산한다. 값이 없거나 읽을 수 없으면 한 번도 받지 않은 상태(날짜 없음, 0회)로 본다.
- **Alternatives:**
  - 날짜 + 이번 주기의 칸 번호(0~6): "7일째 직후"와 "처음"이 둘 다 0이 되어 날짜까지 봐야 구분된다.
  - 받은 날짜를 모두 목록으로 저장: 쓰는 곳이 없다. 통계 화면은 범위 밖이다.
  - 저장소가 `AttendanceRecord` 엔티티를 직접 돌려주기: 저장소가 엔티티 생성 규칙을 알게 되고, 업그레이드 저장소와 모양이 달라진다.
- **Consequences:**
  - 좋은 점: 두 값으로 "오늘 받을 수 있나"와 "몇째 칸인가"를 모두 판정한다. 총 횟수는 늘어나기만 해서 저장값만 보고도 상태를 알 수 있다.
  - 단점: 두 값을 따로 저장하므로, 저장 도중 앱이 꺼지면 둘이 어긋날 수 있다. 매니저가 불러올 때 엔티티 생성자가 막는 값(음수 횟수 등)은 기본값으로 되돌린다.

### ADR-9. 지급 순서: 검사, 출석 기록, 재화 지급

- **Context:** 버튼 한 번에 출석 기록과 재화 잔액 두 저장소가 바뀐다. `PlayerPrefs`로는 두 저장을 하나의 트랜잭션으로 묶을 수 없다. 아웃게임 규칙은 중간에 실패해도 바뀐 상태가 남지 않게 순서를 짜라고 한다.
- **Decision:** `ClaimAttendanceUseCase.Execute`가 업그레이드 구매처럼 다음 순서로 실행한다.
  1. `CanClaim`: 오늘 받을 수 있는지 `AttendanceManager`에 묻고, 보상 표에서 오늘 칸의 보상을 읽는다.
  2. `AttendanceManager`의 수령 메서드로 출석 기록을 바꾸고 저장한다.
  3. `CurrencyManager.Add`로 재화를 지급한다.
- **Alternatives:**
  - 검사 → 재화 지급 → 출석 기록: 두 저장 사이에 앱이 꺼지면 같은 날 보상을 다시 받는다. 강제 종료로 반복할 수 있는 악용 경로가 된다.
- **Consequences:**
  - 좋은 점: 실패할 수 있는 일은 모두 저장 전에 끝난다.
  - 단점: 두 저장 사이에 앱이 꺼지면 그날 보상 하나를 잃는다. 확률이 아주 낮고 악용할 수 없으므로 받아들인다.
  - TODO: 서버가 날짜를 판정하게 바뀌면 이 유스케이스가 서버 응답을 기다리게 바뀐다. 서버 API와 응답 형식이 정해지지 않았고 프로젝트에 비동기 라이브러리도 아직 없어서, 기다리는 방식(코루틴, `async`/`await` 등)은 지금 정할 수 없다.

### ADR-10. 확인 방법: 엔티티와 보상 표는 EditMode, 화면과 앱 복귀는 Play

- **Context:** 날짜 규칙은 Unity를 모르는 엔티티에, 표 검사는 `AttendanceRewardTableSO`에 있다. 자동 열기, 연출, 앱 복귀 이벤트는 씬과 Unity 콜백에 묶여 있다. 기존 테스트는 `Tests/Editor`의 EditMode 단위 테스트뿐이다.
- **Decision:**
  - EditMode: `AttendanceRecordTests`가 엔티티에 날짜를 직접 넣어 확정스펙의 다섯 경우를 확인한다. 처음 받기, 같은 날 두 번 받기, 날짜를 과거로 되돌린 뒤 받기, 7일째를 받은 다음 1일째로 돌아가기, 며칠 빠진 뒤 받기(다음 칸으로 이어짐).
  - EditMode: `AttendanceRewardTableTests`가 `ScriptableObject.CreateInstance`로 표를 만들어 검사를 확인한다. 7줄이면 통과, 6줄이나 8줄이면 실패, 금액이 0 이하면 실패.
  - Play: 로그인 후 자동 열기, 시작할 때 연출이 꺼져 있는지, 받기와 연출, `RedDot` 켜짐과 꺼짐, 앱 복귀 때 `RedDot`과 열린 팝업이 함께 바뀌는지, 수령 순서(재화 지급 직전에 멈춰도 출석 기록이 먼저 저장돼 있는지, ADR-9).
- **Alternatives:**
  - PlayMode 자동 테스트로 화면까지 확인: 씬과 프리팹을 띄우는 테스트 기반이 프로젝트에 없어 새로 만들어야 한다.
  - 엔티티 테스트 없이 Play로만 확인: 날짜를 바꿔 가며 재현하기 어렵다. 특히 날짜 되돌리기와 7일 순환을 매번 손으로 확인해야 한다.
- **Consequences:**
  - 좋은 점: 규칙의 경계 조건은 날짜를 넣어 몇 초 만에 반복 확인할 수 있다.
  - 단점: 화면 흐름과 앱 복귀 이벤트는 자동 테스트가 없어, 고칠 때마다 Play로 다시 확인해야 한다.
  - 단점: 보상 표의 목록 필드는 `[SerializeField] private`라 테스트에서 채우려면 리플렉션을 쓴다. 기존 `UpgradeTests`도 같은 방법을 쓴다.

## 4. Out of Scope

- 서버 시간 판정과 서버 저장
- 기기 시간을 앞으로 돌리는 조작 방지
- 주기가 돌 때마다 보상이 커지는 규칙
- 자정에 실시간으로 `RedDot`을 켜는 타이머
- 빠진 날의 보상을 나중에 몰아 받기
- 출석 통계 화면
- 출석 외의 보상 수단(상점, 광고, 퀘스트 등)

## 5. 용어 정의


| 용어          | 뜻                                                         | 코드 이름                                               |
| ----------- | --------------------------------------------------------- | --------------------------------------------------- |
| 출석          | 하루에 한 번 출석 보상을 받는 것. 접속만 하고 받지 않은 날은 출석이 아니다.             | `AttendanceManager`                                 |
| 누적 출석       | 빠진 날과 상관없이 받은 횟수로 진행하는 방식                                 | —                                                   |
| 하루          | 기기 현지 시간 00:00:00 \~ 23:59:59                             | —                                                   |
| 주기          | 1일째부터 7일째까지 한 바퀴                                          | —                                                   |
| 칸           | 팝업의 7개 보상 자리(Slot1\~7). 다음에 받을 칸은 `ClaimCount % 7 + 1`이다. | `NextDay`                                           |
| 출석 기록       | 계정마다 저장하는 마지막으로 받은 날짜와 총 횟수                               | `AttendanceRecord`, `IReadOnlyAttendanceRecord`     |
| 마지막으로 받은 날짜 | 가장 최근에 보상을 받은 날짜, `yyyy-MM-dd` 형식                         | `LastClaimDate`                                     |
| 총 횟수        | 지금까지 보상을 받은 횟수                                            | `ClaimCount`                                        |
| 오늘 날짜       | 규칙 판정에 쓰는 날짜. 매니저가 날짜 공급자에게 물어 엔티티에 넘긴다.                  | `IDateProvider`, `DeviceDateProvider`               |
| 보상 표        | 7일 동안 받을 재화 종류와 금액을 담은 기획 데이터                             | `AttendanceRewardTableSO`, `AttendanceReward`       |
| 출석 수령       | 오늘 칸의 보상을 받는 사용자 동작                                       | `ClaimAttendanceUseCase`                            |
| 재화          | 골드와 젬                                                     | `Currency`, `CurrencyType.Gold`, `CurrencyType.Gem` |
| 계정          | 로그인한 이메일로 구별하는 플레이어                                       | `Account`                                           |
| 출석 팝업       | 7칸과 받기 버튼이 있는 출석 화면                                       | `UI_AttendancePopup`                                |
| 출석 버튼       | HUD에서 출석 팝업을 여는 버튼                                        | `UI_AttendanceButton`                               |
| RedDot      | 오늘 받을 보상이 남아 있음을 알리는 출석 버튼 위의 점                           | `RedDot`                                            |


