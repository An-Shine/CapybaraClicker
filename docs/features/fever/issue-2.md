# 이슈 2. 게이지가 가득 차면 피버가 켜지고 대미지가 두 배가 된다

- 기준: [issues.md](issues.md) 이슈 2, [prd.md](prd.md) ADR-5, ADR-6, ADR-9, ADR-11
- 상태: REFACTOR 완료 (고칠 것 없음, Play 확인 남음)
- 테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`에 더한다 (`Fever`)

## 바꾸는 이슈 1 테스트

이슈 1의 「30칸에서 멈춘다」 테스트 3개는 이슈 1의 임시 동작을 확인한다. 이슈 2 규칙(30번째 `AddClick()`이 피버를 켜고 `Charge`를 0으로 비움, ADR-5)에 맞게 지우지 않고 기대값을 바꾼다 (사람이 결정함). `FeverTests.cs`에서 이름과 기대값만 고친다.

| 지금 이름 | 바뀐 이름(시나리오 문장) | 바뀐 기대값 |
| --- | --- | --- |
| `클릭_수_30_29칸에서_AddClick을_부르면_Charge_30_ChargeRatio_1_IsActive_false다` | `클릭_수_30_29칸에서_AddClick을_부르면_Charge_0_ChargeRatio_0_IsActive_true다` | `Charge` 0, `ChargeRatio` 0, `IsActive` true |
| `삼십칸에서_AddClick을_부르면_false를_돌려준다` | `피버_중에_AddClick을_부르면_false를_돌려준다` | 준비는 클릭 수 30으로 `AddClick` 30번(피버 켜짐), 반환값 `false` |
| `삼십칸에서_AddClick을_부른_뒤에도_Charge는_30이고_IsActive는_false다` | `피버_중에_AddClick을_부른_뒤에도_Charge는_0이고_IsActive는_true다` | `Charge` 0, `IsActive` true |

## 시그니처 (승인)

이슈 1 시그니처(`IReadOnlyFever`, `Fever`, `FeverSpecTableSO`)를 이어 쓰고, 이슈 2가 더하는 것만 정한다. 파일 자리는 이슈 1과 같다.

```csharp
// Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs
public interface IReadOnlyFever
{
    float DamageMultiplier { get; }   // 추가: 피버면 배율, 아니면 1
}

// Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs
public class Fever : IReadOnlyFever
{
    public bool IsActive { get; }          // 바뀜: 상수 false에서 실제 상태로
    public float DamageMultiplier { get; } // 추가
    public bool AddClick();                // 바뀜: 클릭 수에 닿으면 피버를 켜고 Charge 0, 피버 중이면 false
}

// Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs (Play로만 확인)
public float DamageMultiplier { get; }     // 추가: _fever.DamageMultiplier

// Assets/01_Script/Ingame/Capybara/Capybara.cs (Play로만 확인): Hit에서 clickInfo.Damage * 배율
// Assets/01_Script/UI/Fever/UI_FeverGauge.cs (Play로만 확인): 피버 상태 그리기
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `Fever.AddClick()` | 피버 중 | `false`, `Charge` 0 그대로 |
| `Fever.AddClick()` | 이번 클릭으로 클릭 수에 닿음 | `true`, `IsActive` true, `Charge` 0 |

## 테스트 시나리오

### Fever
- [x] [정상] `Fever.IsActive`, `Fever.Charge`, `Fever.ChargeRatio` — 클릭 수 30, 29칸에서 `AddClick`을 부르면 `IsActive` true, `Charge` 0, `ChargeRatio` 0이다 (AC-1, AC-2) (이슈 1 테스트 수정)
- [x] [정상] `Fever.DamageMultiplier` — 피버가 아닌 `Fever`(배율 2)에서 1이다 (AC-4)
- [x] [정상] `Fever.DamageMultiplier` — 피버 중인 `Fever`(배율 2)에서 2다 (AC-5)
- [x] [경계] `Fever.IsActive` — 클릭 수 30, 28칸에서 `AddClick`을 부르면 false다 (AC-3) (이미 동작)
- [x] [경계] `Fever.IsActive` — 클릭 수 1인 `Fever`에서 `AddClick`을 한 번 부르면 true다 (AC-7)
- [x] [예외] `Fever.AddClick` — 피버 중(클릭 수 30, 30번 누른 뒤)에 부르면 false를 돌려준다 (AC-6) (이슈 1 테스트 수정)
- [x] [예외] `Fever.Charge`, `Fever.IsActive` — 피버 중에 `AddClick`을 불러도 `Charge`는 0이고 `IsActive`는 true다 (AC-6) (이슈 1 테스트 수정)

