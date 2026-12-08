# 피버 모드 이슈

- 기준: [prd.md](prd.md), [spec.md](spec.md)
- 이슈는 위에서부터 차례로 만든다. 뒤 이슈는 앞 이슈의 결과를 쓴다.

| # | 이슈 | 화면에서 보이는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 손으로 누르면 피버 게이지가 찬다 | 손 클릭마다 게이지와 `N%`가 오르고, 오리 공격으로는 오르지 않는다 | 없음 |
| 2 | 게이지가 가득 차면 피버가 켜지고 대미지가 두 배가 된다 | 30번째 클릭 뒤 배너, 피버 그림, `MAX!`가 켜지고 대미지 숫자와 골드가 두 배가 된다 | 1의 `Fever`, `FeverManager`, `FeverFeedback`, `UI_FeverGauge` |
| 3 | 피버가 10초 동안 줄다가 끝난다 | 피버 게이지가 10초 동안 줄고, 끝나면 배너가 꺼지고 0%로 돌아가며 대미지가 평소로 돌아온다 | 2의 피버 시작과 배율 |

---

## 이슈 1. 손으로 누르면 피버 게이지가 찬다

### 설명

카피바라를 손으로 누를 때마다 HUD의 피버 게이지가 한 칸씩 차고 `N%`가 오른다. 오리 자동 공격으로는 차지 않는다.

- 기획 값 표 `FeverSpecTableSO`(클릭 수, 피버 시간, 배율)와 `TryValidate` (ADR-3, ADR-10)
- `Fever`, `IReadOnlyFever`: 생성자가 잘못된 값을 막고, `AddClick()`이 칸을 하나 채운다. `Charge`, `ChargeRatio` (ADR-11)
- `FeverManager`: 시작할 때 표를 검사하고 `Fever`를 만든다. `AddClick()`이 바꾸면 `OnFeverChanged`를 낸다 (ADR-10, ADR-11)
- `FeverFeedback`: 손 클릭(`ClickType.Manual`)이면 `FeverManager.AddClick()` (ADR-1, ADR-11)
- `UI_FeverGauge`: 평소 상태(Fill 평소 그림과 양, `N%`, `Banner` 꺼짐)를 이벤트로 그린다 (ADR-6)
- 이 이슈에서는 30칸이 차도 피버가 켜지지 않는다. 게이지는 30칸(100%)에서 멈춘다. 피버는 이슈 2에서 붙인다.
- Editor 작업(사람): `Assets/07_Data/FeverSpecTable.asset` 만들기(30, 10, 2), 씬에 `FeverManager` 두기, Capybara 프리팹에 `FeverFeedback` 붙이기, `UI_FeverGauge` 연결

### 완료 조건

**EditMode 테스트**

- Given 클릭 수 30, 피버 시간 10, 배율 2인 표, When 검사하면, Then 통과한다.
- Given 클릭 수가 0 또는 -1인 표, When 검사하면, Then 실패하고 오류 문구에 클릭 수 값이 들어간다.
- Given 피버 시간이 0, -1, 무한대, NaN인 표, When 검사하면, Then 실패하고 오류 문구에 피버 시간 값이 들어간다.
- Given 배율이 1, 0.5, 무한대, NaN인 표, When 검사하면, Then 실패하고 오류 문구에 배율 값이 들어간다.
- Given 막는 값(클릭 수 0 이하, 피버 시간 0 이하·유한하지 않음, 배율 1 이하·유한하지 않음), When `Fever`를 만들면, Then `ArgumentOutOfRangeException`이 난다.
- Given 새로 만든 `Fever`(클릭 수 30), When 아무것도 하지 않으면, Then `Charge`는 0, `ChargeRatio`는 0, 피버가 아니다.
- Given 0칸인 `Fever`, When `AddClick()`을 한 번 부르면, Then `true`를 돌려주고 `Charge`는 1이다.
- Given 14칸인 `Fever`(클릭 수 30), When `AddClick()`을 한 번 부르면, Then `ChargeRatio`는 0.5다.

**Play로 확인**

- Given GameScene에 막 들어온 상태, When 화면을 보면, Then 피버 게이지는 0%이고 `Banner`는 꺼져 있다.
- Given 0%인 게이지, When 카피바라를 손으로 3번 누르면, Then 게이지가 3칸 차고 `Percent`가 `10%`가 된다.
- Given 손으로 누르지 않는 상태, When 오리가 자동 공격을 여러 번 하면, Then 게이지와 `Percent`는 그대로다.
- Given `FeverSpecTable.asset`의 클릭 수를 0으로 바꾼 상태, When GameScene에 들어오면, Then Console에 클릭 수 값이 담긴 `InvalidOperationException`이 뜬다. 확인 뒤 30으로 되돌린다.

---

## 이슈 2. 게이지가 가득 차면 피버가 켜지고 대미지가 두 배가 된다

### 설명

게이지가 30칸 차면 피버가 켜진다. 「FEVER MODE」 배너가 켜지고, 게이지 그림이 피버용으로 바뀌며 `MAX!`가 뜬다. 그 뒤로 손 클릭과 오리 공격의 대미지 숫자와 골드가 두 배가 된다.

