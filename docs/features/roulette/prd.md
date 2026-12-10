# 룰렛 PRD

- 기준 문서: [spec.md](spec.md) (확정 스펙), [spec-original.md](spec-original.md) (기능 정의서)

> **정의서와 다르면 이 문서를 따른다.** 정의서(spec.md)와 다른 곳은 아래와 같다.
>
> - **무작위 구현:** 정의서는 `UnityRandomProvider`(`UnityEngine.Random`). 이 문서는 `SystemRandomProvider`(`System.Random`). Domain이 Unity를 모르게 하기 위해서다(ADR-9).
> - **알림 점을 다시 판정하는 때:** 정의서는 "날짜가 바뀌었을 때"도 포함. 이 문서는 돌리기 성공, 앱 복귀, 팝업 닫힘 때만 판정한다. 앱을 켜 둔 채 자정을 넘기면 그다음 판정 때 맞춰진다(ADR-5).
> - **마지막 날짜:** 정의서에 없던 규칙을 더한다. 돌릴 때 마지막 날짜는 앞으로만 간다(ADR-2).

## 1. 개요

### 목표

하루 3번 무료 뽑기로 젬을 받는 즐거움을 주고, 매일 게임에 들어올 이유를 하나 더 만든다.

### 핵심 흐름

1. HUD 상단 오른쪽의 룰렛 버튼에 알림 점이 켜져 있다(남은 횟수가 1 이상).
2. 버튼을 누르면 룰렛 팝업이 열린다. 휠 6칸에 보상 개수와 아이콘이, 아래에 `남은 횟수: 3/3`이 보인다.
3. 「돌리기」를 누르면 그 순간 결과 칸이 정해지고 횟수가 저장되며 재화가 지급된다.
4. 휠이 3초 동안 돌다가 결과 칸이 핀 아래에 오게 멈추고, 「젬 10개 획득!」 같은 문구가 뜬다.
5. 3번 다 쓰면 「돌리기」가 막히고 「내일 다시 돌릴 수 있어요」가 뜬다. 다음 날(기기 현지 날짜) 다시 3번이 된다.

### 규칙 요약

- 6칸 고정. 칸마다 재화(골드·젬), 개수, 가중치를 SO 표에 둔다. 확률은 가중치에 비례한다.
- 하루 횟수도 같은 SO 표에 둔다(처음 값 3). 하루의 기준은 기기 현지 날짜다.
- 오늘 쓴 횟수와 마지막 날짜를 계정별로 저장하고, 남은 횟수는 계산한다.
- 돌리기는 결과 결정 → 기록 저장 → 재화 지급 순서이고, 연출은 그 뒤의 보여 주기다.
- 무작위 값은 `IRandomProvider`에서 받아, 결과 판정을 EditMode로 확인한다.

## 2. 사용자 스토리

| # | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| 1 | 플레이어로서, 오늘 룰렛을 돌릴 수 있는지 HUD에서 바로 알고 싶다. | 남은 횟수가 1 이상이면 룰렛 버튼의 알림 점이 켜지고, 0이면 꺼진다 |
| 2 | 플레이어로서, 무엇을 받을 수 있는지 돌리기 전에 보고 싶다. | 팝업의 휠 6칸에 SO 표의 개수와 재화 아이콘이 보인다 |
| 3 | 플레이어로서, 룰렛을 돌려 보상을 받고 싶다. | 「돌리기」를 누르면 휠이 돌아 한 칸에 멈추고, 그 칸의 재화가 HUD에 더해진다 |
| 4 | 플레이어로서, 오늘 몇 번 남았는지 알고 싶다. | `RemainingText`가 돌릴 때마다 `남은 횟수: N/3`으로 줄어든다 |
| 5 | 플레이어로서, 다음 날 다시 돌리고 싶다. | 날짜가 바뀌면 남은 횟수가 3으로 돌아오고 알림 점이 켜진다 |
| 6 | 기획자로서, 보상 재화·개수·확률과 하루 횟수를 코드 없이 바꾸고 싶다. | SO 표의 값을 바꾸면 Play에 그대로 반영된다 |
| 7 | 기획자로서, 잘못 넣은 표 값을 바로 알고 싶다. | 줄 수가 6이 아님, 하루 횟수 0 이하, 재화가 골드·젬이 아님, 개수·가중치 0 이하면 시작할 때 어느 값이 틀렸는지 오류가 뜬다 |
| 8 | 운영자로서, 하루 횟수보다 많이 받거나 한 회차로 두 번 받는 일을 막고 싶다. | 연달아 눌러도 하루 횟수를 넘지 못하고, 기록을 먼저 저장한 뒤 지급한다 |

