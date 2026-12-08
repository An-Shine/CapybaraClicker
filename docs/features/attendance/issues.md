# 출석체크 이슈

- 기준 문서: [prd.md](prd.md)
- 나눈 원칙: 수직 슬라이싱. 이슈 하나를 끝내면 화면에서 보여 줄 수 있는 동작이 하나 생긴다.
- 순서: 뒤 이슈는 앞 이슈의 결과를 쓴다. 위에서부터 차례로 진행한다.
- 완료 조건은 Given-When-Then으로 적는다. EditMode 테스트로 확인하는 조건과 「Play로 확인」하는 조건을 나눠 적는다.
- Play에서 날짜가 바뀌는 상황은 기기(PC) 날짜를 바꿔 확인한다. 날짜 조작용 디버그 기능은 이 문서의 범위가 아니다.

| # | 이슈 | 화면에서 보이는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 출석 팝업 열기와 7일 보상 표시 | HUD 버튼을 누르면 7칸에 표의 보상이 보이는 팝업이 열린다 | — |
| 2 | 오늘 보상 받기 | 오늘 칸이 강조되고, 받기를 누르면 재화가 늘고 칸이 체크된다 | 1의 팝업, 매니저, 보상 표 |
| 3 | 껐다 켜도 계정별 출석 상태 이어가기 | 게임을 껐다 켜도 받은 칸과 오늘 받음 상태가 그대로다 | 2의 엔티티, 매니저, 유스케이스 |
| 4 | 받을 때 연출 | 받기를 누르면 축하 연출이 켜진다 | 2의 받기 흐름 |
| 5 | HUD RedDot | 받을 보상이 있으면 출석 버튼에 빨간 점이 켜진다 | 2의 판정과 변경 이벤트, 3의 저장 |
| 6 | 게임 진입 시 자동 열기 | 로그인 후 받을 보상이 있으면 팝업이 저절로 열린다 | 1의 팝업, 2의 판정 |
| 7 | 앱 복귀 때 다시 판정 | 날이 바뀐 뒤 앱으로 돌아오면 RedDot과 팝업이 새 날로 바뀐다 | 5의 RedDot, 2의 팝업 갱신 |

---

## 이슈 1. 출석 팝업 열기와 7일 보상 표시

### 설명

HUD의 출석 버튼을 누르면 출석 팝업이 열리고, 7칸에 보상 표의 재화 아이콘과 금액이 보인다. 아직 받을 수는 없다.

- 보상 표: `AttendanceReward`(재화 종류, 금액), `AttendanceRewardTableSO`(7줄과 표 검사), `Assets/07_Data/AttendanceRewardTable.asset`(100 골드 / 100 골드 / 젬 5 / 100 골드 / 100 골드 / 젬 5 / 젬 5) (ADR-3)
- 매니저: `AttendanceManager`를 GameScene `--- Manager ---` 아래에 둔다. 시작할 때 보상 표를 검사하고 틀리면 예외를 던진다. 로그인한 이메일이 없으면 LoginScene을 연다 (ADR-3, ADR-6).
- 화면:
  - `UI_AttendanceButton`이 HUD `AttendanceButton`으로 팝업을 연다.
  - `UI_AttendancePopup`은 `UI_AttendancePopup` 프리팹을 GameScene `--- UI ---` 아래에 두고 쓴다. 시작할 때 프리팹에 켜져 있는 연출(`Confetti`, `Slot7/FxGlow`, `Slot7/FxRays`)과 예시 상태(`Check`, `Highlight`)를 끈다. 칸마다 `Coin` 아이콘을 `UI_ic_gold`나 `UI_ic_gem`으로 바꾸고 `Amount`에 금액을 적는다. `CloseButton`으로 닫는다 (ADR-4).
- 테스트: `AttendanceRewardTableTests` (ADR-10)

### 완료 조건

**EditMode 테스트**

- Given 7줄이고 모든 줄이 골드나 젬, 금액이 0보다 큰 보상 표, When 표를 검사하면, Then 통과한다.
- Given 6줄인 보상 표, When 표를 검사하면, Then 실패하고 줄 수가 틀렸다고 알린다.
- Given 8줄인 보상 표, When 표를 검사하면, Then 실패하고 줄 수가 틀렸다고 알린다.
- Given 금액이 0 이하인 줄이 있는 보상 표, When 표를 검사하면, Then 실패하고 그 줄을 알린다.

