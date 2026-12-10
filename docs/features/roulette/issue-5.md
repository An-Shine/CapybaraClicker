# 이슈 5. 다음 날이 되면 다시 3번 돌릴 수 있다

- 기준: [issues.md](issues.md) 이슈 5, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: `Assets/01_Script/Tests/Editor/Roulette/RouletteRecordTests.cs` (이슈 2의 파일에 이어 씀)

## 시그니처

시그니처는 바꾸지 않는다. 이슈 2에서 승인된 `RouletteRecord`, `IReadOnlyRouletteRecord`를 그대로 쓰고, 같은 시그니처 안의 날짜 판정만 바꾼다(PRD ADR-2). 새 타입과 새 이름은 없다.

```csharp
// Assets/01_Script/Outgame/Roulette/4.Domain/RouletteRecord.cs (이슈 2와 같음, 본문 규칙만 바뀜)
public class RouletteRecord : IReadOnlyRouletteRecord
{
    public RouletteRecord(int usedCount, DateTime? lastSpinDate);
    public int UsedCount { get; }
    public DateTime? LastSpinDate { get; }
    public int GetRemainingCount(DateTime today, int dailySpinCount);
    public bool CanSpin(DateTime today, int dailySpinCount);
    public bool TrySpin(DateTime today, int dailySpinCount);
}
```

날짜 규칙(ADR-2): `today.Date`가 `LastSpinDate.Date`보다 뒤이면 쓴 횟수 0으로 본다. 같거나 앞이면 저장된 쓴 횟수를 쓴다. `LastSpinDate`가 없으면 저장된 쓴 횟수를 쓴다. `TrySpin` 성공 뒤 `LastSpinDate`는 `max(마지막 날짜.Date, today.Date)`다.

화면 쪽(`RouletteManager.OnApplicationFocus`, `UI_RoulettePopup.OnEnable`)은 Play로 확인한다(ADR-12).

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `RouletteRecord.TrySpin` | 마지막 날짜가 오늘 이후이고 쓴 횟수가 하루 횟수 이상 | `false`, 상태 그대로 |
| `RouletteRecord.TrySpin` | 오늘 이미 하루 횟수만큼 씀 | `false`, 상태 그대로 (이슈 2와 같음) |

## 테스트 시나리오

### RouletteRecord.GetRemainingCount
- [x] [정상] RouletteRecord.GetRemainingCount — 어제(2026-12-10) 3번 쓴 기록에서 오늘(2026-12-11), 하루 횟수 3으로 물으면 3이다 (AC-1)
- [x] [경계] RouletteRecord.GetRemainingCount — 어제 23시 59분에 2번 쓴 기록에서 오늘 0시 0분, 하루 횟수 3으로 물으면 3이다 (AC-3)
- [x] [경계] RouletteRecord.GetRemainingCount — 오늘(2026-12-11 09:00) 2번 쓴 기록에서 같은 날 다른 시각(2026-12-11 23:00), 하루 횟수 3으로 물으면 1이다 (AC-4) (이미 동작)
- [x] [경계] RouletteRecord.GetRemainingCount — 마지막 날짜가 오늘 23시 59분이고 2번 쓴 기록에서 오늘 0시 0분으로 물으면 1이다 (이슈에 없던 시나리오) (이미 동작)
- [x] [경계] RouletteRecord.GetRemainingCount — 마지막 날짜가 내일(2026-12-12)이고 3번 쓴 기록에서 오늘로 물으면 0이다 (AC-5) (이미 동작)
- [x] [경계] RouletteRecord.GetRemainingCount — 마지막 날짜가 내일이고 1번 쓴 기록에서 오늘로 물으면 2다 (이슈에 없던 시나리오) (이미 동작)

### RouletteRecord.CanSpin
- [x] [정상] RouletteRecord.CanSpin — 어제 3번 쓴 기록에서 오늘, 하루 횟수 3으로 물으면 true다 (이슈에 없던 시나리오)
- [x] [경계] RouletteRecord.CanSpin — 마지막 날짜가 내일이고 3번 쓴 기록에서 오늘로 물으면 false다 (이슈에 없던 시나리오) (이미 동작)

### RouletteRecord.TrySpin
- [x] [정상] RouletteRecord.TrySpin — 어제 3번 쓴 기록에서 오늘 부르면 true를 돌려준다 (AC-2)
- [x] [정상] RouletteRecord.TrySpin — 어제 3번 쓴 기록에서 오늘 부른 뒤 UsedCount는 1이다 (AC-2)
- [x] [정상] RouletteRecord.TrySpin — 어제 3번 쓴 기록에서 오늘 부른 뒤 LastSpinDate는 오늘 0시다 (AC-2)
- [x] [경계] RouletteRecord.TrySpin — 어제 1번 쓴 기록에서 오늘 부른 뒤 UsedCount는 1이다(어제 횟수에 더하지 않음) (이슈에 없던 시나리오)
- [x] [경계] RouletteRecord.TrySpin — 마지막 날짜가 내일이고 1번 쓴 기록에서 오늘 부르면 true를 돌려준다 (AC-6) (이미 동작)
- [x] [경계] RouletteRecord.TrySpin — 마지막 날짜가 내일이고 1번 쓴 기록에서 오늘 부른 뒤 UsedCount는 2다 (AC-6) (이미 동작)
- [x] [경계] RouletteRecord.TrySpin — 마지막 날짜가 내일이고 1번 쓴 기록에서 오늘 부른 뒤 LastSpinDate는 내일 그대로다 (AC-6)
- [x] [경계] RouletteRecord.TrySpin — 날짜를 되돌려 돌린 뒤(내일 1번 → 오늘 TrySpin) 내일로 돌아와 하루 횟수 3으로 남은 횟수를 물으면 1이다(횟수를 다시 받지 않음) (이슈에 없던 시나리오) (이미 동작: 지금은 날짜를 보지 않아 통과함. 다음 날 초기화를 넣은 뒤에도 통과해야 하는 회귀 테스트)
- [x] [예외] RouletteRecord.TrySpin — 마지막 날짜가 내일이고 3번 쓴 기록에서 오늘 부르면 false를 돌려준다 (이슈에 없던 시나리오) (이미 동작)
- [x] [예외] RouletteRecord.TrySpin — 마지막 날짜가 내일이고 3번 쓴 기록에서 실패한 뒤 UsedCount는 3, LastSpinDate는 내일 그대로다 (이슈에 없던 시나리오) (이미 동작)