## 3. 기술 결정

### ADR-1. 칸 확률: 칸마다 가중치를 SO에

- **Context:** 정의서는 보상이 젬 6개라고만 하고 확률을 정하지 않았다. 6칸이 같은 확률이면 한 번에 평균 8.5젬, 30젬이 6번에 한 번 나와 뽑기의 긴장이 약하다.
- **Decision:** `RouletteSlot` 한 줄에 정수 가중치 `_weight`를 둔다. 칸 i의 확률은 `weight[i] / 가중치 합`이다. 뽑기는 `RouletteSlotPicker.Pick(slots, roll)`이 한다. `roll × 가중치 합`이 앞에서부터 쌓은 가중치보다 작아지는 첫 칸을 돌려준다. 예: 40/25/15/10/7/3에서 `roll` 0.39는 0번 칸, 0.40은 1번 칸, 0.9999는 5번 칸.
- **Alternatives:**
  - 모두 같은 확률: 큰 칸이 흔해 기획 의도(뽑기의 즐거움)와 멀다.
  - 퍼센트로 적고 합 100: 한 칸을 바꿀 때마다 다른 칸을 다시 맞춰야 한다.
- **Consequences:** 좋은 점: 기획자는 칸 하나만 바꿔도 되고, 뽑기 함수는 실수 하나만 받아 경계까지 EditMode로 확인된다. 단점: 화면에 확률이 보이지 않는다(4장).

### ADR-2. 하루 기준: 기기 현지 날짜

- **Context:** 정의서는 "하루에 한 번 횟수가 초기화된다"고만 했다. 출석이 이미 `IDateProvider`와 `DeviceDateProvider`(기기 현지 날짜)를 쓴다.
- **Decision:** `RouletteManager`가 출석의 `DeviceDateProvider`를 만들어 쓴다(outgame 규칙 예외 3, 다른 기능의 Domain 사용). 오늘(`today.Date`)이 마지막으로 돌린 날짜보다 뒤이면 쓴 횟수를 0으로 본다. 오늘이 마지막 날짜와 같거나 앞이면(기기 날짜를 되돌림) 저장된 쓴 횟수를 그대로 쓴다. 돌릴 때 마지막 날짜는 앞으로만 간다(`max(마지막 날짜, 오늘)`). 날짜를 되돌려 돌린 뒤 원래 날짜로 돌아와 횟수를 다시 받는 일을 막는다.
- **Alternatives:**
  - UTC 자정: 한국에서는 오전 9시에 초기화되어 출석과 하루가 어긋난다.
  - 첫 회 뒤 24시간: 초기화 시각이 매일 밀리고, 시각까지 저장해야 한다.
- **Consequences:** 좋은 점: 출석과 하루가 같고 날짜 제공자를 다시 만들지 않는다. 단점: 기기 날짜를 앞으로 돌리면 횟수를 더 얻는다. TODO: 기기 날짜 조작 막기 — 서버 시각이 생기는 게임 서버 저장 기능에서만 정할 수 있다.

### ADR-3. 돌리기 순서: 결과 결정, 기록 저장, 지급 뒤 연출

- **Context:** 돌리기 한 번에 룰렛 기록과 재화 두 저장소가 바뀌고, 휠 회전 연출이 3초 걸린다. 출석의 `ClaimAttendanceUseCase`는 기록을 먼저 저장하고 그다음 지급한다.
- **Decision:** `SpinRouletteUseCase.Execute(out int slotIndex)`가 이 순서로 한다.
  1. `CanSpin()`이 거짓이면 `false`, `slotIndex`는 -1
  2. `RouletteSlotPicker.Pick(manager.Slots, _randomProvider.NextDouble())`로 결과 칸 결정
  3. `RouletteManager.TrySpin()`으로 기록 갱신과 저장. 실패하면 `false`
  4. `CurrencyManager.Instance.Add(new Currency(slot.CurrencyType, slot.Amount))`
  5. `true`와 `slotIndex`를 돌려줌

  화면은 그 `slotIndex`로 휠을 돌려 멈추고, 멈춘 뒤 `MessageText`에 결과를 띄운다.
