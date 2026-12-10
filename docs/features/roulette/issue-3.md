# 이슈 3. 휠이 돌다가 뽑힌 칸에 멈춘다

- 기준: [issues.md](issues.md) 이슈 3, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: 없음

## 시그니처

PRD ADR-4, ADR-10을 따르고, 이슈 1·2의 `UI_RoulettePopup`을 이어서 쓴다. 새 타입은 없다. PRD에 없는 새 이름은 `_wheel`(휠 RectTransform 참조)과 private 메서드 `PlaySpin`, `OnSpinFinished`, 트윈 필드 `_spinTween`이다.

```csharp
// Assets/01_Script/UI/Roulette/UI_RoulettePopup.cs (필드와 private 동작만 더함)
public class UI_RoulettePopup : MonoBehaviour
{
    [SerializeField] private RectTransform _wheel;
    [SerializeField] private float _spinDuration = 3f;
    [SerializeField] private int _spinTurns = 5;
    [SerializeField] private Ease _spinEase = Ease.OutQuart;
    [SerializeField] private float _angleOffset;

    private Tween _spinTween;

    private void PlaySpin(int slotIndex);   // 돌리기 버튼 막고 Wheel을 DORotate(FastBeyond360)로 돌림, 각도 = -(_spinTurns*360 + slotIndex*60 + _angleOffset)
    private void OnSpinFinished(int slotIndex); // 결과 문구 띄우고, 남은 횟수가 있으면 버튼 다시 켬
    // OnDisable: _spinTween Kill
}
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `OnSpinClicked` | 연출 중 | 버튼이 막혀 눌리지 않음 |
| `OnDisable` | 연출 중 닫힘 | `_spinTween.Kill()`, 휠은 그 자리에 멈춤 |

EditMode로 테스트할 타입은 없다. 모두 UI와 DOTween에 기대어 Play로 확인한다(ADR-12).

## 테스트 시나리오

없음. 이 이슈에는 EditMode 완료 조건이 없다.

## Play로 확인

issues.md 이슈 3의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] Given 팝업이 열린 상태, When 「돌리기」를 누르면, Then 휠이 약 3초 돌다가 느려지며 멈추고, 그 뒤에 `MessageText`에 결과 문구가 뜬다.
- [ ] Given 휠이 멈춘 상태, When 핀 아래 칸을 보면, Then 그 칸의 개수가 결과 문구와 HUD 젬 증가량과 같다(5번 이상 돌려 모두 같은지 본다. 어긋나면 `_angleOffset`과 회전 방향을 Inspector에서 맞춘다).
- [ ] Given 휠이 도는 중, When 「돌리기」를 다시 누르면, Then 눌리지 않고 남은 횟수도 그대로다.
- [ ] Given 휠이 도는 중, When 닫기 버튼을 누르면, Then 팝업이 바로 닫히고 HUD 젬은 이미 올라 있으며, 다시 열면 휠이 멈춰 있고 `RemainingText`는 줄어든 값이다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| EditMode 없음 | EditMode | 없음 |
| AC-P1 휠이 3초 돌다 멈추고 결과 문구 | Play | 「Play로 확인」 |
| AC-P2 핀 아래 칸이 결과와 같음 | Play | 「Play로 확인」 |
| AC-P3 도는 중 돌리기 막힘 | Play | 「Play로 확인」 |
| AC-P4 도는 중 닫기 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 조건 0개 |
| 시나리오 | OK | 시그니처만 정함, Play 4개 |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | |
| 화면 코드 | OK | 휠 DOTween 회전, 연출 중 돌리기 막기, 멈춘 뒤 문구, 닫으면 트윈 Kill |
| 검증 | OK | Play 4개 코드 있음 |
| Refactor | OK | 고침 1(문구 분기 정리), 건너뜀 1, 테스트 195 → 195 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. `UI_RoulettePopup` 컴포넌트의 `_wheel`에 자식 `Wheel`(RectTransform)을 넣는다
2. Spin Duration 3, Spin Turns 5, Spin Ease OutQuart 기본값을 확인한다
3. Play에서 5번 이상 돌려 핀 아래 칸이 결과 문구·HUD 증가량과 같은지 보고, 어긋나면 `_angleOffset`을 맞춘다. 칸 순서가 반대로 어긋나면 오프셋으로 못 맞추므로 알린다

### Play로 확인

- [ ] (AC-P1) 돌리기를 누르면 휠이 약 3초 돌다 느려지며 멈추고, 멈춘 뒤에야 결과 문구가 뜨는지 본다
- [ ] (AC-P2) 5번 이상 돌려 핀 아래 칸의 개수가 결과 문구, HUD 젬 증가량과 같은지 본다
- [ ] (AC-P3) 도는 중에 돌리기를 다시 눌러도 눌리지 않고 남은 횟수가 한 번만 주는지, 멈춘 뒤 횟수가 남으면 버튼이 다시 켜지는지 본다
- [ ] (AC-P4) 도는 중에 닫기를 누르면 바로 닫히고 HUD 젬은 이미 올라 있으며, 다시 열면 휠이 멈춰 있고 남은 횟수가 줄어든 값인지 본다
- [ ] (리팩터 뒤 다시 볼 것) 마지막 회차를 돌려 멈춘 뒤 「내일 다시 돌릴 수 있어요」가 뜨는지 본다
