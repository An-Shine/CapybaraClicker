# 룰렛 이슈

- 기준: [prd.md](prd.md), [spec.md](spec.md)
- 이슈는 위에서부터 차례로 만든다. 뒤 이슈는 앞 이슈의 결과를 쓴다.

| # | 이슈 | 화면에서 보이는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 룰렛 버튼을 누르면 휠 6칸에 보상이 보인다 | HUD 룰렛 버튼을 누르면 팝업이 열리고, 휠 6칸에 SO 표의 개수와 재화 아이콘이 보이며, 닫기로 닫힌다 | 없음 |
| 2 | 돌리기를 누르면 뽑힌 칸의 보상을 받고 남은 횟수가 준다 | 「돌리기」를 누르면 HUD 젬이 오르고 「젬 N개 획득!」이 뜨며 `남은 횟수`가 줄고, 0회면 버튼이 막힌다 | 1의 `RouletteSpecTableSO`, `RouletteManager`, `UI_RoulettePopup` |
| 3 | 휠이 돌다가 뽑힌 칸에 멈춘다 | 휠이 3초 돌아 받은 칸이 핀 아래에 멈춘 뒤 결과 문구가 뜨고, 도는 동안 「돌리기」가 막힌다 | 2의 `SpinRouletteUseCase`가 돌려주는 칸 번호 |
| 4 | 껐다 켜도 오늘 남은 횟수가 남는다 | 2번 돌린 뒤 게임을 껐다 켜면 `남은 횟수: 1/3`이고, 다른 계정은 따로 센다 | 2의 `RouletteRecord`, `RouletteManager.TrySpin` |
| 5 | 다음 날이 되면 다시 3번 돌릴 수 있다 | 3번 다 쓴 뒤 기기 날짜를 다음 날로 바꾸면 `남은 횟수: 3/3`이 되고 다시 돌릴 수 있다 | 4의 저장된 마지막 날짜 |
| 6 | 돌릴 수 있으면 룰렛 버튼에 알림 점이 켜진다 | 남은 횟수가 1 이상이면 `RedDot`이 켜지고, 다 쓰면 꺼지며, 다음 날 앱으로 돌아오면 다시 켜진다 | 5의 날짜 판정, 1의 `UI_RouletteButton` |

---

## 이슈 1. 룰렛 버튼을 누르면 휠 6칸에 보상이 보인다

### 설명

HUD 상단 오른쪽의 룰렛 버튼을 누르면 룰렛 팝업이 열린다. 휠 6칸(`Amount0~5`, `GemIcon0~5`)에 SO 표의 개수와 재화 아이콘이 보이고, 닫기 버튼으로 닫힌다.

- 기획 값 표 `RouletteSlot`, `RouletteSpecTableSO`(하루 횟수, 6칸 표)와 `TryValidate` (ADR-1, ADR-6, ADR-7)
- `RouletteManager`: 시작할 때 표를 검사하고 `Slots`, `DailySpinCount`를 내보낸다 (ADR-7, ADR-11)
- `UI_RouletteButton`: 누르면 팝업을 연다 (ADR-11)
- `UI_RoulettePopup`: 열 때 칸 개수와 아이콘(`_goldIcon`, `_gemIcon`)을 그리고, 닫기로 닫는다 (ADR-6, ADR-11)
- 이 이슈에서는 「돌리기」를 눌러도 아무 일이 없다. `RemainingText`는 프리팹 예시 글자 그대로다.
- Editor 작업(사람): `Assets/07_Data/RouletteSpecTable.asset` 만들기(3회, 1/2/3/5/10/30젬, 가중치 40/25/15/10/7/3), GameScene `--- Manager ---` 아래에 `RouletteManager` 두기, HUD 상단 오른쪽에 `UI_RouletteButton` 놓기, `UI_RoulettePopup`을 `--- UI ---` 아래에 꺼 두고 연결하기

### 완료 조건

**EditMode 테스트**

- Given 하루 횟수 3, 6칸(모두 젬, 개수 1/2/3/5/10/30, 가중치 40/25/15/10/7/3)인 표, When 검사하면, Then 통과한다.
- Given 줄 수가 5 또는 7인 표, When 검사하면, Then 실패하고 오류 문구에 그 줄 수가 들어간다.
- Given 하루 횟수가 0 또는 -1인 표, When 검사하면, Then 실패하고 오류 문구에 하루 횟수 값이 들어간다.
- Given 한 줄이 비어 있는 표, When 검사하면, Then 실패하고 오류 문구에 그 칸 번호가 들어간다.
- Given 한 칸의 재화가 골드·젬이 아닌 값(예: 99)인 표, When 검사하면, Then 실패하고 오류 문구에 그 재화 값이 들어간다.
- Given 한 칸의 개수가 0, -1, 무한대, NaN인 표, When 검사하면, Then 실패하고 오류 문구에 그 개수 값이 들어간다.
- Given 한 칸의 가중치가 0 또는 -1인 표, When 검사하면, Then 실패하고 오류 문구에 그 가중치 값이 들어간다.
- Given 한 칸이 골드인 표, When 검사하면, Then 통과한다.

