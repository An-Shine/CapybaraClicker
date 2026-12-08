---
name: test-scenarios
description: 이슈 하나를 구현하기 전에 시그니처를 먼저 정하고, 완료 조건으로 테스트 시나리오를 뽑아 docs/features/{기능}/issue-{N}.md에 적는다. "/test-scenarios fever 1", "피버 이슈 1 시그니처 정해 줘", "출석 이슈 2 테스트 시나리오 뽑아 줘" 같은 요청에 쓴다. 구현 코드와 테스트 코드는 쓰지 않는다.
---

# 시그니처와 테스트 시나리오 (test-scenarios)

이슈 하나를 구현하기 전에 **시그니처**를 정하고, 완료 조건으로 **테스트 시나리오**를 뽑는다. 다음 단계에서 이 시나리오를 실패하는 테스트로 바꾼다.

```
이슈 읽기 → 시그니처 ⏸ 승인 → issue-{N}.md 위쪽에 적기 → 시나리오 뽑기 → 아래쪽에 적기 → 완료 조건 대조 → ⏸ 승인
```

## 입력

- `$ARGUMENTS`: 기능 이름과 이슈 번호. 기능 이름을 먼저 쓴다. 예: `fever 1`, `attendance 2`
- 기능 이름은 `docs/features/` 아래 폴더 이름이다. 그 폴더가 없으면 있는 기능 폴더를 보여 주고 멈춘다.
- 번호만 받으면(예: `1`) `docs/features/` 아래 기능 폴더가 하나일 때만 그 기능을 쓴다. 여럿이면 있는 기능 폴더를 보여 주고, `/test-scenarios {기능} {N}`으로 다시 불러 달라고 알린 뒤 멈춘다.
- 그 번호의 이슈가 `issues.md`에 없으면 있는 이슈 번호와 제목을 보여 주고 멈춘다.

## 지키는 것

- **구현 코드와 테스트 코드는 쓰지 않는다.** 이 Skill이 만드는 것은 `docs/features/{기능}/issue-{N}.md` 하나뿐이다. `Assets` 아래는 고치지 않는다.
- **멈추는 곳은 두 곳이다.** 시그니처 승인(2단계)과 시나리오 승인(7단계). 승인 전에는 다음 단계로 넘어가지 않는다.
- **승인받은 시그니처를 시나리오 단계에서 몰래 바꾸지 않는다.** 시나리오를 뽑다 시그니처가 모자라면, 무엇을 왜 바꿔야 하는지 보이고 다시 승인을 받는다.
- 이 프로젝트에 없는 것(GitHub Issues, PR, E2E 테스트, PlayMode 자동 테스트)은 쓰지 않는다. 테스트는 `Assets/01_Script/Tests/Editor`의 EditMode 테스트뿐이다.

## 1단계. 읽고 시그니처 정하기

먼저 읽는다.

- `docs/features/{기능}/issues.md`의 그 이슈. 앞 이슈들도 훑어 이미 정해진 것을 안다.
- `docs/features/{기능}/prd.md`. 특히 맨 위 「정의서와 다른 곳」, 구조 ADR의 파일 표, 확인 방법 ADR. PRD와 `spec.md`가 다르면 PRD를 따른다.
- 앞 이슈의 `issue-*.md`가 있으면 거기서 승인된 시그니처. 같은 타입을 다시 정하지 않고 이어서 쓴다.
- 지금 코드. 이 이슈가 만들거나 고칠 파일이 이미 있으면 그대로 읽는다.
- 따를 패턴:
  - 엔티티: `Assets/01_Script/Outgame/Upgrade/4.Domain/Upgrade.cs`
  - 읽기 전용 약속: `Assets/01_Script/Outgame/Upgrade/4.Domain/IReadOnlyUpgrade.cs`
  - 기획 값 한 줄과 표: `Assets/01_Script/Outgame/Upgrade/4.Domain/UpgradeSpec.cs`, `UpgradeSpecTableSO.cs`
  - 저장소 약속과 구현: `IUpgradeRepository.cs`, `5.Repository/PlayerPrefsUpgradeRepository.cs`
  - 매니저: `3.Manager/UpgradeManager.cs`, 유스케이스: `2.UseCase/PurchaseUpgradeUseCase.cs`
  - 기존 테스트 모양: `Assets/01_Script/Tests/Editor/Upgrade/UpgradeTests.cs`
- `CLAUDE.md`의 코드 규칙과 `.claude/rules/outgame.md`(아웃게임) 또는 `.claude/rules/ingame.md`(인게임)

그다음 이 이슈에 필요한 타입만 정한다. 다음 이슈에서 쓸 것은 미리 정하지 않는다.

타입마다 정할 것:

- 파일 자리(계층 폴더까지), 종류(class, sealed class, readonly struct, interface, ScriptableObject, MonoBehaviour)
- 생성자 매개변수와 막는 값
- 메서드: 이름, 매개변수, 반환 타입
- 프로퍼티: 이름, 타입, 읽기 전용 여부
- 이벤트: 이름과 인자 타입
- 인스펙터 필드: `[SerializeField] private _camelCase` 이름과 타입
- **실패하는 경우:** 어떤 때 무엇을 돌려주는지(`false`, 기본값, 빈 목록) 또는 어떤 예외(`ArgumentNullException`, `ArgumentOutOfRangeException`, `ArgumentException`, `InvalidOperationException`)를 던지는지. 기존 코드처럼 생성자는 잘못된 값을 예외로 막고, `Try~` 메서드는 `false`를 돌려준다.

