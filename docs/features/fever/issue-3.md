# 이슈 3. 피버가 10초 동안 줄다가 끝난다

- 기준: [issues.md](issues.md) 이슈 3, [prd.md](prd.md) ADR-6, ADR-8, ADR-11
- 상태: REFACTOR 완료
- 테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`에 이어서 더한다 (`Fever`)

## 바꾸는 이슈 1·2 테스트

없다. 이슈 1·2의 `Fever` 테스트는 `Tick`과 `RemainingRatio`를 쓰지 않고, 이슈 3 규칙(피버가 끝나면 `Charge` 0, 다시 `AddClick`으로 채움)과 부딪히지 않는다.

## 시그니처 (승인)

이슈 1·2 시그니처(`IReadOnlyFever`, `Fever`, `FeverSpecTableSO`, `FeverManager.DamageMultiplier`)를 이어 쓰고, 이슈 3이 더하는 것만 정한다. 파일 자리는 이슈 1·2와 같다.

```csharp
// Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs
public interface IReadOnlyFever
{
    float RemainingRatio { get; }   // 추가: 피버 중이면 남은 시간 / 피버 시간(1 -> 0), 피버가 아니면 0
}

// Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs
public class Fever : IReadOnlyFever
{
    public float RemainingRatio { get; }   // 추가
    public bool Tick(float deltaTime);     // 추가: 피버 중이면 남은 시간을 deltaTime만큼 줄이고 true, 0 이하가 되면 피버를 끝냄(Charge 0, 배율 1). 피버가 아니면 false
}

// Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs (Play로만 확인)
private void Update();                     // 추가: Time.deltaTime으로 _fever.Tick, true이면 OnFeverChanged

// Assets/01_Script/UI/Fever/UI_FeverGauge.cs (Play로만 확인): 피버 중 fillAmount = RemainingRatio, 피버 끝나면 평소 상태(평소 그림, 0%, Banner 꺼짐)
```

- `Tick`의 반환값 `true`는 "피버 중이었고 상태(남은 시간)가 흘렀다"는 뜻이다. `Tick(0)`도 피버 중이면 `true`다(ADR-6: 피버 동안 매 프레임 이벤트).
- 피버 끝: 남은 시간이 0 이하가 되면 `IsActive` false, `Charge` 0, `RemainingRatio` 0, `DamageMultiplier` 1. 끝난 `Tick`도 `true`를 돌려준다(끝났다는 변화를 알려야 하므로).
- PRD에 없어 새로 만든 이름: 없음(`Tick`, `RemainingRatio`는 ADR-11 그대로).
- Play로만 확인: `FeverManager.Update`, `UI_FeverGauge`.

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `Fever.Tick(deltaTime)` | `deltaTime`이 음수 | `ArgumentOutOfRangeException`, 상태 그대로 (피버 여부와 상관없이) |
| `Fever.Tick(deltaTime)` | `deltaTime`이 NaN (새로 더한 막는 값) | `ArgumentOutOfRangeException`, 상태 그대로 |
| `Fever.Tick(deltaTime)` | 피버가 아님 | `false`, `Charge` 그대로 |
| `Fever.Tick(deltaTime)` | 남은 시간보다 큰 값 | 피버 끝, `RemainingRatio` 0(0 아래로 내려가지 않음) |

## 테스트 시나리오

준비 주의: 「피버가 막 켜진 Fever」는 `new Fever(30, 10, 2)`에 `AddClick()`을 30번 부르고, 준비 끝에 `Assert.IsTrue(fever.IsActive)`로 피버가 실제로 켜졌는지 확인한다. 「피버가 끝난 Fever」는 위 준비 뒤 `Tick(10)`을 부르고 `Assert.IsFalse(fever.IsActive)`로 확인한다. 「피버가 아닌 5칸 Fever」는 `AddClick()` 5번 뒤 `Assert.AreEqual(5, fever.Charge)`와 `Assert.IsFalse(fever.IsActive)`로 확인한다. (이슈 2에서 준비가 피버를 못 켜 처음부터 통과한 일이 있었다.)

### Fever
- [x] [정상] `Fever.RemainingRatio` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 1이다 (AC-1)
- [x] [정상] `Fever.RemainingRatio` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(5)`를 부르면 0.5다 (AC-2)
- [x] [정상] `Fever.IsActive` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(5)`를 부르면 true다 (AC-2)
- [x] [정상] `Fever.Tick` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(5)`가 true를 돌려준다
- [x] [정상] `Fever.IsActive` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(10)`을 부르면 false다 (AC-3)
- [x] [정상] `Fever.DamageMultiplier` — 피버가 막 켜진 `Fever`(피버 시간 10, 배율 2)에서 `Tick(10)`을 부르면 1이다 (AC-3)
- [x] [정상] `Fever.Charge` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(10)`을 부르면 0이다 (AC-3)
- [x] [경계] `Fever.IsActive` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(15)`를 부르면 false다 (AC-4)
- [x] [경계] `Fever.RemainingRatio` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(15)`를 부르면 0이다(0 아래로 내려가지 않음) (AC-4)
- [x] [경계] `Fever.IsActive` — 피버가 막 켜진 `Fever`에서 `Tick(0)`을 부르면 true다 (AC-6)
- [x] [경계] `Fever.RemainingRatio` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(0)`을 부르면 1이다 (AC-6)
- [x] [경계] `Fever.IsActive` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(9.99f)`를 부르면 아직 true다 (끝 직전)
- [x] [경계] `Fever.Charge` — 피버가 끝난 `Fever`(클릭 수 30)에서 `AddClick()`을 부르면 1이다 (AC-8)
- [x] [경계] `Fever.RemainingRatio` — 피버가 아닌 `Fever`에서 0이다
- [x] [예외] `Fever.Tick` — 피버가 아닌 5칸 `Fever`에서 `Tick(3)`을 부르면 false를 돌려준다 (AC-5)
- [x] [예외] `Fever.Charge` — 피버가 아닌 5칸 `Fever`에서 `Tick(3)`을 부른 뒤에도 5다 (AC-5)
- [x] [예외] `Fever.Tick` — 피버가 막 켜진 `Fever`에서 `Tick(-1)`을 부르면 `ArgumentOutOfRangeException`이 난다 (AC-7)
- [x] [예외] `Fever.Tick` — 피버가 막 켜진 `Fever`에서 `Tick(float.NaN)`을 부르면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `Fever.RemainingRatio` — 피버가 막 켜진 `Fever`(피버 시간 10)에서 `Tick(-1)`이 예외를 낸 뒤에도 1이고 `IsActive`는 true다 (AC-7)

