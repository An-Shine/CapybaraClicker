# 이슈 4. 받을 때 연출

- 기준: [issues.md](issues.md) 이슈 4, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: 없음
- 이슈 1~3에서 승인된 타입은 다시 정하지 않고, 이번 이슈에서 더하는 것만 정한다.

## 시그니처

이 이슈는 EditMode 완료 조건이 없다(ADR-10). 새 타입은 없고, 이슈 2에서 만든 `UI_AttendancePopup`에 연출을 켜는 코드만 더한다. 연출 오브젝트 필드(`_confetti`, `_fxGlow`, `_fxRays`)와 열 때 끄는 `HideExampleState`는 이미 있다. `Slot7/FxSparkle`은 건드리지 않는다.

```csharp
// Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs (변경분)
public class UI_AttendancePopup : MonoBehaviour
{
    // 기존 [SerializeField] private GameObject _confetti, _fxGlow, _fxRays 그대로 사용

    private void OnClaimClicked();      // 변경: ClaimAttendanceUseCase.Execute()가 true일 때만 ShowClaimEffect() 호출
    private void ShowClaimEffect();     // 추가: _confetti, _fxGlow, _fxRays를 켬
    private void HideClaimEffect();     // 추가: 세 연출을 끔, HideExampleState와 Close가 함께 씀
    public void Close();                // 변경: HideClaimEffect() 호출 뒤 팝업을 끔
}
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `OnClaimClicked()` | `Execute()`가 `false` (받을 수 없음) | 연출을 켜지 않음 |
| `Open()` | 연출이 켜진 채 닫았다가 다시 엶 | `HideExampleState`가 `HideClaimEffect()`로 연출을 끔 |
| `Close()` | 연출이 켜진 채 닫음 | `Close()`가 `HideClaimEffect()`로 연출을 끔 |

EditMode로 테스트할 타입은 없다. 모두 Play로 확인한다.

## 테스트 시나리오

없음(EditMode 완료 조건 없음)

## Play로 확인

issues.md 이슈 4의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] AC-1 Given 오늘 받지 않은 상태로 열린 팝업, When `ClaimButton`을 누르면, Then `Confetti`, `FxGlow`, `FxRays`가 켜진다.
- [ ] AC-2 Given 연출이 켜진 팝업, When 팝업을 닫았다가 다시 열면, Then 연출이 꺼져 있다.
- [ ] AC-3 Given 오늘 이미 받은 상태, When 팝업을 열면, Then 연출이 꺼져 있다.
- [ ] AC-4 Given 받을 수 없는 상태, When 꺼진 `ClaimButton`을 눌러 보면, Then 연출이 켜지지 않는다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 받으면 연출 켜짐 | Play | 「Play로 확인」 |
| AC-2 닫고 다시 열면 꺼짐 | Play | 「Play로 확인」 |
| AC-3 이미 받은 상태로 열면 꺼짐 | Play | 「Play로 확인」 |
| AC-4 받을 수 없으면 켜지지 않음 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 0, Play 4 |
| 시나리오 | OK | 시그니처만(UI_AttendancePopup 변경) |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | EditMode 조건 없음 |
| 화면 코드 | OK | 받기 성공 때만 연출 켜기, 닫을 때·열 때 연출 끄기(HideClaimEffect). 검증 지적으로 Close에서 끄기 보완 |
| 검증 | OK | Play 4/4 코드 있음(AC-2는 보완 전 「다시 열 때만 끔」 지적) |
| Refactor | OK | 고칠 것 없음, 테스트 83 그대로 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

- UI_AttendancePopup의 `_confetti`, `_fxGlow`, `_fxRays`가 연결돼 있는지 확인한다(이슈 1에서 연결함). 비어 있으면 받기 때 오류가 난다.

### Play로 확인

- [ ] (AC-1) 받지 않은 상태에서 ClaimButton을 누르면 Confetti, FxGlow, FxRays가 켜지고 Slot7/FxSparkle은 그대로인지 본다
- [ ] (AC-2) 연출이 켜진 채 닫았다 다시 열면 연출이 꺼져 있는지 본다
- [ ] (AC-3) 오늘 이미 받은 상태로 열면 연출이 꺼져 있는지 본다
- [ ] (AC-4) 받을 수 없는 상태에서 ClaimButton이 꺼져 있고 연출이 켜지지 않는지 본다