이름은 PRD의 용어 정의와 파일 표를 따른다. PRD에 없는 이름을 새로 만들면 표시해 둔다.

## 2단계. 시그니처 보이고 승인받기 ⏸

C# 선언만 보인다. 생성자와 메서드는 본문 없이 `;`로 끝내고, 프로퍼티는 `{ get; }`만 적는다. 실패하는 경우는 선언 아래 표로 붙인다.

```csharp
// Assets/01_Script/Outgame/{기능}/4.Domain/{이름}.cs
public class AttendanceRecord : IReadOnlyAttendanceRecord
{
    public AttendanceRecord(int claimCount, DateTime? lastClaimDate);
    public int ClaimCount { get; }
    public bool CanClaim(DateTime today);
    public bool TryClaim(DateTime today);
}
```

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `AttendanceRecord(...)` | `claimCount`가 음수 | `ArgumentOutOfRangeException` |
| `TryClaim(today)` | 오늘 이미 받음 | `false`, 상태 그대로 |

함께 보일 것:

- PRD와 다르게 정한 것과 이유
- PRD에 없어 새로 만든 이름
- 이 이슈에서 EditMode로 테스트할 타입과 Play로만 확인할 타입(매니저, 유스케이스, UI)

**멈추고** "이 시그니처로 확정할까요?"를 묻는다. 고쳐 달라고 하면 고쳐서 다시 보인다.

## 3단계. issue-{N}.md 위쪽에 시그니처 적기

`docs/features/{기능}/issue-{N}.md`를 만들고 위쪽에 적는다. 파일이 이미 있으면 읽고, 시그니처 부분만 바꾼다. 다른 부분은 지우지 않는다.

```markdown
# 이슈 {N}. {이슈 제목}

- 기준: [issues.md](issues.md) 이슈 {N}, [prd.md](prd.md)
- 상태: 시그니처 승인 / 시나리오 작성 중

## 시그니처

(승인된 C# 선언, 파일마다 코드 블록 하나)

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
```

## 4단계. 테스트 시나리오 뽑기

EditMode로 테스트할 타입의 시그니처만 대상으로 뽑는다. 테스트 코드는 쓰지 않는다.

- **정상:** 완료 조건이 말하는 기본 동작
- **경계:** 값의 끝과 바뀌는 지점. 0과 1, 최댓값과 최댓값+1, 7일째와 8일째, 같은 날과 다음 날, 빈 목록, 줄 수가 하나 모자람·하나 많음
- **예외:** 생성자가 막는 값, `Try~`가 `false`를 돌려주는 경우, 검사가 실패하는 경우. 실패한 뒤 상태가 그대로인지까지 적는다

형식(한 줄에 하나):

```
- [ ] [정상] 대상 — 조건이면 기대 동작이다
- [ ] [경계] 대상 — 조건이면 기대 동작이다
- [ ] [예외] 대상 — 조건이면 기대 동작이다
```

- 「대상」은 시그니처의 이름 그대로 쓴다. 예: `AttendanceRecord.TryClaim`
- 「조건」은 준비할 상태와 넣을 값을 구체적인 값으로 적는다. 예: "총 횟수 7, 어제 받은 기록에서 오늘 받으면"
- 「기대 동작」은 테스트로 확인할 수 있는 결과로 적는다. 반환값, 프로퍼티 값, 던지는 예외 타입. "잘 동작한다"는 쓰지 않는다.
- 시나리오 하나에 확인할 것 하나. 결과가 둘이면 둘로 나눈다.

## 5단계. issue-{N}.md 아래쪽에 시나리오 적기

시그니처 아래에 이어 적는다.

```markdown
## 테스트 시나리오

### {대상 타입}
- [ ] [정상] ...
- [ ] [경계] ...
- [ ] [예외] ...
```

## 6단계. 완료 조건과 대조하기

`issues.md`에서 이 이슈의 완료 조건을 다시 읽고 시나리오와 하나씩 맞춘다.

- **EditMode 완료 조건:** 조건마다 그것을 확인하는 시나리오가 있는지 본다. 없으면 시나리오를 더한다. 시나리오 끝에 어느 완료 조건에서 왔는지 `(AC-{번호})`로 붙인다. 완료 조건은 위에서부터 AC-1, AC-2…로 센다.
- **「Play로 확인」 완료 조건:** 시나리오로 만들지 않는다. issue-{N}.md에 따로 옮겨 적는다.
- 시그니처로는 확인할 수 없는 EditMode 완료 조건이 있으면, 시그니처에 무엇이 모자란지 적고 2단계로 돌아가 다시 승인받는다.

```markdown
## Play로 확인

issues.md 이슈 {N}의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] Given ..., When ..., Then ...

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 {요약} | EditMode | {시나리오 대상과 종류} |
| AC-5 {요약} | Play | 「Play로 확인」 |
```

## 7단계. 시나리오 보이고 승인받기 ⏸

보일 것:

- 정상 / 경계 / 예외 시나리오 수
- 완료 조건 대조 표
- 6단계에서 더한 시나리오와 그 이유
- 이슈에 없던 시나리오(경계·예외에서 새로 뽑은 것)

**멈추고** "이 시나리오로 확정할까요?"를 묻는다. 승인되면 issue-{N}.md의 상태를 「시나리오 승인」으로 바꾸고, 다음 단계(시나리오를 실패하는 테스트로 바꾸기)로 넘어갈 수 있다고 알린다. 다음 단계를 스스로 시작하지 않는다.