- **Alternatives:**
  - 연출이 끝난 뒤 결정·지급: 연출 중 닫기나 앱 종료에서 회차를 잃거나 지급이 빠진다.
  - 연출 없이 결과만: 뽑기의 재미가 줄고 프리팹의 `Wheel`, `Pin`을 쓰지 않는다.
- **Consequences:** 좋은 점: 연출과 무관하게 지급이 끝나 중복 지급과 손실이 없고, 결과 판정은 EditMode로 확인된다. 단점: HUD 재화가 휠이 멈추기 전에 먼저 오른다.

### ADR-4. 버튼 동작: 연출 중 돌리기만 막고, 0회면 막고 안내

- **Context:** 연출 중 다시 누르거나 닫을 수 있다. 출석 팝업은 받을 수 없으면 받기 버튼을 막는다.
- **Decision:**
  - 연출 중: `SpinButton.interactable = false`. `CloseButton`은 누를 수 있다. 닫히면(`OnDisable`) 회전 트윈을 `Kill`한다.
  - 연출이 끝나면: `MessageText`에 「{재화 이름} {개수}개 획득!」(예: 「젬 10개 획득!」)을 띄우고, 남은 횟수가 있으면 `SpinButton`을 다시 켠다.
  - 남은 횟수 0: `SpinButton.interactable = false`, `MessageText`는 「내일 다시 돌릴 수 있어요」.
  - 다시 열면: `MessageText`를 비우고(0회면 안내 문구), 휠 각도는 그대로 둔다.
- **Alternatives:**
  - 0회여도 버튼이 눌리고 안내만: 누를 수 있어 보이는데 아무 일도 없다.
  - 연출 중 닫기도 막음: 이미 지급했으므로(ADR-3) 막을 이유가 없고 답답하다.
- **Consequences:** 좋은 점: 화면에서 막고, 규칙에서도 `CanSpin`이 다시 막아 두 겹이다. 단점: 연출 중에 닫으면 어느 칸이 나왔는지 문구를 보지 못한다(HUD 재화로만 안다).

### ADR-5. 알림 점: 남은 횟수가 1 이상이면 켬

- **Context:** `UI_RouletteButton`에 꺼진 `RedDot`이 있다. 출석 버튼은 받을 수 있을 때 알림 점을 켜고, `AttendanceManager`가 `OnApplicationFocus`에서 이벤트를 낸다.
- **Decision:** `UI_RouletteButton`이 `RouletteManager.CanSpin()`으로 `RedDot`을 켜고 끈다. 다시 판정하는 때는 `OnRouletteChanged`가 올 때다. 이 이벤트는 돌리기 성공 때와 `RouletteManager.OnApplicationFocus(true)` 때 나온다. 팝업이 닫힐 때(`UI_RoulettePopup.OnClosed`)도 다시 판정한다.
- **Alternatives:**
  - 오늘 한 번도 안 돌렸을 때만: 남은 횟수가 있어도 꺼져 돌릴 수 있다는 것을 놓친다.
  - 알림 점 없음: 프리팹에 있는 자리를 쓰지 않는다.
- **Consequences:** 좋은 점: 버튼 상태와 알림 점이 같은 판정(`CanSpin`)이라 어긋나지 않는다. 단점: 앱을 켜 둔 채 자정을 넘기면, 앱 복귀나 팝업 열고 닫기 전까지 알림 점이 꺼진 채다. 돌리기 판정은 누르는 순간의 날짜로 하므로 규칙은 틀리지 않는다.

### ADR-6. 보상 재화: 골드와 젬, 아이콘을 종류에 맞춤

- **Context:** 정의서는 "보상은 젬"과 "보상 타입을 SO로 정한다"를 함께 말한다. 출석의 `AttendanceReward`와 `UI_AttendancePopup`은 골드·젬을 허용하고 `_goldIcon`, `_gemIcon` 필드로 아이콘을 바꾼다.
- **Decision:** `RouletteSlot`의 `_currencyType`은 `CurrencyType.Gold`나 `CurrencyType.Gem`만 허용한다(표 검사, ADR-7). `UI_RoulettePopup`은 `_goldIcon`, `_gemIcon`을 Inspector로 받아 `GemIcon0~5`의 `sprite`를 종류에 맞춰 넣는다. 처음 값은 6칸 모두 젬이다.
- **Alternatives:**
  - 젬만 허용: 정의서의 "보상 타입을 SO로" 문구가 이름만 남는다.
  - 종류는 허용하되 아이콘 고정: 골드를 넣으면 화면과 지급이 어긋난다.