**Play로 확인**

- Given 로그인해 GameScene에 들어온 상태, When HUD 출석 버튼을 누르면, Then 출석 팝업이 열린다.
- Given 열린 출석 팝업, When 칸을 보면, Then 1~7일째 칸의 아이콘과 금액이 보상 표와 같다(3, 6, 7일째는 젬 아이콘).
- Given 프리팹의 연출과 예시 상태가 켜진 채 저장돼 있음, When 팝업이 처음 열리면, Then `Confetti`, `FxGlow`, `FxRays`, 모든 칸의 `Check`와 `Highlight`가 꺼져 있다.
- Given 열린 출석 팝업, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- Given 보상 표를 6줄로 바꾼 상태, When GameScene을 열면, Then Console에 무엇이 틀렸는지 적힌 예외가 나온다.

---

## 이슈 2. 오늘 보상 받기

### 설명

팝업에서 오늘 받을 칸이 강조되고, `ClaimButton`을 누르면 그 칸의 재화가 지급되고 칸이 체크된다. 같은 날 두 번 받을 수 없다. 이 이슈에서 출석 기록은 메모리에만 있어, 게임을 다시 켜면 처음 상태로 돌아간다(저장은 이슈 3).

- 엔티티: `AttendanceRecord`, `IReadOnlyAttendanceRecord`. `ClaimCount`, `LastClaimDate`, `NextDay`(= `ClaimCount % 7 + 1`), `CanClaim(DateTime today)`, `TryClaim(DateTime today)` (ADR-1, ADR-2, ADR-6)
- 오늘 날짜: `IDateProvider`, `DeviceDateProvider`. 매니저가 시작할 때 만들고, 판정과 수령 때마다 물어 엔티티에 넘긴다 (ADR-7).
- 매니저: 출석 기록을 들고, 받으면 `OnAttendanceChanged`를 한 번 부른다.
- 유스케이스: `ClaimAttendanceUseCase`의 `CanClaim()`, `Execute()`. 검사 → 출석 기록 → `CurrencyManager.Add` 순서 (ADR-9)
- 화면: 팝업을 열 때와 `OnAttendanceChanged`를 받을 때 7칸을 다시 그린다. 받은 칸은 `Check`, 오늘 받을 칸은 `Highlight`를 켠다. 받을 수 없으면 `ClaimButton`을 끈다 (ADR-4, ADR-5).
- 테스트: `AttendanceRecordTests` (ADR-10)

### 완료 조건

**EditMode 테스트**

- Given 한 번도 받지 않은 출석 기록, When 오늘 받으면, Then 받기에 성공하고 총 횟수는 1, 마지막으로 받은 날짜는 오늘, 다음 칸은 2일째다.
- Given 오늘 이미 받은 출석 기록, When 같은 날 다시 받으면, Then 실패하고 총 횟수와 날짜가 그대로다.
- Given 12월 8일에 받은 출석 기록, When 12월 7일 날짜로 받으면, Then 실패하고 총 횟수와 날짜가 그대로다.
- Given 총 횟수 7인 출석 기록, When 다음 날 받으면, Then 성공하고 총 횟수는 8, 다음 칸은 2일째다(1일째 칸을 받았음).
- Given 총 횟수 3이고 3일 전에 받은 출석 기록, When 오늘 받으면, Then 성공하고 4일째 칸을 받은 것으로 기록된다(빠진 날과 상관없이 다음 칸).
- Given 총 횟수가 음수, When 출석 기록을 만들면, Then 만들 수 없다고 예외를 던진다.

**Play로 확인**

- Given 오늘 받지 않은 상태, When 출석 팝업을 열면, Then 다음 칸에만 `Highlight`가 켜지고 `ClaimButton`이 켜져 있다.
- Given 오늘 받지 않은 상태, When `ClaimButton`을 누르면, Then HUD의 골드나 젬이 그 칸의 금액만큼 늘고, 그 칸에 `Check`가 켜지고 `Highlight`가 꺼지며, `ClaimButton`이 꺼진다.
- Given 오늘 이미 받은 상태, When 팝업을 닫았다가 다시 열면, Then 받은 칸은 체크된 채이고 `ClaimButton`은 꺼져 있다.
- Given 3일째 칸(젬 5)을 받을 차례, When 받으면, Then 젬이 5 늘고 골드는 그대로다.