## Play로 확인

- [ ] (AC-8) 29칸(97%)에서 손으로 한 번 누르면 그 클릭의 대미지 숫자는 평소 값이고, 이후 `Banner` 켜짐, Fill이 `FeverGaugeFill_Fever`, `Percent` `MAX!`
- [ ] (AC-9) 피버 중 손 클릭의 대미지 숫자와 골드가 평소의 두 배
- [ ] (AC-10) 피버 중 오리 공격의 대미지 숫자가 평소의 두 배
- [ ] (AC-11) 피버 중 손으로 여러 번 눌러도 `Percent`는 `MAX!`, 게이지 칸이 다시 차지 않음

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 29칸에서 피버 켜짐 | EditMode | 정상 `IsActive` |
| AC-2 켜질 때 `Charge` 0 | EditMode | 정상 `IsActive`, `Charge` (AC-1과 한 테스트) |
| AC-3 28칸에서 피버 아님 | EditMode | 경계 `IsActive` (이미 동작) |
| AC-4 평소 배율 1 | EditMode | 정상 `DamageMultiplier` |
| AC-5 피버 중 배율 2 | EditMode | 정상 `DamageMultiplier` |
| AC-6 피버 중 `AddClick` false, `Charge` 0 | EditMode | 예외 `AddClick`, 예외 `Charge` |
| AC-7 클릭 수 1에서 한 번에 켜짐 | EditMode | 경계 `IsActive` |
| AC-8~11 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 7, Play 4 |
| 시나리오 | OK | 1차 STOP(이슈 1 테스트 3개 충돌) → 사람이 A안(이슈 1 테스트를 이슈 2 규칙에 맞게 바꿈) 결정 → 정상 3, 경계 2, 예외 2(바꾼 테스트 3, 이미 동작 1) |
| Red | OK | 1차 STOP(피버_중에_AddClick을_부르면_false를_돌려준다가 처음부터 통과) → 사람이 A안(준비 끝에 IsActive 확인) 결정 → 7개 중 6개 실패(구현 없음 2, 아직 안 함 4), 기존 114 통과 |
| Green | OK | 1번째 시도, 실패 6 → 0, 전체 121 통과 |
| 화면 코드 | OK | Capybara.Hit 배율, FeverManager.DamageMultiplier, UI_FeverGauge 피버 상태(_feverFillSprite 추가). 시그니처 추가 0 |
| 검증 | OK | EditMode 7/7 충족, Play 4/4 코드 있음 |
| Refactor | OK | 고칠 것 없음, 테스트 121 그대로 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. GameScene의 `UI_FeverGauge` 컴포넌트 `Fever Fill Sprite` 칸에 `Assets/03_Sprite/UI/Main/FeverGaugeFill_Fever`를 연결한다(`Normal Fill Sprite`에는 `Main_FeverGaugeFill`).
2. 씬을 저장한다.

### Play로 확인

- [ ] (AC-8) 29칸(97%)에서 손으로 한 번 누르면 그 클릭의 대미지 숫자는 평소 값이고, 그 뒤 `Banner` 켜짐, 피버 Fill 그림, `MAX!`
- [ ] (AC-9) 피버 중 손 클릭의 대미지 숫자와 골드가 평소의 두 배
- [ ] (AC-10) 피버 중 오리 공격의 대미지 숫자가 평소의 두 배
- [ ] (AC-11) 피버 중 손으로 여러 번 눌러도 `MAX!` 그대로, 게이지 칸이 다시 차지 않음

이 이슈까지는 피버가 끝나지 않는다(이슈 3에서 붙임).

검증 제안 시나리오(미반영):
- [ ] [경계] Fever.Charge, Fever.IsActive — 클릭 수 1인 Fever에서 AddClick을 한 번 부르면 Charge는 0이고 IsActive는 true다 (AC-2, AC-7)
- [ ] [예외] Fever.AddClick — 피버 중에 AddClick을 두 번 연속 부르면 둘 다 false이고 Charge는 0이다 (AC-6)