## Play로 확인

issues.md 이슈 3의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] (AC-9) 피버가 막 켜진 상태에서 10초 동안 보면 피버용 게이지가 100%에서 0%로 줄고 `Percent`는 그동안 `MAX!`다
- [ ] (AC-10) 피버가 켜진 상태에서 10초가 지나면 `Banner`가 꺼지고 Fill이 평소 그림으로 돌아가며 `Percent`가 `0%`가 된다
- [ ] (AC-11) 피버가 끝난 상태에서 손으로 누르면 대미지 숫자가 평소 값이고 게이지가 다시 1칸부터 찬다
- [ ] (AC-12) 피버 중 게이지가 절반쯤 남은 상태에서 Game 창 밖으로 포커스를 옮겨 Editor를 멈추고(`Run In Background` 꺼짐) 몇 초 기다렸다 돌아오면 게이지가 떠날 때의 양에서 이어서 줄어든다

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 막 켜진 `RemainingRatio` 1 | EditMode | 정상 `RemainingRatio` |
| AC-2 `Tick(5)` 0.5, 아직 피버 | EditMode | 정상 `RemainingRatio`, `IsActive` |
| AC-3 `Tick(10)` 끝, 배율 1, `Charge` 0 | EditMode | 정상 `IsActive`, `DamageMultiplier`, `Charge` |
| AC-4 `Tick(15)` 끝, ratio 0 | EditMode | 경계 `IsActive`, `RemainingRatio` |
| AC-5 피버 아닌 5칸 `Tick(3)` false, `Charge` 5 | EditMode | 예외 `Tick`, `Charge` |
| AC-6 `Tick(0)` 그대로, ratio 1 | EditMode | 경계 `IsActive`, `RemainingRatio` |
| AC-7 `Tick` 음수 예외 | EditMode | 예외 `Tick`, `RemainingRatio`(상태 그대로) |
| AC-8 끝난 뒤 `AddClick` `Charge` 1 | EditMode | 경계 `Charge` |
| AC-9~12 | Play | 「Play로 확인」 |