---

## 이슈 3. 껐다 켜도 계정별 출석 상태 이어가기

### 설명

게임을 껐다 켜거나 다른 계정으로 들어가도, 계정마다 받은 칸과 오늘 받음 상태가 이어진다. 받다가 앱이 꺼져도 같은 날 보상을 두 번 받지 않는다.

- 저장소: `IAttendanceRepository`, `PlayerPrefsAttendanceRepository`. 키는 `{email}_Attendance_LastClaimDate`(`yyyy-MM-dd`), `{email}_Attendance_ClaimCount`. 원시 값만 읽고 쓴다 (ADR-8).
- 매니저: 시작할 때 로그인한 이메일로 저장소를 만들고, 읽은 값으로 `AttendanceRecord`를 만든다. 값이 없거나 읽을 수 없거나 엔티티가 막는 값이면 한 번도 받지 않은 상태로 시작한다. 받을 때마다 저장한다.
- 순서: 출석 기록 저장이 재화 지급보다 먼저다 (ADR-9). 유스케이스가 매니저 싱글톤에 기대므로 이 순서는 EditMode가 아니라 Play로 확인한다.

### 완료 조건

**EditMode 테스트**

- 없음. 저장 규칙은 이슈 2의 엔티티 테스트가, 저장 동작과 수령 순서는 아래 Play 확인이 맡는다(ADR-10).

**Play로 확인**

- Given 오늘 보상을 받은 계정, When 게임을 끄고 다시 켜 같은 계정으로 들어와 팝업을 열면, Then 받은 칸이 체크돼 있고 `ClaimButton`이 꺼져 있다.
- Given 어제 2일째까지 받은 계정, When 기기 날짜를 하루 뒤로 바꾸고 들어와 팝업을 열면, Then 3일째 칸이 강조되고 받을 수 있다.
- Given A 계정이 오늘 받은 상태, When B 계정으로 처음 들어와 팝업을 열면, Then B는 1일째 칸이 강조되고 받을 수 있다.
- Given 저장된 총 횟수 값을 숫자가 아닌 값으로 바꾼 상태, When 들어와 팝업을 열면, Then 오류 없이 1일째 칸부터 시작한다.
- Given `CurrencyManager.Add`에 중단점을 건 상태, When `ClaimButton`을 누르고 중단점에서 Play를 멈춘 뒤 다시 들어와 팝업을 열면, Then 오늘 칸은 받음으로 표시되고 `ClaimButton`이 꺼져 있으며 재화는 늘지 않았다(출석 기록이 먼저 저장돼 중복 지급이 없음).

---

## 이슈 4. 받을 때 연출

### 설명

`ClaimButton`을 눌러 받으면 축하 연출이 켜진다. 프리팹에 Animator나 ParticleSystem이 없으므로 연출은 오브젝트를 켜고 끄는 것이다 (ADR-4).

- 받을 때 `Confetti`, `FxGlow`, `FxRays`를 켠다. 팝업을 닫으면 끄고, 다시 열 때는 꺼진 채로 연다.
- `Slot7/FxSparkle`은 7일째 칸의 장식으로 보고 건드리지 않는다.

### 완료 조건

**EditMode 테스트**

- 없음. 연출은 화면 오브젝트의 켜짐과 꺼짐이라 Play로만 확인한다(ADR-10).

**Play로 확인**

- Given 오늘 받지 않은 상태로 열린 팝업, When `ClaimButton`을 누르면, Then `Confetti`, `FxGlow`, `FxRays`가 켜진다.
- Given 연출이 켜진 팝업, When 팝업을 닫았다가 다시 열면, Then 연출이 꺼져 있다.
- Given 오늘 이미 받은 상태, When 팝업을 열면, Then 연출이 꺼져 있다.
- Given 받을 수 없는 상태, When 꺼진 `ClaimButton`을 눌러 보면, Then 연출이 켜지지 않는다.