- **Consequences:** 좋은 점: 출석과 같은 검사와 아이콘 방식이다. 단점: 프리팹 자식 이름이 `GemIcon`이라 골드 칸에서도 이름은 `GemIcon`이다(이름은 바꾸지 않는다).

### ADR-7. 기획 값: 하루 3회와 6칸 표를 SO 하나에

- **Context:** 기획 값은 `Assets/07_Data`의 SO에 두고 시작 때 `TryValidate`로 검사하는 것이 프로젝트 방식이다(`AttendanceRewardTable`, `FeverSpecTable`). 휠 그림과 프리팹 칸은 6칸이다.
- **Decision:** `RouletteSpecTableSO`(에셋 `Assets/07_Data/RouletteSpecTable.asset`)에 `_dailySpinCount = 3`과 `List<RouletteSlot> _slots`를 둔다. 처음 값은 1, 2, 3, 5, 10, 30젬이고 가중치는 40, 25, 15, 10, 7, 3이다. `public const int SlotCount = 6`을 둔다. `TryValidate(out string error)`는 아래 경우에 `false`와 어느 값이 왜 틀렸는지 문구를 돌려준다.
  - 줄 수가 6이 아님
  - 하루 횟수 0 이하
  - 빈 줄
  - 재화가 골드·젬이 아님
  - 개수 0 이하이거나 유한하지 않음
  - 가중치 0 이하

  `RouletteManager.OnAwake`는 표가 없거나 검사가 실패하면 `InvalidOperationException`을 던진다.
- **Alternatives:**
  - 하루 횟수는 코드 상수: 기획자가 코드를 고쳐야 한다.
  - 칸 수를 SO 줄 수에 맞춰 자유롭게: 7줄이면 화면에 자리가 없다.
- **Consequences:** 좋은 점: 기획 값이 한 곳에 있고, 처음 값이 프리팹 예시 글자와 같다. 단점: 값 하나만 틀려도 GameScene이 시작하지 못한다. TODO: 가중치 40/25/15/10/7/3과 하루 3회가 알맞은지 — 젬을 쓰는 곳(상점 등)이 범위 밖이라 젬의 가치를 지금 정할 수 없다.

### ADR-8. 저장: 오늘 쓴 횟수와 마지막 날짜

- **Context:** 출석은 `{email}_Attendance_ClaimCount`, `{email}_Attendance_LastClaimDate`를 PlayerPrefs 문자열로 저장하고, 없거나 깨지면 기본값으로 시작한다.
- **Decision:** `IRouletteRepository`(Domain)와 `PlayerPrefsRouletteRepository`(Repository)를 둔다. 키는 `{email}_Roulette_UsedCount`(정수 문자열)와 `{email}_Roulette_LastSpinDate`(`yyyy-MM-dd`)다. 메서드는 `LoadUsedCount()`(없거나 깨지면 0), `LoadLastSpinDate()`(없거나 깨지면 `null`), `Save(int usedCount, DateTime lastSpinDate)`(`PlayerPrefs.Save()`까지)다. 남은 횟수는 저장하지 않고 `max(0, 하루 횟수 - 오늘 쓴 횟수)`로 계산한다. 엔티티가 막는 값(음수)이 저장돼 있으면 0, `null`로 시작한다.
- **Alternatives:**
  - 남은 횟수를 저장: SO의 하루 횟수를 바꿔도 반영되지 않는다.
  - 돌린 시각을 모두 저장: 지금 쓸 곳이 없다.
- **Consequences:** 좋은 점: 출석과 같은 모양이라 `add-repository` Skill로 만든다. 하루 횟수를 바꿔도 바로 맞는다. 단점: 계정을 지우는 기능이 생기면 키 두 개를 따로 지워야 한다.

### ADR-9. 무작위 값: IRandomProvider로 0 이상 1 미만의 실수

