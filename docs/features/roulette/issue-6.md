# 이슈 6. 돌릴 수 있으면 룰렛 버튼에 알림 점이 켜진다

- 기준: [issues.md](issues.md) 이슈 6, [prd.md](prd.md) ADR-5
- 상태: REFACTOR 완료
- 테스트 파일: 없음

## 시그니처

새 타입은 없다. 이슈 1·2에서 승인된 `UI_RouletteButton`, `UI_RoulettePopup`, `RouletteManager`에 필드·이벤트·갱신 동작을 더한다. 출석의 `UI_AttendanceButton`(`_redDot`, Start/OnEnable 구독, `_popup.OnClosed`)과 `UI_AttendancePopup.OnClosed` 모양을 따른다.

```csharp
// Assets/01_Script/UI/Roulette/UI_RoulettePopup.cs (이벤트 추가)
public class UI_RoulettePopup : MonoBehaviour
{
    public event Action OnClosed;   // Close() 끝에서 OnClosed?.Invoke()
}

// Assets/01_Script/UI/Roulette/UI_RouletteButton.cs (필드와 갱신 동작 추가)
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private GameObject _redDot;

    private bool _started;
    private void Start();       // _started = true, Subscribe(), Refresh()
    private void OnEnable();    // _started일 때만 Subscribe(), Refresh()
    private void OnDisable();   // Unsubscribe()
    private void Subscribe();   // Unsubscribe() 뒤 RouletteManager.Instance.OnRouletteChanged, _popup.OnClosed에 Refresh 구독
    private void Unsubscribe(); // 매니저가 있을 때만 해제, _popup.OnClosed 해제
    private void Refresh();     // _redDot.SetActive(RouletteManager.Instance.CanSpin())
}
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `UI_RouletteButton.Refresh` | 없음. `CanSpin()`이 `false`면 `RedDot`을 끈다 | 예외 없음 |
| `UI_RouletteButton.Unsubscribe` | 종료 중 `RouletteManager.Instance`가 `null` | 매니저 해제를 건너뜀 |

모두 UI와 매니저 이벤트라 Play로 확인한다. EditMode로 테스트할 타입은 없다. 판정은 이슈 2·5의 `RouletteRecord.CanSpin`이 이미 테스트로 덮는다. PRD에 없던 새 이름은 없다.

## 테스트 시나리오

없음. 이 이슈에는 EditMode 완료 조건이 없다(ADR-12).

## Play로 확인

issues.md 이슈 6의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] Given 오늘 한 번도 돌리지 않은 상태, When GameScene에 들어오면, Then 룰렛 버튼의 `RedDot`이 켜져 있다.
- [ ] Given 남은 횟수 1, When 돌리고 팝업을 닫으면, Then `RedDot`이 꺼진다.
- [ ] Given 3번 다 써 `RedDot`이 꺼진 상태, When 기기 날짜를 다음 날로 바꾸고 Game 창을 다시 클릭(앱 복귀)하면, Then `RedDot`이 켜진다(날짜 바꾸기는 이슈 5와 같다).
- [ ] Given 2번 남은 상태, When 1번 돌리면, Then `RedDot`은 켜진 채다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| 없음 (EditMode) | 없음 | 없음 |
| Play 1 진입 시 켜짐 | Play | 「Play로 확인」 |
| Play 2 돌리고 닫으면 꺼짐 | Play | 「Play로 확인」 |
| Play 3 다음 날 앱 복귀 시 켜짐 | Play | 「Play로 확인」 |
| Play 4 2번 남은 상태에서 1번 돌려도 켜진 채 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 조건 0개 |
| 시나리오 | OK | 시그니처만 정함, Play 4개 |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | |
| 화면 코드 | OK | UI_RouletteButton 알림 점 판정, UI_RoulettePopup.OnClosed |
| 검증 | OK | Play 4개 코드 있음 |
| Refactor | OK | 고칠 것 없음, 테스트 213 → 213 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. 씬의 `UI_RouletteButton` 컴포넌트 `_redDot`에 버튼 자식 `RedDot`을 넣는다(검증 때 GameScene에 이미 연결된 것을 확인함. `_button`, `_popup`도 연결됐는지 함께 본다)

### Play로 확인

Play는 LoginScene에서 시작한다(로그인 없이 GameScene에서 시작하면 LoginScene으로 넘어간다).

- [ ] (AC-P1) 오늘 룰렛 기록이 없는 계정으로 GameScene에 들어가면 룰렛 버튼 `RedDot`이 켜져 있는지 본다
- [ ] (AC-P2) 남은 횟수 1에서 돌리고 팝업을 닫으면 `RedDot`이 꺼지는지 본다
- [ ] (AC-P3) 3번 다 써 꺼진 상태에서 기기 날짜를 다음 날로 바꾸고 Game 창을 다시 클릭하면 `RedDot`이 켜지는지 본다
- [ ] (AC-P4) 남은 횟수 2에서 1번 돌리고 닫으면 `RedDot`이 켜진 채이고 `1/3`인지 본다
