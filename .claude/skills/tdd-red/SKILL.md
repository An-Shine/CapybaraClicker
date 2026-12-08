---
name: tdd-red
description: test-scenarios로 승인된 테스트 시나리오를 실패하는 NUnit EditMode 테스트로 바꾼다. 시그니처대로 빈 껍데기(stub)를 만들고, 새 테스트가 NotImplementedException으로 실패하는지 확인한다. "/tdd-red fever 1", "피버 이슈 1 실패하는 테스트 만들어 줘", "레드 단계 해 줘" 같은 요청에 쓴다. 구현은 하지 않는다.
---

# 실패하는 테스트 만들기 (tdd-red)

`docs/features/{기능}/issue-{N}.md`의 승인된 시그니처와 테스트 시나리오를 **실패하는 테스트 코드**로 바꾼다. 다음 단계에서 구현을 넣어 이 테스트를 통과시킨다.

```
issue-{N}.md 읽기 → stub 만들기 → 시나리오를 테스트로 → EditMode 전체 실행 → 결과 알리기
```

## 입력

- `$ARGUMENTS`: 기능 이름과 이슈 번호. 기능 이름을 먼저 쓴다. 예: `fever 1`, `attendance 2`
- 기능 이름은 `docs/features/` 아래 폴더 이름이다. 그 폴더가 없으면 있는 기능 폴더를 보여 주고 멈춘다.
- 번호만 받으면(예: `1`) `docs/features/` 아래 기능 폴더가 하나일 때만 그 기능을 쓴다. 여럿이면 있는 기능 폴더를 보여 주고, `/tdd-red {기능} {N}`으로 다시 불러 달라고 알린 뒤 멈춘다.

## 시작 전 확인

아래 가운데 하나라도 아니면 멈추고 알린다.

- `issue-{N}.md`가 있다. 없으면 `/test-scenarios {기능} {N}`을 먼저 하라고 알린다.
- 상태가 「시나리오 승인」이다. 아니면 승인부터 받으라고 알린다.
- 시그니처에 파일 자리가 적혀 있고, 테스트 파일 자리가 정해져 있다. 테스트 파일 자리가 없으면 `Assets/01_Script/Tests/Editor/{기능}/{대상 타입}Tests.cs`를 제안하고 승인을 받는다.

## 지키는 것

- **만드는 것은 테스트 파일과 stub뿐이다.** stub에 구현을 넣지 않는다. 테스트가 통과하게 하려고 stub을 채우지 않는다.
- 씬, 프리팹, ScriptableObject 에셋(`.asset`), 데이터 파일은 만들지 않는다. 테스트에 필요한 SO는 테스트 코드 안에서 `ScriptableObject.CreateInstance`로 만든다.
- 시그니처는 issue-{N}.md에 승인된 그대로 만든다. 테스트를 쓰다 시그니처를 바꿔야 하면 멈추고, 무엇을 왜 바꿔야 하는지 알린다. 몰래 바꾸지 않는다.
- 시나리오에 없는 테스트를 더하지 않는다. 시나리오가 모자라 보이면 알리기만 한다.
- 기존 코드는 stub이 들어갈 자리 말고는 고치지 않는다. 기존 테스트도 고치지 않는다.
- `CLAUDE.md` 코드 규칙과 `.claude/rules/outgame.md`(아웃게임) 또는 `.claude/rules/ingame.md`(인게임)를 따른다.
- 다음 단계(구현)를 스스로 시작하지 않는다. 커밋도 요청이 있을 때만 한다.

## 1단계. issue-{N}.md 읽기

읽는다.

- 시그니처: 파일 자리, 타입, 생성자, 메서드, 프로퍼티, 이벤트, 인스펙터 필드
- 실패하는 경우 표
- 테스트 시나리오: 정상 / 경계 / 예외, `(AC-n)` 태그
- 테스트 파일 자리
- 기존 테스트 모양: `Assets/01_Script/Tests/Editor/Upgrade/UpgradeTests.cs`. 클래스 위 한 줄 주석, 상수, `준비/실행/확인` 주석, 직렬화 전용 필드를 리플렉션으로 넣는 도우미 메서드

「Play로 확인」 섹션은 테스트로 만들지 않는다.

## 2단계. stub 만들기

시그니처의 파일마다 빈 껍데기를 만든다. 목적은 **테스트가 컴파일되게 하는 것**뿐이다.

| 시그니처 | stub |
| --- | --- |
| 생성자, 메서드 | 본문에 `throw new NotImplementedException();`만 둔다 |
| 값을 돌려주는 프로퍼티 | `public int ClaimCount => throw new NotImplementedException();` |
| 이벤트 | `public event Action<...> OnXxxChanged;` 선언만 둔다 |
| 인터페이스 | 시그니처대로 선언만 둔다 |
| 인스펙터 필드, 직렬화 필드 | `[SerializeField] private` 필드 선언만 둔다. 값 계산은 넣지 않는다 |
| enum, 상수 | 시그니처에 적힌 값 그대로 둔다 |

- 파일이 이미 있으면 덮어쓰지 않는다. 읽어 보고, 없는 멤버만 stub으로 더한다. 이미 구현된 멤버는 그대로 둔다.
- 클래스 위에 무엇을 하는 클래스인지 한 줄 한국어 주석을 단다.
- 새로 다는 주석은 마침표 없이 명사형으로 끝낸다. 예: `// 출석 기록과 받기 규칙`, `// 준비: 기록 생성`. 기존 파일의 주석은 고치지 않는다.
- 새 `.cs` 파일의 `.meta`는 Unity가 만든다. 파일을 만든 뒤 Editor가 가져가게 한다(아래 4단계의 재컴파일).