- **Context:** 결과 판정을 EditMode로 확인하려면 무작위 값을 바깥에서 넣어야 한다. outgame 규칙상 Domain은 Unity를 모른다.
- **Decision:** Domain에 `IRandomProvider`(`double NextDouble()`, 0 이상 1 미만)와 구현 `SystemRandomProvider`(`System.Random` 하나를 들고 `NextDouble()`을 돌려줌)를 둔다. `DeviceDateProvider`처럼 Unity를 쓰지 않는 구현이라 Domain에 둘 수 있다. `SpinRouletteUseCase`는 생성자에서 `IRandomProvider`를 받는다. 화면은 `new SpinRouletteUseCase(new SystemRandomProvider())`로 만든다.
- **Alternatives:**
  - 구현을 `UnityEngine.Random`으로: Domain이 Unity를 알게 된다. 인터뷰에서는 `UnityEngine.Random` 구현으로 답했으나 계층 규칙에 맞춰 `System.Random`으로 바꿨다(맨 위 「정의서와 다른 곳」).
  - `System.Random`에 시드만 주입: 0.39, 0.40 같은 경계값을 직접 넣을 수 없다.
  - Domain에서 `UnityEngine.Random` 직접 호출: 규칙 위반이고 테스트할 수 없다.
- **Consequences:** 좋은 점: 경계값을 그대로 넣어 테스트하고, Domain이 Unity를 모른다. 단점: `UseCase`가 상태 없는 일반 클래스였던 출석과 달리 생성자 인자를 하나 받는다(상태가 아니라 의존성이다).

### ADR-10. 연출 값: UI 컴포넌트 필드

- **Context:** 손맛과 연출 값은 기존 코드에서 컴포넌트 필드에 둔다(`CameraShakeFeedback`). DOTween이 들어와 있다. 휠 그림에서 칸이 어느 각도에서 시작하는지는 코드로 알 수 없다.
- **Decision:** `UI_RoulettePopup`에 `[SerializeField] private float _spinDuration = 3f`, `int _spinTurns = 5`, `Ease _spinEase = Ease.OutQuart`, `float _angleOffset`을 둔다. 멈출 각도는 `-(_spinTurns × 360 + slotIndex × 60 + _angleOffset)`이고 `Wheel`의 `RectTransform`을 `DORotate(…, RotateMode.FastBeyond360)`으로 돌린다. 시계 방향과 칸 순서가 맞는지, `_angleOffset`은 Play에서 맞춘다.
- **Alternatives:**
  - 연출 값도 SO에: 화면 값이 Domain 기획 표에 섞인다.
  - 코드 상수: 조정마다 코드를 고친다.
- **Consequences:** 좋은 점: 결과는 ADR-3에서 이미 정해져 연출 값이 지급에 영향이 없고, Inspector에서 바로 조정한다. 단점: 칸 순서·방향·오프셋이 맞는지는 Play에서만 확인된다.

### ADR-11. 코드 구조: 파일, 폴더, 이름 구성

- **Context:** 상태를 다루는 기존 방식은 엔티티와 `IReadOnly…`(Upgrade, 출석 기록), 불변 값 객체 교체(Currency), 서비스 위임(Account의 `IAuthService`) 세 가지다. 출석이 같은 문제(하루 기준, 횟수, 날짜 저장, 기록 뒤 지급)를 엔티티 방식으로 풀었다.
- **Decision:** 엔티티와 `IReadOnlyRouletteRecord`(안 A)로 한다.
  - `RouletteRecord`가 오늘 쓴 횟수와 마지막 날짜를 들고, `GetRemainingCount(today, dailySpinCount)`, `CanSpin(today, dailySpinCount)`, `TrySpin(today, dailySpinCount)`로 판정하고 바뀐다. 실패하면 상태가 그대로다. 생성자는 음수 횟수를 `ArgumentOutOfRangeException`으로 막는다. 바깥에는 `IReadOnlyRouletteRecord`(`UsedCount`, `LastSpinDate`)만 보인다.
  - `RouletteManager`(`SingletonBehaviour<RouletteManager>`)가 표, 기록, 날짜 제공자, 저장소를 든다. `Slots`, `DailySpinCount`, `Record`, `GetRemainingCount()`, `CanSpin()`, `TrySpin()`, `event Action OnRouletteChanged`를 내보낸다. `TrySpin`이 성공하면 저장하고 이벤트를 한 번 낸다. 로그인이 없으면 출석처럼 경고 뒤 LoginScene을 연다.
  - `SpinRouletteUseCase`가 판정, 뽑기, 기록, 지급을 엮는다(ADR-3).
  - 화면은 Manager 이벤트로만 다시 그리고 `Update`에서 읽지 않는다.

