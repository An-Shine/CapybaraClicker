# 이슈 5. HUD RedDot

- 기준: [issues.md](issues.md) 이슈 5, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: 없음
- 이슈 1~4에서 승인된 타입은 다시 정하지 않고, 이번 이슈에서 더하는 것만 정한다.

## 시그니처

이 이슈는 EditMode 완료 조건이 없다(ADR-10). 새 타입은 없다. 이슈 1에서 만든 `UI_AttendanceButton`에 `RedDot` 필드와 갱신을 더하고, `UI_AttendancePopup`에 닫힘 이벤트 하나를 더한다. 매니저는 이미 있는 `CanClaim()`과 `OnAttendanceChanged`를 그대로 읽는다(매니저는 고치지 않는다). 앱 복귀 때 이벤트를 내는 `OnApplicationFocus`는 이슈 7이 맡는다.

`RedDot` 경로: `Assets/02_Prefab/UI/HUD.prefab`에서 `HUD/.../TopBar/AttendanceButton/RedDot` (AttendanceButton의 직접 자식, 프리팹에는 꺼져 있음).

```csharp
// Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs (변경분)
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private GameObject _redDot;   // 추가: HUD/.../TopBar/AttendanceButton/RedDot

    private void OnEnable();    // 추가: AttendanceManager.OnAttendanceChanged와 _popup.OnClosed 구독, Refresh() 한 번 호출(씬 진입)
    private void OnDisable();   // 추가: 두 구독 해제(매니저가 null이면 건너뜀)
    private void Refresh();     // 추가: _redDot.SetActive(AttendanceManager.Instance.CanClaim())
}

// Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs (변경분)
public class UI_AttendancePopup : MonoBehaviour
{
    public event Action OnClosed;   // 추가: Close()가 팝업을 끈 뒤 한 번 호출
    public void Close();            // 변경: 마지막에 OnClosed?.Invoke()
}
```

팝업 닫기를 버튼이 아는 방법: 버튼이 `_popup.OnClosed` 이벤트를 구독해 `Refresh()`를 부른다. 팝업이 꺼져 있어도 컴포넌트와 이벤트는 살아 있어 구독이 유지된다. 팝업을 연 채 자정이 지나면 날짜가 바뀌어도 `RedDot`은 그대로이고(`Update`로 읽지 않음), 닫을 때 `Refresh()`가 오늘 날짜로 다시 판정해 켠다.

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `Refresh()` | 오늘 이미 받음 | `_redDot` 꺼짐 |
| `Refresh()` | 오늘 받지 않음(새 날 포함) | `_redDot` 켜짐 |
| `OnDisable()` | `AttendanceManager.Instance`가 null | 구독 해제를 건너뜀(오류 없음) |

EditMode로 테스트할 타입은 없다. 모두 Play로 확인한다.

## 테스트 시나리오

없음(EditMode 완료 조건 없음)

## Play로 확인

issues.md 이슈 5의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] AC-1 Given 오늘 받지 않은 계정, When GameScene에 들어오면, Then `RedDot`이 켜져 있다.
- [ ] AC-2 Given `RedDot`이 켜진 상태, When 팝업에서 보상을 받으면, Then `RedDot`이 바로 꺼진다.
- [ ] AC-3 Given 오늘 이미 받은 계정, When GameScene에 들어오면, Then `RedDot`이 꺼져 있다.
- [ ] AC-4 Given 팝업을 연 채 자정이 지나 새 날이 된 상태, When 팝업을 닫으면, Then `RedDot`이 켜진다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 안 받은 채 진입하면 켜짐 | Play | 「Play로 확인」 |
| AC-2 받으면 바로 꺼짐 | Play | 「Play로 확인」 |
| AC-3 받은 채 진입하면 꺼짐 | Play | 「Play로 확인」 |
| AC-4 자정 넘겨 팝업 닫으면 켜짐 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 0, Play 4 |
| 시나리오 | OK | 시그니처만(UI_AttendanceButton, UI_AttendancePopup.OnClosed) |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | EditMode 조건 없음 |
| 화면 코드 | OK | 버튼이 Start에서 판정·구독, OnAttendanceChanged와 팝업 OnClosed로 RedDot 다시 그림 |
| 검증 | OK | Play 4/4 코드 있음 |
| Refactor | OK | 고칠 것 없음(건너뜀 2: 구독 시점 바뀔 위험), 테스트 83 그대로 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. GameScene의 HUD 아래 TopBar/AttendanceButton을 고른다(UI_AttendanceButton은 씬 인스턴스에 붙어 있음).
2. UI_AttendanceButton 컴포넌트 `_redDot` 칸에 그 버튼의 자식 `RedDot`을 끌어 넣는다. 비어 있으면 Start에서 NullReferenceException이 난다.
3. 씬을 저장한다.

### Play로 확인

- [ ] (AC-1) 오늘 받지 않은 계정으로 들어오면 RedDot이 켜져 있는지 본다
- [ ] (AC-2) 팝업에서 받으면 RedDot이 바로 꺼지는지 본다
- [ ] (AC-3) 오늘 이미 받은 계정으로 들어오면 RedDot이 꺼져 있는지 본다
- [ ] (AC-4) 받은 뒤 팝업을 열어 둔 채 기기 시계를 다음 날로 넘기고 닫으면 RedDot이 켜지는지 본다
