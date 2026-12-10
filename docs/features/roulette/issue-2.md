# 이슈 2. 돌리기를 누르면 뽑힌 칸의 보상을 받고 남은 횟수가 준다

- 기준: [issues.md](issues.md) 이슈 2, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: `Assets/01_Script/Tests/Editor/Roulette/RouletteSlotPickerTests.cs`, `Assets/01_Script/Tests/Editor/Roulette/RouletteRecordTests.cs`

## 시그니처

PRD ADR-2, ADR-3, ADR-9, ADR-11을 따르고, 이슈 1의 `RouletteSlot`, `RouletteSpecTableSO`, `RouletteManager`, `UI_RoulettePopup`을 이어서 쓴다. PRD에 없는 새 이름은 없다. 시그니처가 PRD와 다른 곳은 아래 둘이다.

- `RouletteRecord`의 메서드는 `today`를 받는다. 이 이슈에서 `today`는 `TrySpin`이 마지막 날짜를 적는 데만 쓴다. 다음 날 초기화와 날짜 되돌림은 이슈 5에서 같은 시그니처 안에 넣는다.
- `RouletteSlotPicker.Pick`은 잘못된 입력(null, 빈 목록, 범위 밖 `roll`)을 예외로 막는다. PRD는 이 경우를 정하지 않았다.