| 계층 | 경로 | 파일 | 하는 일 |
| --- | --- | --- | --- |
| Domain | `Assets/01_Script/Outgame/Roulette/4.Domain/` | `RouletteRecord.cs` | 쓴 횟수와 날짜, 남은 횟수와 돌리기 판정 |
| Domain | 같은 곳 | `IReadOnlyRouletteRecord.cs` | `UsedCount`, `LastSpinDate` 읽기 약속 |
| Domain | 같은 곳 | `RouletteSlot.cs` | 칸 한 줄(재화, 개수, 가중치) |
| Domain | 같은 곳 | `RouletteSpecTableSO.cs` | 하루 횟수와 6칸 표, `TryValidate` |
| Domain | 같은 곳 | `RouletteSlotPicker.cs` | 실수 하나로 가중치 칸 번호 결정 |
| Domain | 같은 곳 | `IRandomProvider.cs`, `SystemRandomProvider.cs` | 0 이상 1 미만의 실수 약속과 `System.Random` 구현 |
| Domain | 같은 곳 | `IRouletteRepository.cs` | 저장소 약속 |
| Repository | `Assets/01_Script/Outgame/Roulette/5.Repository/` | `PlayerPrefsRouletteRepository.cs` | 계정별 PlayerPrefs 저장 |
| Manager | `Assets/01_Script/Outgame/Roulette/3.Manager/` | `RouletteManager.cs` | 기록을 들고 저장하고 `OnRouletteChanged`를 냄 |
| UseCase | `Assets/01_Script/Outgame/Roulette/2.UseCase/` | `SpinRouletteUseCase.cs` | 판정, 뽑기, 기록, 지급 순서 |
| UI | `Assets/01_Script/UI/Roulette/` | `UI_RouletteButton.cs` | 팝업 열기, `RedDot` |
| UI | 같은 곳 | `UI_RoulettePopup.cs` | 휠 칸, 남은 횟수, 돌리기, 연출, 문구, 닫기 |
| 데이터 | `Assets/07_Data/` | `RouletteSpecTable.asset` | 3회, 6칸 처음 값 |
| 테스트 | `Assets/01_Script/Tests/Editor/Roulette/` | `RouletteRecordTests.cs`, `RouletteSlotPickerTests.cs`, `RouletteSpecTableTests.cs` | 기록 규칙, 가중치 뽑기, 표 검사 |

- **Alternatives:**
  - 불변 값 객체 교체(안 B): "돌려도 되는가" 검사가 값 객체 밖으로 흩어지고, 기록에 쓴 예가 없다.
  - 서비스 위임(안 C): 판정과 뽑기가 PlayerPrefs 구현 안에 숨어 EditMode 테스트가 어렵고, Domain이 저장 방법을 모른다는 규칙과 어긋난다.
- **Consequences:** 좋은 점: 출석과 거의 같은 모양이라 파일 구성과 테스트를 그대로 따르고, 규칙이 모두 Domain에 있어 EditMode로 확인된다. 단점: `UI_RouletteButton`을 HUD에 놓고 `RouletteManager`를 GameScene `--- Manager ---` 아래에 두는 Editor 작업이 필요하다. 출석의 `DeviceDateProvider`에 기대므로 출석 Domain을 옮기면 함께 고쳐야 한다.

### ADR-12. 확인 방법: Domain 규칙과 SO 검사는 EditMode, 화면과 연출은 Play

- **Context:** 이 프로젝트의 자동 테스트는 `Assets/01_Script/Tests/Editor`의 EditMode뿐이다.
- **Decision:**
  - EditMode: `RouletteRecord`(처음 남은 횟수, 같은 날 3번 뒤 실패와 상태 유지, 다음 날 초기화, 하루 횟수를 줄였을 때 0, 날짜를 되돌렸을 때, 마지막 날짜가 앞으로만 감, 음수 횟수 거부), `RouletteSlotPicker.Pick`(0, 0.39, 0.40, 0.9999 경계), `RouletteSpecTableSO.TryValidate`(줄 수, 하루 횟수, 빈 줄, 재화, 개수, 가중치)
  - Play로 확인: `RouletteManager`(시작 검사, 저장과 불러오기, 앱 복귀 이벤트), `SpinRouletteUseCase`(싱글톤에 기댐: 기록 뒤 지급), `PlayerPrefsRouletteRepository`, `UI_RouletteButton`의 알림 점, `UI_RoulettePopup`의 칸 표시, 남은 횟수, 연출과 멈춤 칸, 문구, 버튼 막기
