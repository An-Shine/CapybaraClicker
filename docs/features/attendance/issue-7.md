# 이슈 7. 앱 복귀 때 다시 판정

- 기준: [issues.md](issues.md) 이슈 7, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: 없음
- 이슈 1~6에서 승인된 타입은 다시 정하지 않고, 이번 이슈에서 더하는 것만 정한다.

## 시그니처

이 이슈는 EditMode 완료 조건이 없다(ADR-10). 새 타입도 새 필드도 없다. `AttendanceManager`에 Unity 콜백 하나만 더한다. 팝업과 `UI_AttendanceButton`(RedDot)은 고치지 않는다.

```csharp
// Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs (변경분)
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private void OnApplicationFocus(bool hasFocus);   // 추가: hasFocus가 true일 때만 OnAttendanceChanged를 한 번 호출
}
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `OnApplicationFocus(hasFocus)` | `hasFocus`가 false(앱에서 벗어남) | 이벤트 없음 |
| `OnApplicationFocus(hasFocus)` | `hasFocus`가 true(복귀) | `OnAttendanceChanged`를 한 번 호출, 기록과 저장소는 건드리지 않음 |
| `OnApplicationFocus(hasFocus)` | 구독자가 없음 | `?.Invoke()`라 아무 일 없음 |

### 현재 코드로 확인한 것

- `UI_AttendanceButton`(RedDot)은 `Subscribe()`에서 `OnAttendanceChanged += Refresh`를 이미 구독한다. `Refresh()`는 `CanClaim()`으로 RedDot을 켜고 끈다. 팝업이 켜진 동안에도 HUD는 켜져 있어 구독이 유지된다.
- `UI_AttendancePopup`은 `OnEnable`에서 `OnAttendanceChanged += Refresh`를 구독하고 `OnDisable`에서 푼다. 즉 열려 있을 때만 구독한다.
- 팝업이 꺼져 있을 때 이벤트가 나가면 팝업은 듣지 못한다. 그러나 `Open()`이 `SetActive(true)` 뒤 `DrawRewards()`와 `Refresh()`를 항상 부르므로, 다음에 열 때 그 순간의 날짜로 다시 그려진다. 구독이 풀려 있어도 빠지는 것이 없다.
- 「날짜가 바뀌지 않으면 그대로」: `RedDot`의 `Refresh`와 팝업의 `Refresh`는 `AttendanceManager.Record`와 `CanClaim()`만 읽어 같은 값으로 칸, Highlight, ClaimButton, RedDot을 다시 쓴다. 이벤트가 나가도 같은 값이면 결과가 그대로다. 받기 연출(`Confetti`, `FxGlow`, `FxRays`)은 `Refresh`가 건드리지 않아 복귀로 꺼지지 않는다.
- `OnApplicationFocus(true)`는 앱 시작 때도 한 번 불릴 수 있다. 그때 구독자가 없거나 같은 값으로 다시 그릴 뿐이라 문제가 없다. `OnAwake`가 `_record`와 `_dateProvider`를 먼저 만들므로 구독자가 `CanClaim()`을 불러도 안전하다.

EditMode로 테스트할 타입은 없다. 모두 Play로 확인한다.

## 테스트 시나리오

없음(EditMode 완료 조건 없음)

## Play로 확인

issues.md 이슈 7의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] AC-1 Given 오늘 보상을 받아 `RedDot`이 꺼진 상태, When 앱(또는 에디터 Game 창)에서 벗어나 기기 날짜를 하루 뒤로 바꾸고 돌아오면, Then `RedDot`이 켜진다.
- [ ] AC-2 Given 오늘 받은 뒤 팝업이 열려 있는 상태, When 같은 방법으로 날이 바뀐 뒤 돌아오면, Then 팝업의 다음 칸에 `Highlight`가 켜지고 `ClaimButton`이 켜진다. `RedDot`도 같은 순간에 켜진다.
- [ ] AC-3 Given 날짜가 바뀌지 않은 상태, When 앱에서 벗어났다 돌아오면, Then `RedDot`과 팝업이 그대로다.
- [ ] AC-4 Given 앱 복귀로 새 날이 된 상태, When 팝업에서 받으면, Then 정상적으로 다음 칸 보상을 받는다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 날이 바뀐 뒤 복귀하면 RedDot 켜짐 | Play | 「Play로 확인」 |
| AC-2 열린 팝업이 새 날로 바뀌고 RedDot도 함께 켜짐 | Play | 「Play로 확인」 |
| AC-3 날짜가 그대로면 RedDot과 팝업 그대로 | Play | 「Play로 확인」 |
| AC-4 복귀로 새 날이 된 뒤 받으면 정상 지급 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 0, Play 4 |
| 시나리오 | OK | 시그니처만(AttendanceManager.OnApplicationFocus) |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | EditMode 조건 없음 |
| 화면 코드 | OK | 앱 복귀(hasFocus true) 때 OnAttendanceChanged 한 번 호출(12줄) |
| 검증 | OK | Play 4/4 코드 있음 |
| Refactor | OK | 고칠 것 없음, 테스트 83 그대로 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

- 없음

### Play로 확인

- [ ] (AC-1) 받아서 RedDot이 꺼진 상태에서 Game 창 밖으로 나가 기기 날짜를 하루 뒤로 바꾸고 돌아오면 RedDot이 켜지는지 본다
- [ ] (AC-2) 받은 뒤 팝업을 연 채로 같은 방법으로 돌아오면 다음 칸 Highlight와 ClaimButton, RedDot이 함께 켜지는지 본다
- [ ] (AC-3) 날짜를 바꾸지 않고 나갔다 돌아오면 RedDot과 팝업이 그대로인지 본다
- [ ] (AC-4) 복귀로 새 날이 된 뒤 받으면 다음 칸 보상이 정상 지급되는지 본다

참고(검증 메모, 완료 조건 밖): 받은 직후 팝업을 닫지 않은 채 날이 바뀌어 복귀하면 이전 받기 연출(Confetti 등)이 켜진 채 새 칸 강조와 함께 보일 수 있다.