**Play로 확인**

- Given GameScene에 막 들어온 상태, When HUD를 보면, Then 상단 오른쪽에 룰렛 버튼이 있고 팝업은 닫혀 있다.
- Given 팝업이 닫힌 상태, When 룰렛 버튼을 누르면, Then 팝업이 열리고 휠 6칸에 1, 2, 3, 5, 10, 30과 젬 아이콘이 보인다.
- Given `RouletteSpecTable.asset`에서 0번 칸을 골드 100으로 바꾼 상태, When 팝업을 열면, Then 0번 칸에 100과 골드 아이콘이 보인다.
- Given 팝업이 열린 상태, When 닫기 버튼을 누르면, Then 팝업이 닫힌다.
- Given 표의 줄 수를 5로 바꾼 상태, When Play를 누르면, Then Console에 줄 수가 틀렸다는 `InvalidOperationException`이 뜬다.

---

## 이슈 2. 돌리기를 누르면 뽑힌 칸의 보상을 받고 남은 횟수가 준다

### 설명

「돌리기」를 누르면 가중치에 따라 칸 하나가 뽑히고, 그 칸의 재화가 HUD에 더해지며 `MessageText`에 「젬 N개 획득!」이 뜬다. `RemainingText`는 `남은 횟수: N/3`으로 줄고, 0이 되면 「돌리기」가 막히고 「내일 다시 돌릴 수 있어요」가 뜬다. 휠은 아직 돌지 않는다.

- `IRandomProvider`, `SystemRandomProvider`, `RouletteSlotPicker.Pick` (ADR-1, ADR-9)
- `RouletteRecord`, `IReadOnlyRouletteRecord`: 같은 날 쓴 횟수, `GetRemainingCount`, `CanSpin`, `TrySpin`, 생성자의 음수 거부 (ADR-11)
- `RouletteManager`: 기록을 들고 `GetRemainingCount()`, `CanSpin()`, `TrySpin()`, `OnRouletteChanged`를 내보낸다. 날짜는 출석의 `DeviceDateProvider`로 읽는다 (ADR-2, ADR-11)
- `SpinRouletteUseCase.Execute(out int slotIndex)`: 판정 → 뽑기 → 기록 → 지급 (ADR-3)
- `UI_RoulettePopup`: 「돌리기」, `RemainingText`, `MessageText`, 0회일 때 버튼 막기와 안내 문구 (ADR-4)
- 이 이슈에서는 저장하지 않는다. 게임을 껐다 켜면 다시 3번 돌릴 수 있다(이슈 4에서 막는다). 날짜가 바뀌어도 횟수가 돌아오지 않는다(이슈 5에서 붙인다).

### 완료 조건

**EditMode 테스트**

- Given 가중치 40/25/15/10/7/3인 6칸, When `roll` 0으로 뽑으면, Then 0번 칸이다.
- Given 같은 6칸, When `roll` 0.39로 뽑으면, Then 0번 칸이다.
- Given 같은 6칸, When `roll` 0.40으로 뽑으면, Then 1번 칸이다.
- Given 같은 6칸, When `roll` 0.9999로 뽑으면, Then 5번 칸이다.
- Given 가중치가 모두 1인 6칸, When `roll` 0.5로 뽑으면, Then 3번 칸이다.
- Given 음수 쓴 횟수, When `RouletteRecord`를 만들면, Then `ArgumentOutOfRangeException`이 난다.
- Given 쓴 횟수 0, 날짜 없음인 기록, When 하루 횟수 3으로 남은 횟수를 물으면, Then 3이다.
- Given 쓴 횟수 0인 기록, When 오늘 `TrySpin`을 부르면, Then `true`를 돌려주고 `UsedCount`는 1, `LastSpinDate`는 오늘이다.
- Given 오늘 3번 쓴 기록(하루 횟수 3), When 오늘 `TrySpin`을 부르면, Then `false`를 돌려주고 `UsedCount`는 3 그대로다.
- Given 오늘 3번 쓴 기록, When 하루 횟수 3으로 `CanSpin`을 물으면, Then `false`다.
- Given 오늘 3번 쓴 기록, When 하루 횟수 2로 남은 횟수를 물으면, Then 0이다.

**Play로 확인**