## 3단계. 시나리오를 NUnit 테스트로 바꾸기

시나리오 하나에 `[Test]` 메서드 하나다. 자리는 issue-{N}.md에 적힌 테스트 파일이다.

**이름:** 시나리오의 「조건이면 기대 동작이다」를 밑줄로 이은 한국어 메서드 이름. 기존 테스트처럼 쓴다.

- `- [ ] [경계] AttendanceRecord.TryClaim — 총 횟수 7에서 다음 날 받으면 다음 칸은 1이다`
  → `총_횟수_7에서_다음_날_받으면_다음_칸은_1이다`
- 식별자에 못 쓰는 글자(`·`, `%`, `-`, `.`, 괄호, 쉼표)는 빼거나 말로 바꾼다. `(AC-n)` 태그와 `[정상]` 같은 표시는 이름에 넣지 않는다.
- 이름이 겹치면 조건에 낱말을 더해 구별한다.

**본문:**

```csharp
[Test]
public void 총_횟수_7에서_다음_날_받으면_다음_칸은_1이다()
{
    // 준비: 총 횟수 7, 어제 받은 기록 생성
    AttendanceRecord record = new AttendanceRecord(7, Yesterday);

    // 실행: 오늘 받기 시도
    record.TryClaim(Today);

    // 확인: 다음 칸이 1인지 확인
    Assert.That(record.NextSlot, Is.EqualTo(1));
}
```

- `// 준비:`, `// 실행:`, `// 확인:` 주석을 단다. 예외 테스트처럼 실행과 확인이 한 줄이면 `// 실행·확인:`으로 쓴다.
- 확인은 `Assert.That(..., Is.EqualTo(...))`, `Is.True`, `Is.False`, 예외는 `Assert.Throws<예외타입>(() => ...)`를 쓴다.
- Unity의 NUnit에는 `Assert.Multiple`이 없다. 여러 값을 한 번에 확인해야 하면 값을 목록에 모아 `Assert.That(list, Has.None.Null)`처럼 한 번에 확인한다.
- 시나리오가 말하는 것 하나만 확인한다.
- 날짜·시간은 `DateTime.Now`를 쓰지 않고 상수나 고정 값으로 넘긴다.
- 직렬화 전용 필드는 `UpgradeTests.CreateSpec`처럼 리플렉션 도우미로 넣는다. `CreateInstance`로 만든 SO는 `[TearDown]`에서 `Object.DestroyImmediate`로 지운다.
- 테스트 클래스 위에 한 줄 주석을 단다.

## 4단계. 컴파일하고 EditMode 테스트 모두 돌리기

1. **재컴파일:** Unity Editor가 새 파일을 가져가고 컴파일하게 한다(unity-editor-mcp의 `recompile` → `recompile_status`가 `completed`). Console에 컴파일 오류가 없어야 한다. 오류가 있으면 테스트나 stub의 선언을 고친다. 구현을 넣어 고치지 않는다.
2. **린트:** `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과시킨다.
3. **EditMode 테스트 전체 실행:** Editor가 열려 있으면 Unity CLI로 돌린다.
   - `unity command test run editor --detach`로 job ID를 받는다. `--detach` 없이 기다리면 결과가 와도 시간 초과로 끝날 수 있다.
   - `unity job status <job-id> --json`의 `data.result`에서 테스트마다 `fullName`, `status`, `message`를 읽는다. `state`가 `failed`인 것은 실패한 테스트가 있다는 뜻이다.
   - 재컴파일 직후에는 도메인 리로드 중이라 연결이 안 될 수 있다. 몇 초 뒤 다시 한다.
   - Editor가 닫혀 있으면 `-batchmode -runTests -testPlatform EditMode -testResults <경로>`로 돌린다. 방법은 `unity:unity-cli` 스킬을 참고한다.
4. **결과 판정:**

| 결과 | 할 일 |
| --- | --- |
| 새 테스트가 `NotImplementedException`으로 실패 | 맞다. 이것이 RED다 |
| 예외 테스트가 「기대한 예외 대신 `NotImplementedException`」으로 실패 | 맞다. 구현이 없어 생긴 실패다 |
| 새 테스트가 다른 이유로 실패(잘못된 준비, 널 참조, 리플렉션 필드 이름 틀림) | 테스트를 고치고 다시 돌린다 |
| 새 테스트가 처음부터 통과 | 고치지 말고 왜 통과하는지 찾아 알린다. 예: 시나리오가 이미 있는 코드를 확인함, stub이 아닌 기존 멤버를 부름, 확인이 비어 있음 |
| 기존 테스트가 실패 | stub이나 새 파일이 기존 코드를 깨뜨린 것이다. 원인을 고쳐 기존 테스트를 모두 통과시킨다 |

## 5단계. 결과 알리기

issue-{N}.md의 상태를 「RED 확인」으로 바꾸고, 이렇게 알린다.

```
새 테스트 {N}개 중 {N}개 실패, 기존 테스트 {N}개 통과
```

함께 보일 것:

- 만든 stub 파일과 테스트 파일 경로
- 시나리오와 테스트 메서드 이름 대응(시나리오 수와 테스트 수가 같은지)
- 처음부터 통과한 테스트가 있으면 그 이유
- 고친 테스트가 있으면 무엇을 왜 고쳤는지

그다음 구현 단계로 넘어갈 수 있다고 알리고 멈춘다.
