# 이슈 6. 게임 진입 시 자동 열기

- 기준: [issues.md](issues.md) 이슈 6, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: 없음
- 이슈 1~5에서 승인된 타입은 다시 정하지 않고, 이번 이슈에서 더하는 것만 정한다.

## 시그니처

이 이슈는 EditMode 완료 조건이 없다(ADR-10). 새 타입도 새 필드도 없다. 이슈 5에서 만든 `UI_AttendanceButton.Start()`에 한 단계만 더한다. 매니저와 팝업은 고치지 않는다(`AttendanceManager.CanClaim()`, `UI_AttendancePopup.Open()`을 그대로 쓴다).

```csharp
// Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs (변경분)
public class UI_AttendanceButton : MonoBehaviour
{
    private void Start();   // 변경: 마지막에 AttendanceManager.Instance.CanClaim()이 true이면 _popup.Open() 호출
}
```

### 이슈 문장과 씬 구조가 맞지 않아 바꾼 곳

이슈 6은 「`UI_AttendancePopup`이 시작할 때 매니저에 묻고 연다」고 적었다. 그러나 `Assets/00_Scene/GameScene.unity`에서 `UI_AttendancePopup` 프리팹 인스턴스는 `m_IsActive: 0`(루트 오브젝트가 꺼짐)으로 저장돼 있다. 꺼진 오브젝트의 `Awake`/`Start`/`OnEnable`은 켜지기 전까지 불리지 않으므로, 팝업 자신의 시작 코드는 자동 열기를 일으킬 수 없다(켜는 쪽이 `Open()`을 부를 때만 처음 실행된다).

그래서 항상 켜져 있는 `UI_AttendanceButton`(HUD 아래, 씬에서 켜짐)의 `Start`에서 연다.

- `Start`는 모든 `Awake`가 끝난 뒤 불려 `AttendanceManager.Instance`가 준비돼 있다.
- 같은 `Start`가 이미 첫 구독과 `Refresh()`(RedDot 그리기)를 하므로, 그 바로 뒤에 한 줄을 더하면 된다.
- 팝업 프리팹과 씬은 고치지 않는다.

### 「그 접속 동안 다시 저절로 열리지 않는다」를 지키는 방법

별도 플래그를 두지 않는다. 자동 열기를 `Start`에 넣으면 구조가 저절로 지킨다.

- `Start`는 컴포넌트 수명에 한 번만 불린다. 팝업을 받지 않고 닫아도, 팝업이나 HUD가 다시 켜져도(`OnEnable`만 다시 불림) 다시 열리지 않는다. `OnEnable`에는 열기를 넣지 않는다.
- 씬이 다시 로드되는 경우: `AttendanceManager`는 GameScene에 있고 `DontDestroyOnLoad`가 아니라서 씬과 함께 새로 만들어지며, GameScene은 로그인(`UI_Login`)을 거쳐서만 로드된다(`UI_Login`의 `LoadSceneAsync`). 즉 GameScene이 다시 로드되는 것은 새 로그인, 곧 새 접속이므로 다시 자동으로 여는 것이 ADR-4에 맞다. static 플래그는 Editor의 Domain Reload 끔 설정에서 값이 남는 문제만 만들어 두지 않는다.
- HUD 출석 버튼은 `Open()`을 직접 부르므로 자동 열기와 무관하게 언제나 열린다(이슈 1).

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `Start()` | 오늘 이미 받음 | 팝업을 열지 않음, `RedDot`만 그림 |
| `Start()` | 오늘 받지 않음 | `_popup.Open()`, 오늘 칸 `Highlight`가 켜짐 |
| `Start()` | 받지 않고 닫은 뒤 | 다시 부르지 않으므로 다시 열리지 않음, `RedDot`은 이슈 5의 `OnClosed` 구독으로 켜진 채 |

한계: 로그인한 이메일이 없어 `AttendanceManager`가 LoginScene으로 돌려보내는 경우(`OnAwake`)에도 그 프레임의 `Start`가 `CanClaim()`을 물어 팝업을 한 번 열 수 있다. 곧바로 씬이 바뀌므로 화면에 남지 않고 저장도 일어나지 않는다. 이 이슈에서는 따로 막지 않는다.

EditMode로 테스트할 타입은 없다. 모두 Play로 확인한다.

## 테스트 시나리오

없음(EditMode 완료 조건 없음)

## Play로 확인

issues.md 이슈 6의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] AC-1 Given 오늘 받지 않은 계정, When 로그인해 GameScene에 들어오면, Then 출석 팝업이 저절로 열리고 오늘 칸이 강조돼 있다.
- [ ] AC-2 Given 오늘 이미 받은 계정, When 로그인해 GameScene에 들어오면, Then 팝업이 열리지 않는다.
- [ ] AC-3 Given 저절로 열린 팝업을 받지 않고 닫은 상태, When 같은 접속에서 게임을 계속하면, Then 팝업이 다시 저절로 열리지 않고 `RedDot`은 켜진 채다.
- [ ] AC-4 Given 저절로 열린 팝업을 받지 않고 닫은 상태, When HUD 출석 버튼을 누르면, Then 팝업이 열리고 받을 수 있다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 받을 수 있으면 진입 때 저절로 열리고 오늘 칸 강조 | Play | 「Play로 확인」 |
| AC-2 이미 받았으면 열리지 않음 | Play | 「Play로 확인」 |
| AC-3 닫은 뒤 다시 저절로 열리지 않고 RedDot 켜짐 | Play | 「Play로 확인」 |
| AC-4 닫은 뒤 HUD 버튼으로 열고 받을 수 있음 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 0, Play 4 |
| 시나리오 | OK | 시그니처만. 팝업이 씬에서 꺼진 채 시작해 UI_AttendanceButton.Start에서 열기로 정함 |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | EditMode 조건 없음 |
| 화면 코드 | OK | UI_AttendanceButton.Start 끝에 받을 수 있으면 팝업 열기(6줄) |
| 검증 | OK | Play 4/4 코드 있음 |
| Refactor | OK | 고칠 것 없음, 테스트 83 그대로 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

- 없음(이슈 5의 `_redDot` 연결이 되어 있어야 함)

### Play로 확인

- [ ] (AC-1) 오늘 받지 않은 계정으로 로그인해 들어오면 팝업이 저절로 열리고 오늘 칸이 강조돼 있는지 본다
- [ ] (AC-2) 오늘 이미 받은 계정으로 들어오면 팝업이 열리지 않는지 본다
- [ ] (AC-3) 저절로 열린 팝업을 받지 않고 닫은 뒤 게임을 계속해도 다시 열리지 않고 RedDot이 켜진 채인지 본다
- [ ] (AC-4) 그 뒤 HUD 출석 버튼을 누르면 팝업이 열리고 받을 수 있는지 본다
