# 이슈 1. 룰렛 버튼을 누르면 휠 6칸에 보상이 보인다

- 기준: [issues.md](issues.md) 이슈 1, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: `Assets/01_Script/Tests/Editor/Roulette/RouletteSpecTableTests.cs`

## 시그니처

PRD ADR-11 파일 표를 따른다. 이 이슈에 필요한 타입만 정했다. PRD와 다르게 정한 것은 없고, PRD에 없는 새 이름도 없다.

```csharp
// Assets/01_Script/Outgame/Roulette/4.Domain/RouletteSlot.cs
[Serializable]
public class RouletteSlot
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;
    [SerializeField] private int _weight;

    public CurrencyType CurrencyType { get; }
    public double Amount { get; }
    public int Weight { get; }
}

// Assets/01_Script/Outgame/Roulette/4.Domain/RouletteSpecTableSO.cs
[CreateAssetMenu(fileName = "RouletteSpecTable", menuName = "CapybaraClicker/Roulette Spec Table")]
public class RouletteSpecTableSO : ScriptableObject
{
    public const int SlotCount = 6;

    [SerializeField] private int _dailySpinCount = 3;
    [SerializeField] private List<RouletteSlot> _slots;

    public int DailySpinCount { get; }
    public IReadOnlyList<RouletteSlot> Slots { get; }
    public bool TryValidate(out string error);
}

// Assets/01_Script/Outgame/Roulette/3.Manager/RouletteManager.cs (Play로 확인)
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteSpecTableSO _specTable;

    public IReadOnlyList<RouletteSlot> Slots { get; }
    public int DailySpinCount { get; }
    protected override void OnAwake();
}

// Assets/01_Script/UI/Roulette/UI_RouletteButton.cs (Play로 확인)
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;
}

// Assets/01_Script/UI/Roulette/UI_RoulettePopup.cs (Play로 확인)
public class UI_RoulettePopup : MonoBehaviour
{
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    // 프리팹 자식(Amount0~5, GemIcon0~5, 닫기 버튼) 필드는 프리팹 이름 그대로 연결
    public void Open();
    public void Close();
}
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `TryValidate` | 줄 수가 6이 아님 | `false`, 오류 문구에 그 줄 수 |
| `TryValidate` | 하루 횟수 0 이하 | `false`, 오류 문구에 그 값 |
| `TryValidate` | 빈 줄 | `false`, 오류 문구에 0부터 센 칸 번호(`N번 칸`) |
| `TryValidate` | 재화가 골드·젬이 아님 | `false`, 오류 문구에 그 재화 값 |
| `TryValidate` | 개수가 0 이하, 무한대, NaN | `false`, 오류 문구에 그 개수 값 |
| `TryValidate` | 가중치가 0 이하 | `false`, 오류 문구에 그 가중치 값 |
| `TryValidate` | 통과 | `true`, `error`는 `null` |
| `RouletteManager.OnAwake` | 표가 없거나 검사 실패 | `InvalidOperationException` (Play로 확인) |

EditMode 대상은 `RouletteSlot`, `RouletteSpecTableSO`뿐이다. 나머지는 Play로 확인한다(ADR-12).

## 테스트 시나리오

### RouletteSpecTableSO.TryValidate
- [x] [정상] RouletteSpecTableSO.TryValidate — 하루 횟수 3, 6칸(모두 젬, 개수 1/2/3/5/10/30, 가중치 40/25/15/10/7/3)이면 true를 돌려준다 (AC-1)
- [x] [정상] RouletteSpecTableSO.TryValidate — 위 표를 통과하면 error는 null이다 (AC-1)
- [x] [정상] RouletteSpecTableSO.TryValidate — 0번 칸만 골드 100인 6칸 표이면 true를 돌려준다 (AC-8)
- [x] [경계] RouletteSpecTableSO.TryValidate — 줄 수가 5이면 false를 돌려주고 error에 "5"가 들어간다 (AC-2)
- [x] [경계] RouletteSpecTableSO.TryValidate — 줄 수가 7이면 false를 돌려주고 error에 "7"이 들어간다 (AC-2)
- [x] [경계] RouletteSpecTableSO.TryValidate — 하루 횟수 0이면 false를 돌려주고 error에 "0"이 들어간다 (AC-3)
- [x] [경계] RouletteSpecTableSO.TryValidate — 한 칸의 개수가 0이면 false를 돌려주고 error에 "0"이 들어간다 (AC-6)
- [x] [경계] RouletteSpecTableSO.TryValidate — 한 칸의 가중치가 0이면 false를 돌려주고 error에 "0"이 들어간다 (AC-7)
- [x] [예외] RouletteSpecTableSO.TryValidate — 하루 횟수 -1이면 false를 돌려주고 error에 "-1"이 들어간다 (AC-3)
- [x] [예외] RouletteSpecTableSO.TryValidate — 2번 칸이 빈 줄이면 false를 돌려주고 error에 "2번 칸"이 들어간다 (AC-4)
- [x] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 재화가 99이면 false를 돌려주고 error에 "99"가 들어간다 (AC-5)
- [x] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 개수가 -1이면 false를 돌려주고 error에 "-1"이 들어간다 (AC-6)
- [x] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 개수가 무한대이면 false를 돌려주고 error에 무한대 값 문구가 들어간다 (AC-6)
- [x] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 개수가 NaN이면 false를 돌려주고 error에 "NaN"이 들어간다 (AC-6)
- [x] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 가중치가 -1이면 false를 돌려주고 error에 "-1"이 들어간다 (AC-7)
- [x] [경계] RouletteSpecTableSO.TryValidate — 1번 칸의 개수가 0이면 false를 돌려주고 error에 "1번 칸"이 들어간다 (AC-6) (검증 뒤 추가) (이미 동작)
- [x] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 개수가 음의 무한대이면 false를 돌려주고 error에 double.NegativeInfinity 값 문구가 들어간다 (AC-6) (검증 뒤 추가) (이미 동작)
- [x] [경계] RouletteSpecTableSO.TryValidate — 0번 칸이 빈 줄이면 false를 돌려주고 error에 "0번 칸"이 들어간다 (AC-4) (검증 뒤 추가) (이미 동작)
- [x] [경계] RouletteSpecTableSO.TryValidate — 5번 칸이 빈 줄이면 false를 돌려주고 error에 "5번 칸"이 들어간다 (AC-4) (검증 뒤 추가) (이미 동작)
- [x] [경계] RouletteSpecTableSO.TryValidate — _slots가 null이면 false를 돌려준다 (AC-2) (검증 뒤 추가) (이미 동작)
- [x] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 재화가 -1이면 false를 돌려주고 error에 "-1"이 들어간다 (AC-5) (검증 뒤 추가) (이미 동작)
- [x] [예외] RouletteSpecTableSO.TryValidate — 3번 칸의 가중치가 0이면 false를 돌려주고 error에 "3번 칸"이 들어간다 (AC-7) (검증 뒤 추가) (이미 동작)
- [x] [경계] RouletteSpecTableSO.TryValidate — 1번 칸의 개수가 0이면 false를 돌려주고 error에 "개수가 0이다"가 들어간다 (AC-6) (2차 검증 뒤 추가) (이미 동작)

### RouletteSpecTableSO 읽기
- [x] [정상] RouletteSpecTableSO.DailySpinCount — 하루 횟수를 3으로 넣으면 3이다
- [x] [정상] RouletteSpecTableSO.Slots — 6칸을 넣으면 Count가 6이다

### RouletteSlot
- [x] [정상] RouletteSlot.CurrencyType — 젬으로 넣으면 Gem이다
- [x] [정상] RouletteSlot.Amount — 5로 넣으면 5이다
- [x] [정상] RouletteSlot.Weight — 40으로 넣으면 40이다

시나리오 수: 정상 8, 경계 5, 예외 7 (합계 20).

## Play로 확인

issues.md 이슈 1의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] Given GameScene에 막 들어온 상태, When HUD를 보면, Then 상단 오른쪽에 룰렛 버튼이 있고 팝업은 닫혀 있다.
- [ ] Given 팝업이 닫힌 상태, When 룰렛 버튼을 누르면, Then 팝업이 열리고 휠 6칸에 1, 2, 3, 5, 10, 30과 젬 아이콘이 보인다.
- [ ] Given `RouletteSpecTable.asset`에서 0번 칸을 골드 100으로 바꾼 상태, When 팝업을 열면, Then 0번 칸에 100과 골드 아이콘이 보인다.
- [ ] Given 팝업이 열린 상태, When 닫기 버튼을 누르면, Then 팝업이 닫힌다.
- [ ] Given 표의 줄 수를 5로 바꾼 상태, When Play를 누르면, Then Console에 줄 수가 틀렸다는 `InvalidOperationException`이 뜬다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 맞는 표 통과 | EditMode | TryValidate 정상 2개 |
| AC-2 줄 수 5·7 실패 | EditMode | TryValidate 경계 2개 |
| AC-3 하루 횟수 0·-1 실패 | EditMode | TryValidate 경계 1개, 예외 1개 |
| AC-4 빈 줄 실패 | EditMode | TryValidate 예외 |
| AC-5 재화 99 실패 | EditMode | TryValidate 예외 |
| AC-6 개수 0·-1·무한대·NaN 실패 | EditMode | TryValidate 경계 1개, 예외 3개 |
| AC-7 가중치 0·-1 실패 | EditMode | TryValidate 경계 1개, 예외 1개 |
| AC-8 골드 칸 통과 | EditMode | TryValidate 정상 |
| Play 5개 | Play | 「Play로 확인」 |

- 6단계에서 더한 시나리오: 없음. 「이슈에 없던 시나리오」는 `error`가 `null`인지, `RouletteSlot`·`DailySpinCount`·`Slots` 읽기 5개다. 표를 만드는 데 쓰는 읽기 프로퍼티가 맞는지 확인하는 용도다.
- 이미 동작하는 시나리오: 없음. `Assets/01_Script/Outgame/Roulette` 폴더가 아직 없다.

## 자율 루프 STOP (1차, 시나리오 7개를 더해 Red부터 다시 함)

- 단계: 완료 조건 검증
- 이유: 완료 조건이 충족되지 않는다. AC-6(개수 0·-1·무한대·NaN이면 실패하고 문구에 그 개수 값이 들어간다)이 partial이다. 개수 0 테스트가 error에 "0"만 찾는데, 구현의 고정 문구 "0보다 큰 유한한 수여야 한다"에 늘 "0"이 들어 있어 개수 값이 문구에 없어도 통과한다.
- 제안 시나리오(검증 에이전트):
  - [ ] [경계] RouletteSpecTableSO.TryValidate — 1번 칸의 개수가 0이면 false를 돌려주고 error에 "1번 칸"과 개수 값 문구가 함께 들어 있다 (AC-6)
  - [ ] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 개수가 음의 무한대이면 false를 돌려주고 error에 그 값이 들어 있다 (AC-6)
  - [ ] [경계] RouletteSpecTableSO.TryValidate — 0번 칸이 빈 줄이면 error에 "0번 칸"이 들어 있다 (AC-4)
  - [ ] [경계] RouletteSpecTableSO.TryValidate — 5번 칸이 빈 줄이면 error에 "5번 칸"이 들어 있다 (AC-4)
  - [ ] [경계] RouletteSpecTableSO.TryValidate — _slots가 null이면 false를 돌려준다 (AC-2)
  - [ ] [예외] RouletteSpecTableSO.TryValidate — 한 칸의 재화가 -1이면 error에 "-1"이 들어 있다 (AC-5)
  - [ ] [예외] RouletteSpecTableSO.TryValidate — 3번 칸의 가중치가 0이면 error에 "3번 칸"이 들어 있다 (AC-7)
- 마지막 JSON: 검증 단계 JSON의 AC-6 `"verdict": "partial"`. 나머지 EditMode 7개는 met, Play 5개는 code_present
- 남은 변경: 커밋하지 않음. git status 목록
  - `M Assets/00_Scene/GameScene.unity`(이 루프가 고치지 않음. Editor가 저장했거나 사람이 바꾼 것)
  - `?? Assets/01_Script/Outgame/Roulette/`(.meta), `?? Assets/01_Script/UI/Roulette/`(.meta), `?? Assets/01_Script/Tests/Editor/Roulette/`(.meta)
  - `?? docs/features/roulette/issue-1.md`

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | 먼저 남은 변경을 af225ee로 커밋함 |
| 시나리오 | OK | 정상 8, 경계 5, 예외 7. 1차 검증 뒤 7개, 2차 검증 뒤 1개를 더함 |
| Red | OK | 1차: 새 테스트 20개 모두 실패(구현 없음). 2·3차: 더한 8개 모두 처음부터 통과(이미 동작) |
| Green | OK | 1번째 시도, 실패 20 → 0 |
| 화면 코드 | OK | RouletteManager, UI_RouletteButton, UI_RoulettePopup 구현, public 시그니처 추가 0 |
| 검증 | OK | 3차에 EditMode 8/8 충족, Play 5개 코드 있음(1·2차는 AC-6 partial로 멈춤) |
| Refactor | OK | 고칠 것 없음, 테스트 168 → 168 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. `Assets/07_Data`에서 Create > CapybaraClicker > Roulette Spec Table로 `RouletteSpecTable.asset`을 만든다
2. Daily Spin Count 3, Slots 6칸: 모두 Gem, Amount 1/2/3/5/10/30, Weight 40/25/15/10/7/3
3. GameScene `--- Manager ---` 아래에 빈 오브젝트 `RouletteManager`를 만들고 `RouletteManager` 컴포넌트를 붙여 `_specTable`에 표를 넣는다
4. `UI_RoulettePopup` 프리팹에 `UI_RoulettePopup` 컴포넌트를 붙이고 `_gemIcons`에 `GemIcon0~5`, `_amountTexts`에 `Amount0~5`를 순서대로 6개씩 넣는다
5. 같은 컴포넌트의 `_closeButton`에 `CloseButton`, `_goldIcon`·`_gemIcon`에 출석 팝업과 같은 골드·젬 스프라이트를 넣는다
6. `UI_RouletteButton` 프리팹 루트에 Button이 없으면 붙이고, `UI_RouletteButton` 컴포넌트의 `_button`에 넣는다
7. GameScene HUD 상단 오른쪽에 `UI_RouletteButton`을 놓는다
8. GameScene `--- UI ---` 아래(HUD 캔버스 안)에 `UI_RoulettePopup`을 놓고 꺼 둔다
9. 씬의 `UI_RouletteButton` 컴포넌트 `_popup`에 씬의 `UI_RoulettePopup`을 넣는다

### Play로 확인

- [ ] (AC-9) GameScene에 들어와 HUD 상단 오른쪽에 룰렛 버튼이 보이고 팝업이 닫혀 있는지 본다
- [ ] (AC-10) 룰렛 버튼을 누르면 휠 6칸에 1, 2, 3, 5, 10, 30과 젬 아이콘이 보이는지 본다
- [ ] (AC-11) 표의 0번 칸을 골드 100으로 바꾸고 팝업을 열어 100과 골드 아이콘이 보이는지 본다
- [ ] (AC-12) 팝업을 연 뒤 닫기 버튼을 누르면 닫히는지 본다
- [ ] (AC-13) 표의 줄 수를 5로 바꾸고 Play를 누르면 Console에 줄 수 5가 든 InvalidOperationException이 뜨는지 본다
