---
name: tdd-auto-loop
description: 기능 이름과 이슈 번호(또는 2-5 같은 범위)를 받아 시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋을 사람에게 묻지 않고 끝까지 돌린다. 단계마다 서브에이전트를 따로 띄우고, 결과는 JSON으로만 받는다. 모호하거나 조건이 어긋나면 STOP하고 issue-{N}.md에 이유를 남긴다. Play 대상 코드는 구현하되, 씬·프리팹 연결과 Play 확인은 사람이 할 목록으로 남긴다. "/tdd-auto-loop fever 1", "/tdd-auto-loop attendance 2-5", "피버 이슈 2~5 자동으로 돌려 줘" 같은 요청에 쓴다.
---

# TDD 자율 루프 (tdd-auto-loop)

이슈를 받아 TDD 이슈 사이클을 **사람에게 묻지 않고** 끝까지 진행한다. 화면을 보는 Play 확인은 하지 않고, 끝날 때 사람이 볼 목록으로 남긴다.

## 사이클

`CLAUDE.md`에 「TDD 이슈 사이클」 절이 있으면 그 순서를 따른다. 없으면 아래 순서를 쓴다.

| 사이클 | 하는 일 | 이 루프에서 |
| --- | --- | --- |
| 1. 시나리오 | `test-scenarios` Skill: 시그니처와 테스트 시나리오 | 한다 |
| 2. Red | `tdd-red` Skill: 실패하는 테스트와 stub | 한다 |
| 3. Green | `tdd-green` Skill: 테스트를 통과시키는 최소 구현 | 한다 |
| 4. 화면 코드 구현 | Play 대상 코드(매니저·유스케이스·UI·저장소) 구현 | **코드는 한다.** 씬·프리팹 연결과 Play로 보기는 목록으로 남긴다 |
| 5. 완료 조건 검증 | `ac-verifier` 에이전트 | 한다 |
| 6. Refactor | `tdd-refactor` Skill | 한다 |
| 7. 커밋 | 이번 이슈 파일만 커밋 | 한다(푸시는 하지 않는다) |

## 입력

- `$ARGUMENTS`: 기능 이름과 이슈 번호. 기능 이름을 먼저 쓴다. 예: `fever 1`, `attendance 2`
- 범위: `fever 2-5`면 2, 3, 4, 5를 한 이슈씩 차례로 돌린다. 한 이슈가 STOP이면 **거기서 멈추고** 다음 이슈로 가지 않는다.
- 기능 이름은 `docs/features/` 아래 폴더 이름이다. 그 폴더가 없으면 STOP한다.
- 번호만 받으면(예: `2`) `docs/features/` 아래 기능 폴더가 하나일 때만 그 기능을 쓴다. 여럿이면 STOP한다(묻지 않는다). stop_reason에 있는 기능 폴더와 `/tdd-auto-loop {기능} {N}` 형식을 적는다.
- 하위 Skill과 에이전트를 부를 때는 언제나 기능 이름을 함께 넘긴다(`"{기능} {N}"`). 번호만 넘기지 않는다.

## 기본 동작

- 각 단계는 Agent(Task) 도구로 **서브에이전트를 따로 띄워** 실행한다. 한 단계에 한 서브에이전트다.
- 사람의 동의 없이 끝까지 간다. 이 세션도 사람에게 묻지 않는다.
- 진행은 단계마다 한 줄로 쓴다. 예:
  ```
  [이슈 2][0 사전 점검] OK
  [이슈 2][시나리오] OK (정상 4, 경계 5, 예외 3)
  [이슈 2][Red] OK (실패 11, 이미 동작 1)
  [이슈 2][Green] OK (2번째 시도)
  [이슈 2][검증] OK (EditMode 4/4, Play 3)
  [이슈 2][Refactor] OK (고침 2, 건너뜀 0)
  [이슈 2][커밋] OK a1b2c3d
  [이슈 3][Green] STOP(3번 실패)
  ```

## 나누어 실행하기

