# 이슈 1. 출석 팝업 열기와 7일 보상 표시

- 기준: [issues.md](issues.md) 이슈 1, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`

## 시그니처

### EditMode 테스트 대상

```csharp
// Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs
// 출석 보상 표 한 줄의 기획 값, Inspector에서 넣고 코드에서는 읽기만 함
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType { get; }
    public double Amount { get; }
}
```

```csharp
// Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards { get; }
    public bool TryValidate(out string error);
}
```

### Play로만 확인하는 대상

```csharp
// Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    public IReadOnlyList<AttendanceReward> Rewards { get; }
    protected override void OnAwake();
}
```

```csharp
// Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Image[] _coinImages;            // Slot1~7/Coin
    [SerializeField] private TextMeshProUGUI[] _amountTexts; // Slot1~7/Amount
    [SerializeField] private GameObject[] _checks;           // Slot1~7/Check
    [SerializeField] private GameObject[] _highlights;       // Slot1~7/Highlight
    [SerializeField] private GameObject _confetti;
    [SerializeField] private GameObject _fxGlow;             // Slot7/FxGlow
    [SerializeField] private GameObject _fxRays;             // Slot7/FxRays
    [SerializeField] private Sprite _goldIcon;               // UI_ic_gold
    [SerializeField] private Sprite _gemIcon;                // UI_ic_gem
    [SerializeField] private Button _closeButton;

    public void Open();
    public void Close();
}
```

```csharp
// Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;                 // HUD AttendanceButton
    [SerializeField] private UI_AttendancePopup _popup;
}
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `TryValidate(out error)` | 줄이 7개가 아님(6줄, 8줄, 0줄) | `false`. `error`에 「줄 수」와 실제 줄 수 |
| `TryValidate(out error)` | 어떤 줄이 `null` | `false`. `error`에 그 줄의 일째 |
| `TryValidate(out error)` | 어떤 줄의 재화가 골드나 젬이 아님(`CurrencyType.Count`) | `false`. `error`에 그 줄의 일째 |
| `TryValidate(out error)` | 어떤 줄의 금액이 0 이하, `NaN`, 무한대 | `false`. `error`에 그 줄의 일째 |
| `TryValidate(out error)` | 모두 맞음 | `true`. `error`는 `null` |
| `AttendanceManager.OnAwake` | `_rewardTable`이 연결되지 않음 | `InvalidOperationException` |
| `AttendanceManager.OnAwake` | `TryValidate`가 `false` | `InvalidOperationException`. 메시지는 `error` |
| `AttendanceManager.OnAwake` | 로그인한 이메일이 없음 | 경고를 남기고 LoginScene을 엶(UpgradeManager와 같음) |

## 테스트 시나리오

「일째」는 1부터 센다. 「맞는 표」는 100 골드 / 100 골드 / 젬 5 / 100 골드 / 100 골드 / 젬 5 / 젬 5의 7줄이다.

### AttendanceReward
- [x] [정상] AttendanceReward.CurrencyType — 재화를 젬으로 넣은 줄이면 CurrencyType은 Gem이다
- [x] [정상] AttendanceReward.Amount — 금액을 5로 넣은 줄이면 Amount는 5이다

### AttendanceRewardTableSO
- [x] [정상] AttendanceRewardTableSO.TryValidate — 맞는 표이면 true를 돌려준다 (AC-1)
- [x] [정상] AttendanceRewardTableSO.TryValidate — 맞는 표이면 error는 null이다 (AC-1)
- [x] [정상] AttendanceRewardTableSO.Rewards — 맞는 표이면 Rewards의 3번째 줄은 젬 5이다
- [x] [경계] AttendanceRewardTableSO.TryValidate — 맞는 표에서 줄 하나를 뺀 6줄이면 false를 돌려준다 (AC-2)
- [x] [경계] AttendanceRewardTableSO.TryValidate — 6줄이면 error에 「줄 수」와 6이 들어 있다 (AC-2)
- [x] [경계] AttendanceRewardTableSO.TryValidate — 맞는 표에 100 골드 줄을 더한 8줄이면 false를 돌려준다 (AC-3)
- [x] [경계] AttendanceRewardTableSO.TryValidate — 8줄이면 error에 「줄 수」와 8이 들어 있다 (AC-3)
- [x] [경계] AttendanceRewardTableSO.TryValidate — 0줄이면 false를 돌려준다
- [x] [경계] AttendanceRewardTableSO.TryValidate — 3일째 금액이 0이면 false를 돌려준다 (AC-4)
- [x] [경계] AttendanceRewardTableSO.TryValidate — 3일째 금액이 0이면 error에 「3일째」가 들어 있다 (AC-4)
- [x] [경계] AttendanceRewardTableSO.TryValidate — 모든 줄 금액이 0.01이면 true를 돌려준다
- [x] [예외] AttendanceRewardTableSO.TryValidate — 5일째 금액이 -100이면 false를 돌려준다 (AC-4)
- [x] [예외] AttendanceRewardTableSO.TryValidate — 5일째 금액이 NaN이면 false를 돌려준다
- [x] [예외] AttendanceRewardTableSO.TryValidate — 5일째 금액이 무한대이면 false를 돌려준다
- [x] [예외] AttendanceRewardTableSO.TryValidate — 2일째 재화가 CurrencyType.Count이면 false를 돌려준다
- [x] [예외] AttendanceRewardTableSO.TryValidate — 2일째 재화가 CurrencyType.Count이면 error에 「2일째」가 들어 있다
- [x] [예외] AttendanceRewardTableSO.TryValidate — 4일째 줄이 null이면 false를 돌려준다