- Given 팝업을 처음 연 상태, When 화면을 보면, Then `RemainingText`는 `남은 횟수: 3/3`이다.
- Given 남은 횟수 3, When 「돌리기」를 누르면, Then HUD 젬이 뽑힌 칸의 개수만큼 오르고, `MessageText`에 「젬 N개 획득!」이, `RemainingText`에 `남은 횟수: 2/3`이 뜬다.
- Given 남은 횟수 1, When 「돌리기」를 누르면, Then `남은 횟수: 0/3`이 되고 「돌리기」를 누를 수 없으며 `MessageText`에 「내일 다시 돌릴 수 있어요」가 뜬다.
- Given 0번 칸 가중치를 1000으로 바꾼 표, When 「돌리기」를 3번 누르면, Then 거의 매번 젬 1개를 받는다.

---

## 이슈 3. 휠이 돌다가 뽑힌 칸에 멈춘다

### 설명

「돌리기」를 누르면 휠이 3초 동안 5바퀴 넘게 돌다가 받은 칸이 핀 아래에 오게 멈추고, 그다음 결과 문구가 뜬다. 도는 동안 「돌리기」는 막히고, 닫기는 된다.

- `UI_RoulettePopup`: `_spinDuration`, `_spinTurns`, `_spinEase`, `_angleOffset` 필드와 DOTween 회전, 연출 중 버튼 막기, 닫힐 때 트윈 `Kill` (ADR-4, ADR-10)
- 재화 지급과 횟수는 누르는 순간 이슈 2 그대로 끝난다. HUD 젬은 휠이 멈추기 전에 오른다 (ADR-3).

### 완료 조건

**EditMode 테스트**

- 없음. 회전 연출, 버튼 막기, 트윈은 UI와 DOTween에 기대는 화면 동작이라 Play로 확인한다(ADR-12).

**Play로 확인**

- Given 팝업이 열린 상태, When 「돌리기」를 누르면, Then 휠이 약 3초 돌다가 느려지며 멈추고, 그 뒤에 `MessageText`에 결과 문구가 뜬다.
- Given 휠이 멈춘 상태, When 핀 아래 칸을 보면, Then 그 칸의 개수가 결과 문구와 HUD 젬 증가량과 같다(5번 이상 돌려 모두 같은지 본다. 어긋나면 `_angleOffset`과 회전 방향을 Inspector에서 맞춘다).
- Given 휠이 도는 중, When 「돌리기」를 다시 누르면, Then 눌리지 않고 남은 횟수도 그대로다.
- Given 휠이 도는 중, When 닫기 버튼을 누르면, Then 팝업이 바로 닫히고 HUD 젬은 이미 올라 있으며, 다시 열면 휠이 멈춰 있고 `RemainingText`는 줄어든 값이다.

---

## 이슈 4. 껐다 켜도 오늘 남은 횟수가 남는다

### 설명

오늘 돌린 횟수와 날짜가 계정별로 저장되어, 게임을 껐다 켜도 남은 횟수가 그대로다. 다른 계정으로 로그인하면 따로 센다.

- `IRouletteRepository`, `PlayerPrefsRouletteRepository`: `{email}_Roulette_UsedCount`, `{email}_Roulette_LastSpinDate`, 없거나 깨지면 0과 `null` (ADR-8)
- `RouletteManager`: 로그인한 이메일로 저장소를 만들고 불러온다. 로그인이 없으면 경고 뒤 LoginScene을 연다. `TrySpin`이 성공하면 저장한 뒤 이벤트를 낸다. 저장값이 음수면 0과 `null`로 시작한다 (ADR-8, ADR-11)
- 기록을 먼저 저장하고 지급하는 순서는 이슈 2의 `SpinRouletteUseCase` 그대로다 (ADR-3).

### 완료 조건

**EditMode 테스트**

- 없음. 저장소는 PlayerPrefs, 매니저는 싱글톤과 씬에 기대어 Play로 확인한다(ADR-12). 기록 규칙은 이슈 2에서 확인했다.

**Play로 확인**

- Given 계정 A로 2번 돌린 상태, When Play를 멈췄다가 다시 시작해 계정 A로 들어가 팝업을 열면, Then `남은 횟수: 1/3`이다.
- Given 계정 A가 0회 남은 상태, When 로그아웃 뒤 계정 B로 들어가 팝업을 열면, Then `남은 횟수: 3/3`이다.
- Given PlayerPrefs의 `{email}_Roulette_UsedCount`를 `abc`로 바꾼 상태, When 다시 시작해 팝업을 열면, Then `남은 횟수: 3/3`이고 오류가 나지 않는다.
- Given 1번 돌린 상태, When PlayerPrefs를 확인하면(Editor 메뉴나 레지스트리), Then `{email}_Roulette_UsedCount`는 `1`, `{email}_Roulette_LastSpinDate`는 오늘 날짜(`yyyy-MM-dd`)다.