시나리오 수: 정상 5, 경계 11, 예외 2 (합계 18).

## Play로 확인

issues.md 이슈 5의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다. 날짜 바꾸기: Windows 설정 → 시간 및 언어 → 날짜 및 시간에서 「자동으로 시간 설정」을 끄고 날짜를 바꾼다. 확인 뒤 되돌린다.

- [ ] Given 오늘 3번 다 쓴 상태, When 게임을 끄고 기기 날짜를 다음 날로 바꾼 뒤 다시 들어가 팝업을 열면, Then `남은 횟수: 3/3`이고 「돌리기」를 누를 수 있다.
- [ ] Given 오늘 3번 다 쓰고 팝업을 연 채, When 기기 날짜를 다음 날로 바꾸고 Game 창을 다시 클릭(앱 복귀)하면, Then `남은 횟수: 3/3`으로 바뀌고 「돌리기」를 누를 수 있다.
- [ ] Given 다음 날로 바꿔 1번 돌린 상태, When 기기 날짜를 원래 날짜로 되돌리고 다시 들어가 팝업을 열면, Then 남은 횟수는 늘지 않는다(`남은 횟수: 2/3`).

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 어제 3번, 오늘 남은 횟수 3 | EditMode | GetRemainingCount 정상 |
| AC-2 어제 3번, 오늘 TrySpin true, UsedCount 1, LastSpinDate 오늘 | EditMode | TrySpin 정상 3개 |
| AC-3 어제 23:59, 오늘 0:00 남은 횟수 3 | EditMode | GetRemainingCount 경계 |
| AC-4 오늘 2번, 같은 날 다른 시각 남은 횟수 1 | EditMode | GetRemainingCount 경계 |
| AC-5 내일 날짜 3번, 오늘 남은 횟수 0 | EditMode | GetRemainingCount 경계 |
| AC-6 내일 1번, 오늘 TrySpin true, UsedCount 2, LastSpinDate 내일 | EditMode | TrySpin 경계 3개 |
| Play 3개 | Play | 「Play로 확인」 |

- 6단계에서 더한 시나리오: 없음. 모든 EditMode 완료 조건이 시나리오에 있다.
- 이슈에 없던 시나리오: 마지막 날짜가 오늘 23:59인 경우, 내일 1번 남은 횟수, `CanSpin` 2개, 어제 1번 뒤 `TrySpin`, 날짜를 되돌린 뒤 돌아와도 횟수를 다시 받지 않음, 내일 3번 `TrySpin` 실패와 상태 유지 2개.
- 이미 동작하는 시나리오(현재 구현이 날짜를 보지 않아 통과): GetRemainingCount 4개, CanSpin 1개, TrySpin 4개(성공 true, UsedCount 2, 실패 2개) 합계 9개.
- 이슈 2 테스트와 겹치지 않게, 같은 클래스에 `이슈 5` 구역을 나눠 쓴다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | |
| 시나리오 | OK | 정상 5, 경계 11, 예외 2, 이미 동작 9 |
| Red | OK(판단) | 새 테스트 18개 중 8개 실패(아직 안 함 8). 표시 없이 통과한 1개(날짜를 되돌린 뒤 내일로 돌아온 경우)는 지금 코드가 날짜를 보지 않아 통과한 회귀 테스트라 「이미 동작」으로 적고 계속함 |
| Green | OK | 1번째 시도, 실패 9 → 0 |
| 화면 코드 | OK | OnApplicationFocus 이벤트, 날짜가 바뀌면 안내 문구를 비움 |
| 검증 | OK | EditMode 6/6 충족, Play 3개 코드 있음 |
| Refactor | OK | 고침 2(IsNewDay 추출, CanSpin 한 번만 읽기), 건너뜀 1, 테스트 213 → 213 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. 추가 연결 없음

### Play로 확인

날짜 바꾸기: Windows 설정 → 시간 및 언어 → 날짜 및 시간에서 「자동으로 시간 설정」을 끄고 날짜를 바꾼다. 확인 뒤 되돌린다.

- [ ] (AC-7) 오늘 3번 다 쓰고 끈 뒤 날짜를 다음 날로 바꿔 다시 들어가 팝업을 열면 `3/3`, 돌리기가 눌리고 안내 문구가 없는지 본다
- [ ] (AC-8) 3번 다 쓰고 팝업을 연 채 날짜를 다음 날로 바꾸고 Game 창을 다시 클릭하면 `3/3`으로 바뀌고 돌리기가 눌리는지 본다
- [ ] (AC-9) 다음 날로 바꿔 1번 돌린 뒤 날짜를 되돌려 다시 들어가면 `2/3`이고 늘지 않는지 본다
- [ ] (리팩터 뒤 다시 볼 것) 돌리기 → 멈춘 뒤 문구와 버튼 상태가 이슈 3과 같은지 본다