- `Fever.AddClick()`: 클릭 수에 닿으면 피버를 켜고 칸을 0으로 비운다. 피버 중에는 칸을 채우지 않고 `false`를 돌려준다. `IsActive`, `DamageMultiplier` (ADR-5, ADR-9)
- `Capybara.Hit`: `clickInfo.Damage × FeverManager.Instance.DamageMultiplier`로 골드를 올리고, 곱한 대미지로 연출을 재생한다 (ADR-2, ADR-9, ADR-11)
- `UI_FeverGauge`: 피버 상태(`Banner` 켜짐, `FeverGaugeFill_Fever`, `MAX!`)를 그린다 (ADR-6)
- 이 이슈에서는 피버가 끝나지 않는다. 한 번 켜지면 GameScene에 다시 들어올 때까지 두 배가 이어진다. 끝나는 것은 이슈 3에서 붙인다.
- Editor 작업(사람): `UI_FeverGauge`의 피버용 스프라이트 칸에 `FeverGaugeFill_Fever` 연결

### 완료 조건

**EditMode 테스트**

- Given 29칸인 `Fever`(클릭 수 30), When `AddClick()`을 부르면, Then 피버가 켜진다.
- Given 29칸인 `Fever`(클릭 수 30), When `AddClick()`으로 피버가 켜지면, Then `Charge`는 0이다.
- Given 28칸인 `Fever`(클릭 수 30), When `AddClick()`을 부르면, Then 피버가 아니다.
- Given 피버가 아닌 `Fever`(배율 2), When `DamageMultiplier`를 읽으면, Then 1이다.
- Given 피버 중인 `Fever`(배율 2), When `DamageMultiplier`를 읽으면, Then 2다.
- Given 피버 중인 `Fever`, When `AddClick()`을 부르면, Then `false`를 돌려주고 `Charge`는 0 그대로다.
- Given 클릭 수 1인 `Fever`, When `AddClick()`을 한 번 부르면, Then 피버가 켜진다.

**Play로 확인**

- Given 29칸(97%)인 게이지, When 카피바라를 손으로 한 번 누르면, Then 그 클릭의 대미지 숫자는 평소 값이고, 그 뒤 `Banner`가 켜지며 Fill이 `FeverGaugeFill_Fever` 그림으로 바뀌고 `Percent`가 `MAX!`가 된다.
- Given 피버가 켜진 상태, When 카피바라를 손으로 누르면, Then 대미지 숫자가 평소의 두 배이고 골드도 그만큼 오른다.
- Given 피버가 켜진 상태, When 오리가 자동 공격을 하면, Then 오리의 대미지 숫자도 평소의 두 배다.
- Given 피버가 켜진 상태, When 손으로 여러 번 누르면, Then `Percent`는 `MAX!` 그대로이고 게이지 칸이 다시 차지 않는다.

---

## 이슈 3. 피버가 10초 동안 줄다가 끝난다

### 설명

피버가 켜지면 게이지가 남은 시간에 맞춰 10초 동안 100%에서 0%로 줄어든다. 10초가 지나면 배너가 꺼지고, 게이지는 평소 그림의 0%로 돌아가며, 대미지가 평소로 돌아온다. 앱이 백그라운드에 있는 동안에는 줄지 않는다.

- `Fever.Tick(deltaTime)`: 피버 중이면 남은 시간을 줄이고, 0이 되면 피버를 끝낸다. `RemainingRatio` (ADR-8, ADR-11)
- `FeverManager.Update`: `Time.deltaTime`으로 `Tick`을 부르고, 상태가 바뀌었으면 `OnFeverChanged`를 낸다 (ADR-6, ADR-8)
- `UI_FeverGauge`: 피버 동안 `fillAmount`를 남은 시간 비율로, 끝나면 평소 상태로 그린다 (ADR-6)

### 완료 조건

**EditMode 테스트**

- Given 피버가 막 켜진 `Fever`(피버 시간 10), When `RemainingRatio`를 읽으면, Then 1이다.
- Given 피버가 막 켜진 `Fever`(피버 시간 10), When `Tick(5)`를 부르면, Then `RemainingRatio`는 0.5이고 아직 피버다.
- Given 피버가 막 켜진 `Fever`(피버 시간 10), When `Tick(10)`을 부르면, Then 피버가 끝나고 `DamageMultiplier`는 1, `Charge`는 0이다.
- Given 피버가 막 켜진 `Fever`(피버 시간 10), When `Tick(15)`를 부르면, Then 피버가 끝나고 `RemainingRatio`는 0이다(0 아래로 내려가지 않는다).
- Given 피버가 아닌 5칸 `Fever`, When `Tick(3)`을 부르면, Then `false`를 돌려주고 `Charge`는 5 그대로다.
- Given 피버가 막 켜진 `Fever`, When `Tick(0)`을 부르면, Then 피버 그대로이고 `RemainingRatio`는 1이다.
- Given 피버가 막 켜진 `Fever`, When `Tick`에 음수를 넘기면, Then `ArgumentOutOfRangeException`이 난다.
- Given 피버가 끝난 `Fever`(클릭 수 30), When `AddClick()`을 부르면, Then `Charge`는 1이다.

**Play로 확인**

- Given 피버가 막 켜진 상태, When 10초 동안 보면, Then 피버용 게이지가 100%에서 0%로 줄고 `Percent`는 그동안 `MAX!`다.
- Given 피버가 켜진 상태, When 10초가 지나면, Then `Banner`가 꺼지고 Fill이 평소 그림으로 돌아가며 `Percent`가 `0%`가 된다.
- Given 피버가 끝난 상태, When 카피바라를 손으로 누르면, Then 대미지 숫자가 평소 값이고 게이지가 다시 1칸부터 찬다.
- Given 피버 중 게이지가 절반쯤 남은 상태, When Game 창 밖(다른 창)으로 포커스를 옮겨 Editor를 멈추고(`Run In Background` 꺼짐) 몇 초 기다렸다가 돌아오면, Then 게이지가 떠날 때의 양에서 이어서 줄어든다.
