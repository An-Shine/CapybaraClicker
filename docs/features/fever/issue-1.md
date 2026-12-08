# 이슈 1. 손으로 누르면 피버 게이지가 찬다

- 기준: [issues.md](issues.md) 이슈 1, [prd.md](prd.md) ADR-3, ADR-10, ADR-11
- 상태: REFACTOR 완료
- 테스트 파일:
  - `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (`Fever`)
  - `Assets/01_Script/Tests/Editor/Fever/FeverSpecTableTests.cs` (`FeverSpecTableSO.TryValidate`)

## 시그니처

이슈 1에 필요한 멤버만 정한다. `DamageMultiplier`, `Tick`, `RemainingRatio`는 이슈 2·3에서 더한다. `IsActive`는 이슈 1 완료 조건("피버가 아니다")에 필요해 넣되, 이슈 1에서는 항상 `false`다.

```csharp
// Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs
public interface IReadOnlyFever
{
    int Charge { get; }
    float ChargeRatio { get; }
    bool IsActive { get; }
}

// Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs
public class Fever : IReadOnlyFever
{
    public Fever(int clicksToFever, float duration, float damageMultiplier);
    public int Charge { get; }
    public float ChargeRatio { get; }   // Charge / clicksToFever
    public bool IsActive { get; }
    public bool AddClick();
}