- **이 세션은 코드 본문을 직접 보지 않는다.** `.cs` 파일을 Read하거나 cat하지 않는다. 코드는 서브에이전트만 본다.
- 이 세션이 읽는 것은 `docs/features/{기능}/issues.md`, `issue-{N}.md`, `git status`, 서브에이전트의 JSON뿐이다.
- 완료 조건 검증은 `ac-verifier` 에이전트로 하고, **Green을 한 서브에이전트와 반드시 나눈다.** Green 서브에이전트의 결과 JSON 외에는 검증 서브에이전트에게 넘기지 않는다.
- 서브에이전트는 끝날 때 **결과 JSON 한 블록만** 돌려준다.

## 자율 모드 문구

모든 서브에이전트 요청 끝에 이 문구를 그대로 붙인다.

```
[자율 모드]
- 하위 Skill에서 사람의 승인을 받으라는 곳(⏸)은 스스로 승인한 것으로 보고 통과한다. issue-{N}.md의 상태도 승인된 상태로 바꾼다.
- 사람에게 묻지 마라. 모호하거나 정할 수 없으면 추측하지 말고 status를 "STOP"으로, stop_reason에 이유를 적어 끝낸다.
- 출력은 아래에 정한 JSON 한 블록만 쓴다. 그 밖의 글은 쓰지 않는다. 키를 더하거나 빼지 않는다.
```

## 다시 하기

- **Green만** 최대 3번 띄운다. 1·2번째가 `status: "STOP"`이거나 `failing_after > 0`이면 새 서브에이전트로 다시 한다. 3번째도 그러면 STOP(3번 실패)이다.
- 다른 단계는 **JSON 모양이 틀리면**(파싱 실패, 키 빠짐, 타입 틀림) 같은 요청으로 1번 다시 한다. 또 틀리면 STOP이다.
- 서브에이전트가 `status: "STOP"`을 돌려주면 다시 하지 않는다(Green 제외).

## 0단계. 사전 점검 (이 세션이 직접)

- `issues.md`에 그 이슈 절(`## 이슈 {N}.`)과 「완료 조건」이 있다.
- `git status --short`에 커밋하지 않은 변경이 없다. 하나라도 있으면 STOP이다(이번 이슈 파일만 골라 커밋하려면 시작이 깨끗해야 한다).
- `issue-{N}.md`가 이미 있고 상태가 「REFACTOR 완료」면 이미 끝난 이슈다. STOP이 아니라 「건너뜀」으로 쓰고 다음 이슈로 간다.
- 완료 조건을 「EditMode 테스트」와 「Play로 확인」으로 나눠 센다. EditMode가 0개면 Red와 Green을 건너뛴다(아래 「EditMode 완료 조건이 없는 이슈」).

STOP 조건: 이슈나 완료 조건이 없음, 기능을 정할 수 없음(기능 폴더가 없음, 번호만 받았는데 기능 폴더가 여럿), 커밋하지 않은 변경이 있음

## 1단계. 시나리오

서브에이전트(`general-purpose`) 요청:

```
Skill 도구로 test-scenarios를 "{기능} {N}"으로 불러 그 Skill을 따르라.
- 시그니처 승인과 시나리오 승인을 스스로 통과하고, issue-{N}.md 상태를 「시나리오 승인」으로 둔다.
- 지금 코드로 이미 통과할 시나리오는 시나리오 줄 끝에 「(이미 동작)」을 붙인다. 코드를 읽고 확신할 때만 붙인다.
- 테스트 파일 자리를 issue-{N}.md 머리에 적는다.
{자율 모드 문구}
```

JSON:

```json
{
  "step": "scenario",
  "issue": 2,
  "status": "OK",
  "issue_doc": "docs/features/attendance/issue-2.md",
  "test_file": "Assets/01_Script/Tests/Editor/Attendance/AttendanceRecordTests.cs",
  "signature_files": ["Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs"],
  "scenarios": { "normal": 4, "boundary": 5, "exception": 3 },
  "already_working": ["AttendanceRewardTableSO.TryValidate — 2일째 재화가 99이면 false를 돌려준다"],
  "editmode_acs": ["AC-1", "AC-2"],
  "play_acs": ["AC-3", "AC-4"],
  "stop_reason": null
}
```

STOP 조건:
- 서브에이전트가 STOP
- EditMode 완료 조건이 있는데 시나리오 합계가 5개보다 적다
- `editmode_acs` 가운데 `(AC-n)` 태그가 붙은 시나리오가 하나도 없는 조건이 있다(서브에이전트가 stop_reason으로 알림)
- 시그니처를 PRD와 다르게 정해야 하는데 PRD로 정할 수 없다