6단계에서 더한 시나리오: 없음. 이슈에 없던 새 시나리오: `Tick` true 반환(정상), `Tick(9.99f)`, 피버가 아닌 `RemainingRatio` 0(경계), `Tick(NaN)` 예외, 예외 뒤 상태 그대로(예외). 이미 동작하는 시나리오: 없음(`Tick`, `RemainingRatio`가 아직 없다).

## 화면 코드 구현

- `FeverManager.Update`가 `Time.deltaTime`으로 `Tick`을 부르고, `true`이면 `OnFeverChanged`를 한 번 낸다. 피버가 아닌 동안에는 이벤트를 내지 않는다.
- `UI_FeverGauge.Refresh`는 피버 중 `RemainingRatio`를 Fill에 반영하고 `MAX!`를 유지한다. 종료 이벤트에서는 평소 그림, 0%, 배너 꺼짐으로 돌아간다.
- 재컴파일 오류 0, 린트 통과, EditMode 전체 140개 통과(실패 0). Play 동작은 아직 직접 확인하지 않았다.

### Editor 연결 (사람이 할 일)

1. GameScene HUD 아래 `UI_FeverGauge` 컴포넌트의 `Normal Fill Sprite`에 `Main_FeverGaugeFill`을 연결한다.
2. 같은 컴포넌트의 `Fever Fill Sprite`에 `FeverGaugeFill_Fever`를 연결하고 씬을 저장한다.
3. 위 「Play로 확인」의 AC-9~12를 확인한다. 이슈 3에서 새로 필요한 직렬화 필드는 없다.

## Refactor 결과

- 점검 대상: `Fever`, `IReadOnlyFever`, `FeverManager`, `UI_FeverGauge`. 테스트가 지키는 도메인과 테스트가 없는 매니저·UI를 나눠 점검했다.
- 중복, 이름, 단일 책임, 불필요한 복잡도, 프로젝트 규칙을 확인한 결과 고칠 것 없음. 코드와 테스트 파일은 수정하지 않았다.
- 재컴파일 오류 0, 린트 통과, EditMode 전체 140개 통과(리팩터 전과 같음).
- 씬, 프리팹, 기획 값 에셋, 폰트는 기존 사용자 변경이므로 점검·수정 대상에서 제외했다. Play는 직접 확인하지 않았다.

### 검증 제안 시나리오 (미반영)

완료 조건 충족을 막는 누락은 없다. 별도 검증자가 제안한 다음 경계 테스트는 이번 리팩터에서 추가하지 않았다.

- [ ] [경계] `Fever.Tick` — 피버 중 `Tick(10)`을 부르면 `true`를 돌려준다 (AC-3)
- [ ] [경계] `Fever.Tick` — 피버 중 `Tick(0)`을 부르면 `true`를 돌려준다 (AC-6)
- [ ] [경계] `Fever.RemainingRatio` — 피버 종료 후 `AddClick`을 30번 부르면 다시 활성화되고 `RemainingRatio`가 1이다 (AC-8)

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | 이전 세션의 진행 상태를 이어받음. 기존 씬·에셋·폰트 변경은 제외 |
| 시나리오 | OK | 정상 7, 경계 7, 예외 5 (이전 세션) |
| Red | OK | 새 테스트 19개 실패, 기존 121개 통과 (이전 세션) |
| Green | OK | 1번째 시도, 실패 19 → 0, 전체 140개 통과 (이전 세션) |
| 화면 코드 | OK | Manager.Update의 Tick·이벤트, UI의 RemainingRatio 표시. 시그니처 추가 0 |
| 검증 | OK | 별도 검증: EditMode 8/8 충족, Play 4/4 코드 있음. Play 실행은 미확인 |
| Refactor | OK | 고칠 것 없음, 전체 140개 통과. 컴파일 오류 0, 린트 통과 |
| 커밋 | OK | 이 커밋. 기존 씬·에셋·폰트 제외, 푸시하지 않음 |

Editor 연결은 위 두 Sprite 칸을 연결하고 씬을 저장한다. 실제 동작은 위 「Play로 확인」의 AC-9~12를 확인한다.