---

## 이슈 5. HUD RedDot

### 설명

오늘 받을 보상이 남아 있으면 HUD 출석 버튼의 `RedDot`이 켜지고, 받으면 꺼진다.

- `UI_AttendanceButton`이 `RedDot`을 맡는다. 매니저에 받을 수 있는지 묻고 `OnAttendanceChanged`를 구독해 다시 그린다. `Update`에서 읽지 않는다.
- 갱신 시점: 씬에 들어올 때, 보상을 받을 때, 팝업을 닫을 때 (ADR-5)

### 완료 조건

**EditMode 테스트**

- 없음. 판정 규칙은 이슈 2의 엔티티 테스트가 맡는다.

**Play로 확인**

- Given 오늘 받지 않은 계정, When GameScene에 들어오면, Then `RedDot`이 켜져 있다.
- Given `RedDot`이 켜진 상태, When 팝업에서 보상을 받으면, Then `RedDot`이 바로 꺼진다.
- Given 오늘 이미 받은 계정, When GameScene에 들어오면, Then `RedDot`이 꺼져 있다.
- Given 팝업을 연 채 자정이 지나 새 날이 된 상태, When 팝업을 닫으면, Then `RedDot`이 켜진다.

---

## 이슈 6. 게임 진입 시 자동 열기

### 설명

로그인 후 GameScene에 들어왔을 때 오늘 받을 보상이 있으면 출석 팝업이 저절로 열린다. 받지 않고 닫으면 그 접속 동안 다시 저절로 열리지 않는다 (ADR-4).

- `UI_AttendancePopup`이 시작할 때 매니저에 받을 수 있는지 묻고, 받을 수 있으면 연다.

### 완료 조건

**EditMode 테스트**

- 없음. 씬 진입 흐름이라 Play로만 확인한다(ADR-10).

**Play로 확인**

- Given 오늘 받지 않은 계정, When 로그인해 GameScene에 들어오면, Then 출석 팝업이 저절로 열리고 오늘 칸이 강조돼 있다.
- Given 오늘 이미 받은 계정, When 로그인해 GameScene에 들어오면, Then 팝업이 열리지 않는다.
- Given 저절로 열린 팝업을 받지 않고 닫은 상태, When 같은 접속에서 게임을 계속하면, Then 팝업이 다시 저절로 열리지 않고 `RedDot`은 켜진 채다.
- Given 저절로 열린 팝업을 받지 않고 닫은 상태, When HUD 출석 버튼을 누르면, Then 팝업이 열리고 받을 수 있다.

---

## 이슈 7. 앱 복귀 때 다시 판정

### 설명

앱을 백그라운드에 둔 채 날이 바뀐 뒤 돌아오면, `RedDot`과 열려 있던 팝업이 함께 새 날 기준으로 바뀐다 (ADR-5).

- `AttendanceManager`가 `OnApplicationFocus(true)`로 앱 복귀를 감지해 `OnAttendanceChanged`를 한 번 낸다.
- `RedDot`(이슈 5)과 팝업(이슈 2)은 이미 이 이벤트를 구독하므로 화면 쪽 감지 코드는 두지 않는다.

### 완료 조건

**EditMode 테스트**

- 없음. Unity 콜백에 묶여 있어 Play로만 확인한다(ADR-10).

**Play로 확인**

- Given 오늘 보상을 받아 `RedDot`이 꺼진 상태, When 앱(또는 에디터 Game 창)에서 벗어나 기기 날짜를 하루 뒤로 바꾸고 돌아오면, Then `RedDot`이 켜진다.
- Given 오늘 받은 뒤 팝업이 열려 있는 상태, When 같은 방법으로 날이 바뀐 뒤 돌아오면, Then 팝업의 다음 칸에 `Highlight`가 켜지고 `ClaimButton`이 켜진다. `RedDot`도 같은 순간에 켜진다.
- Given 날짜가 바뀌지 않은 상태, When 앱에서 벗어났다 돌아오면, Then `RedDot`과 팝업이 그대로다.
- Given 앱 복귀로 새 날이 된 상태, When 팝업에서 받으면, Then 정상적으로 다음 칸 보상을 받는다.