// Assets/01_Script/Outgame/Fever/4.Domain/FeverSpecTableSO.cs
public class FeverSpecTableSO : ScriptableObject
{
    // [SerializeField] private int _clicksToFever; [SerializeField] private float _duration; [SerializeField] private float _damageMultiplier;
    public int ClicksToFever { get; }
    public float Duration { get; }
    public float DamageMultiplier { get; }
    public bool TryValidate(out string error);
}
```

Play로만 확인: `FeverManager`, `FeverFeedback`, `UI_FeverGauge` (이슈 1에서는 시그니처를 EditMode로 정하지 않는다. `FeverManager.AddClick()`, `OnFeverChanged(IReadOnlyFever)`는 Green 때 PRD ADR-11대로 만든다).

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `Fever(...)` | `clicksToFever`가 0 이하 | `ArgumentOutOfRangeException` |
| `Fever(...)` | `duration`이 0 이하, 무한대, NaN | `ArgumentOutOfRangeException` |
| `Fever(...)` | `damageMultiplier`가 1 이하, 무한대, NaN | `ArgumentOutOfRangeException` |
| `Fever.AddClick()` | 이미 `Charge`가 `clicksToFever`(꽉 참) | `false`, `Charge` 그대로, 피버는 켜지지 않음(이슈 2에서 바뀜) |
| `TryValidate(out error)` | 클릭 수 0 이하 | `false`, `error`에 클릭 수 값 포함 |
| `TryValidate(out error)` | 피버 시간 0 이하, 무한대, NaN | `false`, `error`에 피버 시간 값 포함 |
| `TryValidate(out error)` | 배율 1 이하, 무한대, NaN | `false`, `error`에 배율 값 포함 |
| `TryValidate(out error)` | 통과 | `true`, `error`는 `null` |

## 테스트 시나리오

### FeverSpecTableSO.TryValidate
- [x] [정상] `TryValidate` — 클릭 수 30, 피버 시간 10, 배율 2이면 `true`를 돌려준다 (AC-1)
- [x] [경계] `TryValidate` — 클릭 수 1, 피버 시간 10, 배율 2이면 `true`다 (AC-1)
- [x] [경계] `TryValidate` — 피버 시간 0.01이면 `true`다 (AC-3)
- [x] [경계] `TryValidate` — 배율 1.01이면 `true`다 (AC-4)
- [x] [예외] `TryValidate` — 클릭 수 0이면 `false`, `error`에 "0"이 들어 있다 (AC-2)
- [x] [예외] `TryValidate` — 클릭 수 -1이면 `false`, `error`에 "-1"이 들어 있다 (AC-2)
- [x] [예외] `TryValidate` — 피버 시간 0이면 `false`, `error`에 "0"이 들어 있다 (AC-3)
- [x] [예외] `TryValidate` — 피버 시간 -1이면 `false`, `error`에 "-1"이 들어 있다 (AC-3)
- [x] [예외] `TryValidate` — 피버 시간 무한대이면 `false`, `error`에 피버 시간 값이 들어 있다 (AC-3)
- [x] [예외] `TryValidate` — 피버 시간 NaN이면 `false`, `error`에 피버 시간 값이 들어 있다 (AC-3)
- [x] [예외] `TryValidate` — 배율 1이면 `false`, `error`에 "1"이 들어 있다 (AC-4)
- [x] [예외] `TryValidate` — 배율 0.5이면 `false`, `error`에 "0.5"가 들어 있다 (AC-4)
- [x] [예외] `TryValidate` — 배율 무한대이면 `false`, `error`에 배율 값이 들어 있다 (AC-4)
- [x] [예외] `TryValidate` — 배율 NaN이면 `false`, `error`에 배율 값이 들어 있다 (AC-4)

### Fever
- [x] [정상] `Fever.Charge` — 클릭 수 30으로 새로 만들면 0이다 (AC-6)
- [x] [정상] `Fever.ChargeRatio` — 클릭 수 30으로 새로 만들면 0이다 (AC-6)
- [x] [정상] `Fever.IsActive` — 클릭 수 30으로 새로 만들면 `false`다 (AC-6)
- [x] [정상] `Fever.AddClick` — 0칸에서 한 번 부르면 `true`를 돌려준다 (AC-7)
- [x] [정상] `Fever.Charge` — 0칸에서 `AddClick`을 한 번 부르면 1이다 (AC-7)
- [x] [정상] `Fever.ChargeRatio` — 클릭 수 30, 14칸에서 `AddClick`을 한 번 부르면 0.5다 (AC-8)
- [x] [경계] `Fever` 생성자 — 클릭 수 1, 피버 시간 10, 배율 2이면 예외 없이 만들어진다 (AC-5)
- [x] [경계] `Fever.Charge`, `Fever.ChargeRatio`, `Fever.IsActive` — 클릭 수 30, 29칸에서 `AddClick`을 부르면 `Charge` 30, `ChargeRatio` 1, `IsActive` `false`다 (AC-8)
- [x] [경계] `Fever.AddClick` — 30칸(꽉 참)에서 부르면 `false`를 돌려준다
- [x] [예외] `Fever.Charge` — 30칸에서 `AddClick`을 부른 뒤에도 `Charge`는 30이고 `IsActive`는 `false`다
- [x] [예외] `Fever` 생성자 — 클릭 수 0이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 클릭 수 -1이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 피버 시간 0이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 피버 시간 -1이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 피버 시간 무한대이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 피버 시간 NaN이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 배율 1이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 배율 0.5이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 배율 무한대이면 `ArgumentOutOfRangeException`이 난다 (AC-5)
- [x] [예외] `Fever` 생성자 — 배율 NaN이면 `ArgumentOutOfRangeException`이 난다 (AC-5)

## Play로 확인

issues.md 이슈 1의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] (AC-9) Given GameScene에 막 들어온 상태, When 화면을 보면, Then 피버 게이지는 0%이고 `Banner`는 꺼져 있다.
- [ ] (AC-10) Given 0%인 게이지, When 카피바라를 손으로 3번 누르면, Then 게이지가 3칸 차고 `Percent`가 `10%`가 된다.
- [ ] (AC-11) Given 손으로 누르지 않는 상태, When 오리가 자동 공격을 여러 번 하면, Then 게이지와 `Percent`는 그대로다.
- [ ] (AC-12) Given `FeverSpecTable.asset`의 클릭 수를 0으로 바꾼 상태, When GameScene에 들어오면, Then Console에 클릭 수 값이 담긴 `InvalidOperationException`이 뜬다. 확인 뒤 30으로 되돌린다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 표 30, 10, 2 검사 통과 | EditMode | `TryValidate` 정상, 경계 |
| AC-2 클릭 수 0, -1 실패와 문구 | EditMode | `TryValidate` 예외 |
| AC-3 피버 시간 0, -1, 무한대, NaN | EditMode | `TryValidate` 예외, 경계 |
| AC-4 배율 1, 0.5, 무한대, NaN | EditMode | `TryValidate` 예외, 경계 |
| AC-5 `Fever` 생성자가 막는 값 | EditMode | `Fever` 생성자 예외, 경계 |
| AC-6 새 `Fever`는 0칸, 0, 피버 아님 | EditMode | `Fever` 정상 3줄 |
| AC-7 `AddClick` true, `Charge` 1 | EditMode | `Fever.AddClick`, `Fever.Charge` 정상 |
| AC-8 14칸에서 `ChargeRatio` 0.5 | EditMode | `Fever.ChargeRatio` 정상, 경계 |
| AC-9 시작 0%, `Banner` 꺼짐 | Play | 「Play로 확인」 |
| AC-10 손 3번에 `10%` | Play | 「Play로 확인」 |
| AC-11 오리 공격은 게이지 그대로 | Play | 「Play로 확인」 |
| AC-12 표 값 오류면 `InvalidOperationException` | Play | 「Play로 확인」 |

이슈에 없던 시나리오: 경계 3줄(`TryValidate` 클릭 수 1·피버 시간 0.01·배율 1.01 통과), 30칸에서 `AddClick`이 `false`이고 `Charge` 30 유지(issues.md 설명의 "30칸에서 멈춘다"), 29칸→30칸 때 `IsActive`가 `false`.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 8, Play 4 |
| 시나리오 | OK | 정상 7, 경계 6, 예외 21, 이미 동작 0 |
| Red | OK | 새 테스트 34개 중 34개 실패(구현 없음 34), 기존 83 통과 |
| Green | OK | 1번째 시도, 실패 34 → 0, 전체 117 통과 |
| 화면 코드 | OK | FeverManager, FeverFeedback, UI_FeverGauge. 시그니처 추가 0 |
| 검증 | OK | EditMode 8/8 충족, Play 4/4 코드 있음 |
| Refactor | OK | 고침 1(UI_FeverGauge 구독 중복을 Subscribe로), 건너뜀 2, 테스트 117 그대로 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. `Assets/07_Data`에서 Create > CapybaraClicker > Fever Spec Table로 `FeverSpecTable.asset`을 만들고 Clicks To Fever 30, Duration 10, Damage Multiplier 2를 넣는다.
2. GameScene `--- Manager ---` 아래에 빈 오브젝트 `FeverManager`를 만들고 `FeverManager` 컴포넌트를 붙여 Spec Table에 `FeverSpecTable.asset`을 연결한다.
3. `Assets/02_Prefab/Ingame`의 Capybara 프리팹에서 `FeedbackContainer`가 있는 오브젝트(또는 그 자식)에 `FeverFeedback`을 붙인다.
4. GameScene HUD 아래 `UI_FeverGauge` 인스턴스 루트에 `UI_FeverGauge` 컴포넌트를 붙이고 Fill = `Gauge/Fill`, Percent = `Gauge/Percent`, Banner = `Banner`, Normal Fill Sprite = `Main_FeverGaugeFill`을 연결한다.
5. 씬과 프리팹을 저장한다.

### Play로 확인

- [ ] (AC-9) GameScene에 들어오면 게이지 0%, Banner 꺼짐
- [ ] (AC-10) 손으로 3번 누르면 게이지 3칸, `10%`
- [ ] (AC-11) 오리 자동 공격만으로는 게이지와 `Percent`가 그대로
- [ ] (AC-12) 표의 클릭 수를 0으로 바꾸고 들어오면 Console에 클릭 수 값이 담긴 `InvalidOperationException`. 확인 뒤 30으로 되돌림
- [ ] (리팩터 뒤 다시 볼 것) 게이지가 클릭마다 다시 그려지는지

검증 제안 시나리오(경계, 미반영): 오류 문구 확인이 느슨함(`Contains("0")`, `Contains("1")`이 문구의 다른 숫자에도 맞음)
- [ ] [경계] FeverSpecTableSO.TryValidate — 배율 1이면 error가 「배율이 1이다」를 포함한다 (AC-4)
- [ ] [경계] FeverSpecTableSO.TryValidate — 피버 시간 0이면 error가 「피버 시간이 0이다」를 포함한다 (AC-3)
- [ ] [경계] FeverSpecTableSO.TryValidate — 클릭 수 0이면 error가 「클릭 수가 0이다」를 포함한다 (AC-2)
- [ ] [경계] FeverSpecTableSO.TryValidate — 피버 시간 음의 무한대이면 false이고 error에 피버 시간 값이 들어 있다 (AC-3)