- **Alternatives:**
  - PlayMode 자동 테스트: 이 프로젝트에 없다.
- **Consequences:** 좋은 점: 확률 경계와 하루 규칙이 빠르게 반복 확인된다. 단점: 휠이 뽑힌 칸에 멈추는지, 날짜가 바뀌는 동작은 사람이 Play에서 기기 날짜를 바꿔 봐야 한다.

## 4. Out of Scope

이 기능에서 만들지 않는다.

- **유료·광고로 횟수 더 얻기, 젬으로 추가 돌리기:** `CLAUDE.md`의 「만들지 않는 것」에 상점·결제·광고가 있다.
- **남은 횟수를 다음 날로 넘기기:** 날짜가 바뀌면 쓴 횟수를 0으로 볼 뿐 남은 횟수를 쌓지 않는다(ADR-2, ADR-8).
- **골드·젬 말고 다른 보상(아이템 등):** 보상 재화는 골드와 젬뿐이다(ADR-6).
- **6칸이 아닌 휠:** 휠 그림과 프리팹 칸이 6칸이다(ADR-7).
- **돌린 기록 목록, 칸마다 확률 표시:** 가중치는 SO에만 있고 화면에 보이지 않는다(ADR-1).
- **다음 초기화까지 남은 시간 표시:** 0회일 때는 「내일 다시 돌릴 수 있어요」 문구만 띄운다(ADR-4).
- **서버 판정과 기기 날짜 조작 막기:** 기기 현지 날짜를 믿는다. 게임 서버 저장 기능에서 서버 시각이 생긴 뒤 다룬다(ADR-2 TODO).
- **젬의 가치 정하기(가중치와 하루 횟수 조정):** 젬을 쓰는 상점이 범위 밖이라 지금 정할 수 없다. 처음 값으로 시작한다(ADR-7 TODO).
- **휠이 멈춘 뒤에 재화 반영, 재화가 HUD로 날아가는 연출:** 지급은 누르는 순간 끝나고 HUD는 그때 오른다(ADR-3).
- **멈출 때 튕김·소리·칸 깜빡임, 큰 칸 전용 연출:** 회전 연출은 ADR-10의 DOTween 회전 하나다.
- **앱을 켜 둔 채 자정을 넘길 때 알림 점 즉시 갱신:** 다음 판정 때 맞춰진다(ADR-5).
- **횟수 초기화 치트(디버그 버튼, 메뉴):** 다음 날 동작은 기기 날짜를 바꾸거나 PlayerPrefs의 `{email}_Roulette_LastSpinDate`를 지워 확인한다.
- **이벤트 기간에 가중치·횟수를 바꾸는 운영 기능:** 값은 SO 에셋을 고쳐 바꾼다.
- **프리팹 자식 이름 바꾸기:** 골드 칸이어도 자식 이름은 `GemIcon0~5` 그대로 쓴다(ADR-6).

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 룰렛 | 하루 정해진 횟수만큼 무료로 돌려 보상을 받는 뽑기 | Roulette |
| 칸 | 휠의 한 칸. 재화 종류, 개수, 가중치를 가진다 | RouletteSlot |
| 가중치 | 칸이 뽑히는 상대적인 크기. 확률 = 가중치 / 가중치 합 | Weight |
| 하루 횟수 | 하루에 무료로 돌릴 수 있는 횟수 | DailySpinCount |
| 쓴 횟수 | 오늘 돌린 횟수 | UsedCount |
| 남은 횟수 | `max(0, 하루 횟수 - 쓴 횟수)` | RemainingCount |
| 돌리기 | 결과를 정하고 기록하고 지급하는 한 번의 행동 | Spin |
| 룰렛 기획 표 | 하루 횟수와 6칸 표를 담은 SO | RouletteSpecTableSO |
| 무작위 제공자 | 0 이상 1 미만의 실수를 돌려주는 약속 | IRandomProvider |