---

## 이슈 5. 다음 날이 되면 다시 3번 돌릴 수 있다

### 설명

마지막으로 돌린 날짜보다 기기 현지 날짜가 뒤이면 쓴 횟수를 0으로 보아, 다시 3번 돌릴 수 있다. 기기 날짜를 되돌려도 횟수를 다시 주지 않고, 마지막 날짜는 앞으로만 간다.

- `RouletteRecord`: `GetRemainingCount`, `CanSpin`, `TrySpin`의 날짜 판정, `TrySpin`이 날짜가 바뀌었으면 1부터 다시 셈, 마지막 날짜는 `max(마지막 날짜, 오늘)` (ADR-2)
- `RouletteManager.OnApplicationFocus(true)`: `OnRouletteChanged`를 내서 열린 팝업이 다시 그리게 한다 (ADR-5)
- `UI_RoulettePopup`: 열 때(`OnEnable`) 남은 횟수와 버튼 상태를 다시 그린다 (ADR-4)

### 완료 조건

**EditMode 테스트**

- Given 어제 3번 쓴 기록(하루 횟수 3), When 오늘 남은 횟수를 물으면, Then 3이다.
- Given 어제 3번 쓴 기록, When 오늘 `TrySpin`을 부르면, Then `true`를 돌려주고 `UsedCount`는 1, `LastSpinDate`는 오늘이다.
- Given 어제 23시 59분에 쓴 기록, When 오늘 0시 0분으로 남은 횟수를 물으면, Then 3이다.
- Given 오늘 2번 쓴 기록, When 같은 날 다른 시각으로 남은 횟수를 물으면, Then 1이다.
- Given 내일 날짜로 3번 쓴 기록(기기 날짜를 되돌림), When 오늘 남은 횟수를 물으면, Then 0이다.
- Given 내일 날짜로 1번 쓴 기록, When 오늘 `TrySpin`을 부르면, Then `true`를 돌려주고 `UsedCount`는 2, `LastSpinDate`는 내일 그대로다.

**Play로 확인**

날짜 바꾸기: Windows 설정 → 시간 및 언어 → 날짜 및 시간에서 「자동으로 시간 설정」을 끄고 날짜를 바꾼다. 확인 뒤 되돌린다.

- Given 오늘 3번 다 쓴 상태, When 게임을 끄고 기기 날짜를 다음 날로 바꾼 뒤 다시 들어가 팝업을 열면, Then `남은 횟수: 3/3`이고 「돌리기」를 누를 수 있다.
- Given 오늘 3번 다 쓰고 팝업을 연 채, When 기기 날짜를 다음 날로 바꾸고 Game 창을 다시 클릭(앱 복귀)하면, Then `남은 횟수: 3/3`으로 바뀌고 「돌리기」를 누를 수 있다.
- Given 다음 날로 바꿔 1번 돌린 상태, When 기기 날짜를 원래 날짜로 되돌리고 다시 들어가 팝업을 열면, Then 남은 횟수는 늘지 않는다(`남은 횟수: 2/3`).

---

## 이슈 6. 돌릴 수 있으면 룰렛 버튼에 알림 점이 켜진다

### 설명

남은 횟수가 1 이상이면 HUD 룰렛 버튼의 `RedDot`이 켜지고, 다 쓰면 꺼진다. 다음 날 앱으로 돌아오면 다시 켜진다.

- `UI_RouletteButton`: `RouletteManager.CanSpin()`으로 `RedDot`을 켜고 끈다. 씬 진입, `OnRouletteChanged`(돌리기 성공, 앱 복귀), 팝업 닫힘(`UI_RoulettePopup.OnClosed`) 때 다시 판정한다 (ADR-5)

### 완료 조건

**EditMode 테스트**

- 없음. 판정은 이슈 2·5의 `RouletteRecord.CanSpin`이고, 알림 점은 UI와 매니저 이벤트에 기대어 Play로 확인한다(ADR-12).

**Play로 확인**

- Given 오늘 한 번도 돌리지 않은 상태, When GameScene에 들어오면, Then 룰렛 버튼의 `RedDot`이 켜져 있다.
- Given 남은 횟수 1, When 돌리고 팝업을 닫으면, Then `RedDot`이 꺼진다.
- Given 3번 다 써 `RedDot`이 꺼진 상태, When 기기 날짜를 다음 날로 바꾸고 Game 창을 다시 클릭(앱 복귀)하면, Then `RedDot`이 켜진다(날짜 바꾸기는 이슈 5와 같다).
- Given 2번 남은 상태, When 1번 돌리면, Then `RedDot`은 켜진 채다.