```csharp
// Assets/01_Script/Outgame/Roulette/4.Domain/RouletteSlotPicker.cs
public static class RouletteSlotPicker
{
    public static int Pick(IReadOnlyList<RouletteSlot> slots, double roll);
}

// Assets/01_Script/Outgame/Roulette/4.Domain/IReadOnlyRouletteRecord.cs
public interface IReadOnlyRouletteRecord
{
    int UsedCount { get; }
    DateTime? LastSpinDate { get; }
    int GetRemainingCount(DateTime today, int dailySpinCount);
    bool CanSpin(DateTime today, int dailySpinCount);
}

// Assets/01_Script/Outgame/Roulette/4.Domain/RouletteRecord.cs
public class RouletteRecord : IReadOnlyRouletteRecord
{
    public RouletteRecord(int usedCount, DateTime? lastSpinDate);
    public int UsedCount { get; }
    public DateTime? LastSpinDate { get; }
    public int GetRemainingCount(DateTime today, int dailySpinCount);
    public bool CanSpin(DateTime today, int dailySpinCount);
    public bool TrySpin(DateTime today, int dailySpinCount);
}

// Assets/01_Script/Outgame/Roulette/4.Domain/IRandomProvider.cs (Play로 확인)
public interface IRandomProvider
{
    double NextDouble();
}

// Assets/01_Script/Outgame/Roulette/4.Domain/SystemRandomProvider.cs (Play로 확인)
public class SystemRandomProvider : IRandomProvider
{
    public double NextDouble();
}

// Assets/01_Script/Outgame/Roulette/2.UseCase/SpinRouletteUseCase.cs (Play로 확인)
public class SpinRouletteUseCase
{
    public SpinRouletteUseCase(IRandomProvider randomProvider);
    public bool Execute(out int slotIndex);
}

// Assets/01_Script/Outgame/Roulette/3.Manager/RouletteManager.cs (Play로 확인, 이슈 1 타입에 더함)
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    public IReadOnlyRouletteRecord Record { get; }
    public event Action OnRouletteChanged;
    public int GetRemainingCount();
    public bool CanSpin();
    public bool TrySpin();
}

// Assets/01_Script/UI/Roulette/UI_RoulettePopup.cs (Play로 확인, 이슈 1 타입에 더함)
// 「돌리기」 버튼, RemainingText, MessageText 필드는 프리팹 이름 그대로 연결
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `RouletteSlotPicker.Pick` | `slots`가 null | `ArgumentNullException` |
| `RouletteSlotPicker.Pick` | `slots`가 빈 목록 | `ArgumentException` |
| `RouletteSlotPicker.Pick` | `roll`이 0 미만이거나 1 이상 | `ArgumentOutOfRangeException` |
| `RouletteRecord(...)` | `usedCount`가 음수 | `ArgumentOutOfRangeException` |
| `RouletteRecord.TrySpin` | 남은 횟수가 0 | `false`, 상태 그대로 |
| `RouletteRecord.GetRemainingCount` | 쓴 횟수가 하루 횟수 이상 | `0`(음수가 되지 않음) |
| `SpinRouletteUseCase.Execute` | `CanSpin()`이 거짓 또는 `TrySpin()` 실패 | `false`, `slotIndex`는 -1 (Play로 확인) |

EditMode 대상은 `RouletteSlotPicker`, `RouletteRecord`다. `IRandomProvider`, `SystemRandomProvider`, `SpinRouletteUseCase`, `RouletteManager`, UI는 Play로 확인한다(ADR-12).

## 테스트 시나리오

### RouletteSlotPicker.Pick
- [x] [경계] RouletteSlotPicker.Pick — 가중치 40/25/15/10/7/3인 6칸에서 roll 0이면 0번 칸을 돌려준다 (AC-1)
- [x] [경계] RouletteSlotPicker.Pick — 같은 6칸에서 roll 0.39이면 0번 칸을 돌려준다 (AC-2)
- [x] [경계] RouletteSlotPicker.Pick — 같은 6칸에서 roll 0.40이면 1번 칸을 돌려준다 (AC-3)
- [x] [경계] RouletteSlotPicker.Pick — 같은 6칸에서 roll 0.9999이면 5번 칸을 돌려준다 (AC-4)
- [x] [정상] RouletteSlotPicker.Pick — 가중치가 모두 1인 6칸에서 roll 0.5이면 3번 칸을 돌려준다 (AC-5)
- [x] [예외] RouletteSlotPicker.Pick — roll 1.0이면 ArgumentOutOfRangeException을 던진다 (이슈에 없던 시나리오)
- [x] [예외] RouletteSlotPicker.Pick — roll -0.1이면 ArgumentOutOfRangeException을 던진다 (이슈에 없던 시나리오)
- [x] [예외] RouletteSlotPicker.Pick — slots가 null이면 ArgumentNullException을 던진다 (이슈에 없던 시나리오)
- [x] [예외] RouletteSlotPicker.Pick — slots가 빈 목록이면 ArgumentException을 던진다 (이슈에 없던 시나리오)

### RouletteRecord 생성과 읽기
- [x] [정상] RouletteRecord.UsedCount, RouletteRecord.LastSpinDate — 쓴 횟수 2, 날짜 2026-12-10으로 만들면 그 값 그대로 읽힌다 (이슈에 없던 시나리오)
- [x] [예외] RouletteRecord — 쓴 횟수 -1로 만들면 ArgumentOutOfRangeException을 던진다 (AC-6)

### RouletteRecord.GetRemainingCount
- [x] [정상] RouletteRecord.GetRemainingCount — 쓴 횟수 0, 날짜 없음인 기록에서 하루 횟수 3으로 물으면 3이다 (AC-7)
- [x] [정상] RouletteRecord.GetRemainingCount — 오늘 1번 쓴 기록에서 하루 횟수 3으로 물으면 2이다 (이슈에 없던 시나리오)
- [x] [경계] RouletteRecord.GetRemainingCount — 오늘 3번 쓴 기록에서 하루 횟수 3으로 물으면 0이다 (이슈에 없던 시나리오)
- [x] [경계] RouletteRecord.GetRemainingCount — 오늘 3번 쓴 기록에서 하루 횟수 2로 물으면 0이다 (AC-11)

### RouletteRecord.CanSpin
- [x] [정상] RouletteRecord.CanSpin — 쓴 횟수 0, 날짜 없음인 기록에서 하루 횟수 3으로 물으면 true다 (이슈에 없던 시나리오)
- [x] [경계] RouletteRecord.CanSpin — 오늘 2번 쓴 기록에서 하루 횟수 3으로 물으면 true다 (이슈에 없던 시나리오)
- [x] [경계] RouletteRecord.CanSpin — 오늘 3번 쓴 기록에서 하루 횟수 3으로 물으면 false다 (AC-10)

### RouletteRecord.TrySpin
- [x] [정상] RouletteRecord.TrySpin — 쓴 횟수 0인 기록에서 오늘 부르면 true를 돌려준다 (AC-8)
- [x] [정상] RouletteRecord.TrySpin — 쓴 횟수 0인 기록에서 오늘 부르면 UsedCount는 1이다 (AC-8)
- [x] [정상] RouletteRecord.TrySpin — 쓴 횟수 0인 기록에서 오늘 부르면 LastSpinDate는 오늘이다 (AC-8)
- [x] [경계] RouletteRecord.TrySpin — 오늘 2번 쓴 기록에서 하루 횟수 3으로 부르면 true를 돌려주고 UsedCount는 3이다 (이슈에 없던 시나리오)
- [x] [경계] RouletteRecord.TrySpin — 시각이 낀 오늘(2026-12-10 15:30)로 부르면 LastSpinDate는 2026-12-10 0시다 (이슈에 없던 시나리오)
- [x] [예외] RouletteRecord.TrySpin — 오늘 3번 쓴 기록에서 하루 횟수 3으로 부르면 false를 돌려준다 (AC-9)
- [x] [예외] RouletteRecord.TrySpin — 오늘 3번 쓴 기록에서 실패한 뒤 UsedCount는 3 그대로다 (AC-9)
- [x] [예외] RouletteRecord.TrySpin — 오늘 3번 쓴 기록에서 같은 날 TrySpin이 실패한 뒤 LastSpinDate는 그대로(오늘)다 (이슈에 없던 시나리오)

시나리오 수: 정상 8, 경계 10, 예외 8 (합계 26).

## Play로 확인

issues.md 이슈 2의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] (AC-12) Given 팝업을 처음 연 상태, When 화면을 보면, Then `RemainingText`는 `남은 횟수: 3/3`이다.
- [ ] (AC-13) Given 남은 횟수 3, When 「돌리기」를 누르면, Then HUD 젬이 뽑힌 칸의 개수만큼 오르고, `MessageText`에 「젬 N개 획득!」이, `RemainingText`에 `남은 횟수: 2/3`이 뜬다.
- [ ] (AC-14) Given 남은 횟수 1, When 「돌리기」를 누르면, Then `남은 횟수: 0/3`이 되고 「돌리기」를 누를 수 없으며 `MessageText`에 「내일 다시 돌릴 수 있어요」가 뜬다.
- [ ] (AC-15) Given 0번 칸 가중치를 1000으로 바꾼 표, When 「돌리기」를 3번 누르면, Then 거의 매번 젬 1개를 받는다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 roll 0 → 0번 | EditMode | Pick 경계 |
| AC-2 roll 0.39 → 0번 | EditMode | Pick 경계 |
| AC-3 roll 0.40 → 1번 | EditMode | Pick 경계 |
| AC-4 roll 0.9999 → 5번 | EditMode | Pick 경계 |
| AC-5 가중치 모두 1, roll 0.5 → 3번 | EditMode | Pick 정상 |
| AC-6 음수 쓴 횟수 거부 | EditMode | RouletteRecord 예외 |
| AC-7 처음 남은 횟수 3 | EditMode | GetRemainingCount 정상 |
| AC-8 TrySpin 성공, UsedCount 1, LastSpinDate 오늘 | EditMode | TrySpin 정상 3개 |
| AC-9 3번 쓴 뒤 TrySpin 실패, UsedCount 3 | EditMode | TrySpin 예외 |
| AC-10 3번 쓴 뒤 CanSpin false | EditMode | CanSpin 경계 |
| AC-11 하루 횟수 2, 쓴 횟수 3이면 남은 횟수 0 | EditMode | GetRemainingCount 경계 |
| AC-12~15 | Play | 「Play로 확인」 |

- 6단계에서 더한 시나리오: 없음. 모든 EditMode 완료 조건이 시나리오에 있다.
- 이슈에 없던 시나리오: `roll` 1.0·-0.1과 null·빈 목록 거부 4개, 생성 후 읽기, 남은 횟수 2·0, `CanSpin` 처음·2번 쓴 뒤, `TrySpin` 3번째 성공·시각 제거·실패 뒤 날짜 유지. 경계와 예외에서 새로 뽑았다.
- 이 이슈에 넣지 않은 것: 다음 날 초기화, 날짜 되돌림, 마지막 날짜가 앞으로만 가는 규칙(이슈 5).
- 이미 동작하는 시나리오: 없음. `RouletteSlotPicker`와 `RouletteRecord`가 아직 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | `GameScene.unity`는 이 루프 밖의 변경이라 빼고 진행 |
| 시나리오 | OK | 정상 8, 경계 10, 예외 8 |
| Red | OK | 새 테스트 26개 모두 실패(구현 없음 26) |
| Green | OK | 1번째 시도, 실패 26 → 0 |
| 화면 코드 | OK | IRandomProvider, SystemRandomProvider, SpinRouletteUseCase, RouletteManager 기록·이벤트, UI_RoulettePopup 돌리기·문구 |
| 검증 | OK | EditMode 11/11 충족, Play 4개 코드 있음 |
| 테스트 바로잡기 | OK | "실패 뒤 LastSpinDate 그대로" 테스트의 Given을 어제 → 오늘로 고침(이슈 5에서 깨지지 않게) |
| Refactor | OK | 고침 2(지역 변수 이름, 주석), 건너뜀 2, 테스트 195 → 195 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. `UI_RoulettePopup` 프리팹의 `UI_RoulettePopup` 컴포넌트 `_spinButton`에 `SpinButton`을 넣는다
2. 같은 컴포넌트 `_remainingText`에 `RemainingText`를 넣는다
3. 같은 컴포넌트 `_messageText`에 `MessageText`를 넣는다
4. 프리팹을 저장한다

### Play로 확인

- [ ] (AC-12) 팝업을 처음 열면 `남은 횟수: 3/3`인지 본다
- [ ] (AC-13) 돌리기를 1번 누르면 HUD 젬이 뽑힌 칸만큼 오르고 「젬 N개 획득!」, `남은 횟수: 2/3`이 뜨는지 본다
- [ ] (AC-14) 3번 누르면 `남은 횟수: 0/3`, 돌리기가 막히고 「내일 다시 돌릴 수 있어요」가 뜨는지 본다(마지막 회차의 획득 문구는 이 안내로 덮인다)
- [ ] (AC-15) 0번 칸 가중치를 1000으로 바꾸고 3번 돌려 거의 매번 젬 1개를 받는지 본다
- [ ] (리팩터 뒤 다시 볼 것) 돌리기 → 획득 문구에 재화 이름이 맞게 나오는지 본다