### AttendanceRewardTableSO — ac-verifier 검증 뒤 더함
- [x] [예외] AttendanceRewardTableSO.TryValidate — 4일째 줄이 null이면 error에 「4일째」가 들어 있다 (AC-4, AC-9)
- [x] [예외] AttendanceRewardTableSO.TryValidate — 5일째 금액이 -100이면 error에 「5일째」가 들어 있다 (AC-4)
- [x] [예외] AttendanceRewardTableSO.TryValidate — 5일째 금액이 NaN이면 error에 「5일째」가 들어 있다 (AC-4)
- [x] [예외] AttendanceRewardTableSO.TryValidate — 5일째 금액이 무한대이면 error에 「5일째」가 들어 있다 (AC-4)
- [x] [경계] AttendanceRewardTableSO.TryValidate — 2일째 금액이 0이고 5일째 금액이 -1이면 error에 「2일째」가 들어 있다 (AC-4)
- [x] [예외] AttendanceRewardTableSO.TryValidate — 2일째 재화가 CurrencyType 범위 밖 값 99이면 false를 돌려준다 (AC-1)
- [x] [경계] AttendanceRewardTableSO.TryValidate — 6줄, 3일째 금액 0, 2일째 재화 Count, 4일째 null 가운데 어느 경우든 실패하면 error는 비어 있지 않다 (AC-2, AC-3, AC-4)

## Play로 확인

issues.md 이슈 1의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] Given 로그인해 GameScene에 들어온 상태, When HUD 출석 버튼을 누르면, Then 출석 팝업이 열린다. (AC-5)
- [ ] Given 열린 출석 팝업, When 칸을 보면, Then 1~7일째 칸의 아이콘과 금액이 보상 표와 같다(3, 6, 7일째는 젬 아이콘). (AC-6)
- [ ] Given 프리팹의 연출과 예시 상태가 켜진 채 저장돼 있음, When 팝업이 처음 열리면, Then `Confetti`, `FxGlow`, `FxRays`, 모든 칸의 `Check`와 `Highlight`가 꺼져 있다. (AC-7)
- [ ] Given 열린 출석 팝업, When `CloseButton`을 누르면, Then 팝업이 닫힌다. (AC-8)
- [ ] Given 보상 표를 6줄로 바꾼 상태, When GameScene을 열면, Then Console에 무엇이 틀렸는지 적힌 예외가 나온다. (AC-9)

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 7줄, 골드나 젬, 금액 0 초과면 통과 | EditMode | TryValidate 정상 2개, 예외 1개(범위 밖 재화) |
| AC-2 6줄이면 실패, 줄 수를 알림 | EditMode | TryValidate 경계 3개 |
| AC-3 8줄이면 실패, 줄 수를 알림 | EditMode | TryValidate 경계 2개 |
| AC-4 금액 0 이하 줄이면 실패, 그 줄을 알림 | EditMode | TryValidate 경계 4개, 예외 5개 |
| AC-5 버튼으로 팝업 열기 | Play | 「Play로 확인」 |
| AC-6 7칸 아이콘과 금액 | Play | 「Play로 확인」 |
| AC-7 시작할 때 연출과 예시 상태 끄기 | Play | 「Play로 확인」 |
| AC-8 CloseButton으로 닫기 | Play | 「Play로 확인」 |
| AC-9 표가 틀리면 GameScene 시작 때 예외 | Play | 「Play로 확인」 |