## 2단계. Red

서브에이전트(`general-purpose`) 요청:

```
Skill 도구로 tdd-red를 "{기능} {N}"으로 불러 그 Skill을 따르라.
- 새 테스트의 실패 이유를 셋으로 나눠 센다.
  not_implemented: NotImplementedException(구현이 없어서)
  not_doing_yet: 있는 코드가 아직 그 일을 하지 않아서(기대값과 다른 값, 빠진 문구 등)
  other: 컴파일 오류, 테스트 준비 코드의 예외, 잘못된 Assert
- 처음부터 통과한 테스트는 issue-{N}.md에서 「(이미 동작)」 표시가 있는 시나리오인지 맞춰 보고, 표시가 없는 것을 unexpected_pass에 넣는다.
{자율 모드 문구}
```

JSON:

```json
{
  "step": "red",
  "issue": 2,
  "status": "OK",
  "new_tests": 12,
  "failed": { "not_implemented": 9, "not_doing_yet": 2, "other": 0 },
  "other_details": [],
  "passed_from_start": ["표의_2일째_재화가_CurrencyType_범위_밖_값_99이면_false를_돌려준다"],
  "unexpected_pass": [],
  "existing_passed": 55,
  "existing_failed": 0,
  "files_changed": [
    "Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs",
    "Assets/01_Script/Tests/Editor/Attendance/AttendanceRecordTests.cs"
  ],
  "stop_reason": null
}
```

STOP 조건:
- `failed.other`가 1 이상
- `unexpected_pass`가 비어 있지 않다
- `existing_failed`가 1 이상
- `new_tests`가 시나리오 합계(1단계)와 다르다

## 3단계. Green (최대 3번)

서브에이전트(`general-purpose`) 요청:

```
Skill 도구로 tdd-green을 "{기능} {N}"으로 불러 그 Skill을 따르라. 이번이 {k}번째 시도다.
- 테스트 파일은 절대 고치지 않는다. 테스트를 고쳐야만 통과한다고 판단하면 고치지 말고 needs_test_change를 true로 두고 STOP한다.
- 「Play로 확인」 대상 stub은 그대로 둔다.
{자율 모드 문구}
```

JSON:

```json
{
  "step": "green",
  "issue": 2,
  "status": "OK",
  "attempt": 1,
  "failing_before": 11,
  "failing_after": 0,
  "total_passed": 67,
  "needs_test_change": false,
  "test_files_modified": false,
  "remaining_stubs": ["Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs"],
  "files_changed": ["Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs"],
  "stop_reason": null
}
```

STOP 조건:
- 3번 시도해도 `failing_after`가 0이 아니다 → 「STOP(3번 실패)」
- `needs_test_change` 또는 `test_files_modified`가 true(테스트를 고쳐야 통과함)
- 이번 이슈 밖 파일을 바꿨다(`files_changed`가 시그니처 파일 자리 밖)

## 4단계. 화면 코드 구현

「Play로 확인」 완료 조건을 채우는 코드를 서브에이전트가 직접 구현한다. 씬·프리팹·에셋 연결과 Play로 보기는 하지 않고 사람이 할 목록으로 남긴다.

서브에이전트(`general-purpose`) 요청:

```
{기능} 이슈 {N}의 「Play로 확인」 완료 조건을 채우는 코드를 구현하라.
- 읽을 것: docs/features/{기능}/issues.md 이슈 {N}, issue-{N}.md(시그니처, Play로 확인), prd.md, CLAUDE.md, .claude/rules/outgame.md 또는 ingame.md, 앞 이슈에서 만든 같은 기능 코드
- 따를 패턴: Outgame/Upgrade(UpgradeManager, PurchaseUpgradeUseCase, PlayerPrefsUpgradeRepository), UI/Upgrade(UI_UpgradeItem). 저장소를 새로 만들면 add-repository Skill을 따른다.
- 구현 대상: issue-{N}.md 시그니처 가운데 아직 NotImplementedException이거나 없는 매니저·유스케이스·UI·날짜 제공자·저장소, 그리고 Play 완료 조건이 요구하는 화면 동작
- 승인된 public 시그니처는 바꾸지 않는다. 새 public 멤버가 꼭 필요하면 더하고 signature_additions에 적고, issue-{N}.md 시그니처 절에 덧붙인다.
- 테스트 파일, 씬, 프리팹, 에셋(.asset), Assets/04_Animation은 고치지 않는다. 프리팹의 자식 이름은 그대로 쓰고, UI를 코드로 새로 만들지 않는다.
- 같은 기능 폴더(Assets/01_Script/Outgame/{기능}, Assets/01_Script/UI/{기능}) 밖은 고치지 않는다. 꼭 필요하면 STOP한다.
- 끝나면 재컴파일(오류 0), 린트(dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn), EditMode 테스트 전체 실행(실패 0)을 한다.
- editor_wiring에 사람이 Editor에서 할 일을 순서대로 한 줄씩 적는다. 예: "UI_AttendancePopup 프리팹의 UI_AttendancePopup 컴포넌트 _claimButton 칸에 Window/ClaimButton을 끌어 넣는다"
{자율 모드 문구}
```

JSON:

```json
{
  "step": "play_impl",
  "issue": 2,
  "status": "OK",
  "implemented": ["ClaimAttendanceUseCase.Execute", "UI_AttendancePopup 받기 버튼"],
  "signature_additions": [],
  "files_changed": ["Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs"],
  "editor_wiring": ["..."],
  "tests_passed": 83,
  "tests_failed": 0,
  "stop_reason": null
}
```

STOP 조건:
- `tests_failed`가 1 이상, 컴파일 오류, 린트 실패
- 테스트 파일, 씬, 프리팹, 에셋이나 기능 폴더 밖 파일을 바꿨다
- 승인된 public 시그니처를 바꿨다

Play 완료 조건(`play_acs`)과 `editor_wiring`은 「Play로 확인」 목록에 모아 둔다.

## 5단계. 완료 조건 검증

서브에이전트(`ac-verifier`) 요청. Green 서브에이전트와 다른 새 서브에이전트여야 한다.

```
{기능} 이슈 {N}을 검증하라. 너의 정의대로 검증하되, 출력은 아래 JSON 한 블록만 쓴다.
verdict: EditMode 조건은 met / partial / unmet, Play 조건은 code_present / code_missing.
Play 조건은 4단계에서 구현됐어야 한다. 코드가 그 조건의 뜻을 하는지 보고, play_check에 사람이 Play에서 볼 것을 한 줄로 적는다.
{자율 모드 문구}
```

JSON:

```json
{
  "step": "verify",
  "issue": 2,
  "status": "OK",
  "acs": [
    { "id": "AC-1", "kind": "EditMode", "verdict": "met", "evidence": "AttendanceRecordTests.같은_날_두_번_받으면_false를_돌려준다 / AttendanceRecord.cs:41", "play_check": null },
    { "id": "AC-3", "kind": "Play", "verdict": "code_present", "evidence": "UI_AttendancePopup.cs:58 받기 버튼 → ClaimAttendanceUseCase.Execute", "play_check": "받기 버튼을 누르면 오늘 칸에 체크가 켜지는지 본다" }
  ],
  "boundary_gaps": [],
  "suggested_scenarios": [],
  "stop_reason": null
}
```

STOP 조건:
- EditMode 조건 가운데 `partial`이나 `unmet`이 하나라도 있다(「완료 조건이 충족되지 않는다」). `suggested_scenarios`를 STOP 절에 함께 적는다.
- `acs`에 issues.md의 완료 조건이 빠졌다
- Play 조건 가운데 `code_missing`이 하나라도 있다(4단계가 빠뜨림)

## 6단계. Refactor

서브에이전트(`general-purpose`) 요청:

```
Skill 도구로 tdd-refactor를 "{기능} {N}"으로 불러 그 Skill을 따르라.
- 고칠 목록 승인은 스스로 통과한다. 단, 동작이 바뀔 수 있는 항목과 시그니처·직렬화 필드 이름 변경은 고치지 않고 skipped로 둔다.
{자율 모드 문구}
```

JSON:

```json
{
  "step": "refactor",
  "issue": 2,
  "status": "OK",
  "tests_before": 67,
  "tests_after": 67,
  "items": [
    { "id": "R1", "kind": "중복", "result": "fixed", "note": "reward 지역 변수로 한 번 읽음" },
    { "id": "R2", "kind": "이름", "result": "skipped", "note": "직렬화 필드 이름이라 건너뜀" }
  ],
  "untested_files_changed": ["Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs"],
  "files_changed": ["Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs"],
  "stop_reason": null
}
```

STOP 조건:
- `tests_after`가 `tests_before`와 다르거나, 리팩터 뒤 테스트가 깨진 채 되돌리지 못했다
- 테스트 파일이나 이슈 밖 파일을 바꿨다

`untested_files_changed`가 있으면 그 화면 동작을 「Play로 확인」 목록에 「리팩터 뒤 다시 볼 것」으로 더한다.

## 7단계. 커밋 (이 세션이 직접)

- 1·2·3·4·6단계 JSON의 `signature_files`, `test_file`, `files_changed`를 합친 파일과 각 `.meta`, `issue-{N}.md`만 `git add`한다. `git add .`나 `-A`는 쓰지 않는다.
- `git status --short`에 그 밖의 변경이 남아 있으면 커밋하지 않고 STOP한다(이번 이슈 밖 파일이 바뀐 것이다).
- 메시지: `feat: {기능 이름} 이슈 {N} {이슈 제목}`. {기능 이름}은 사람이 읽는 이름이다(예: attendance → 출석, fever → 피버). `prd.md` 제목에서 가져온다. 본문에 단계별 결과 한 줄씩과 Co-Authored-By 줄을 붙인다.
- 푸시하지 않는다.

STOP 조건: 커밋할 파일 밖의 변경이 남아 있음, 커밋 실패(훅 실패 포함, `--no-verify` 금지)

## EditMode 완료 조건이 없는 이슈

- 1단계(시나리오)에서 시그니처만 정하고 시나리오 수 STOP 조건은 보지 않는다.
- 2·3단계를 건너뛰고 `[Red] 건너뜀(EditMode 조건 없음)`, `[Green] 건너뜀`으로 쓴다.
- 5단계 검증은 Play 조건의 `play_check`만 받는다.
- 4단계(화면 코드 구현)는 그대로 한다. 모든 완료 조건을 「Play로 확인」 목록에 남긴다.

## STOP일 때

- `issue-{N}.md` 끝에 아래 절을 덧붙인다(파일이 없으면 만든다). 이 세션이 쓴다.
  ```markdown
  ## 자율 루프 STOP

  - 단계: Green
  - 이유: 3번 시도해도 실패 2개가 남음(같은_날_두_번_받으면_false를_돌려준다 외 1개)
  - 마지막 JSON: (그 단계의 JSON 그대로)
  - 남은 변경: 커밋하지 않음. git status 목록
  ```
- 커밋하지 않고, 사람에게 묻지 않고 끝낸다. 범위 실행이면 다음 이슈로 가지 않는다.

## 끝날 때

이슈마다 `issue-{N}.md` 끝에 「자율 루프 결과」 절을 쓰고, 같은 내용을 마지막 응답으로 보인다.

```markdown
## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | |
| 시나리오 | OK | 정상 4, 경계 5, 예외 3, 이미 동작 1 |
| Red | OK | 새 테스트 12개 중 11개 실패(구현 없음 9, 아직 안 함 2) |
| Green | OK | 2번째 시도, 실패 11 → 0 |
| 화면 코드 | OK | 구현 3, 시그니처 추가 0 |
| 검증 | OK | EditMode 4/4 충족, Play 3개 |
| Refactor | OK | 고침 2, 건너뜀 1 |
| 커밋 | OK | a1b2c3d |

### Editor 연결 (사람이 할 일)

1. (4단계 editor_wiring을 순서대로)

### Play로 확인

- [ ] (AC-3) 받기 버튼을 누르면 오늘 칸에 체크가 켜지는지 본다
- [ ] (리팩터 뒤 다시 볼 것) 출석 버튼 → 팝업 → 7칸 아이콘과 금액
```

범위 실행이면 마지막 응답에 이슈별 한 줄 요약(OK / STOP 단계)을 먼저 쓰고, 그 아래에 이슈마다 위 표를 둔다.
