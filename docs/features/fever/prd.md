# 피버 모드 PRD

- 기준 문서: [spec.md](spec.md) (확정 스펙), [spec-original.md](spec-original.md) (기능 정의서)

## 1. 개요

### 목표

카피바라를 열심히 누른 보상으로 잠깐 대미지를 두 배로 만들어, 누르는 손맛과 골드 버는 속도를 함께 올린다.

### 핵심 흐름

1. 플레이어가 카피바라를 손으로 누를 때마다 피버 게이지가 한 칸 찬다.
2. 30칸이 차면 피버가 시작된다. 「FEVER MODE」 배너가 켜지고, 게이지 그림이 피버용으로 바뀌며 글자는 `MAX!`가 된다.
3. 피버 10초 동안 손 클릭과 오리 자동 공격의 대미지가 모두 두 배가 된다. 게이지는 남은 시간만큼 줄어든다.
4. 10초가 지나면 배너가 꺼지고 게이지는 0%로 돌아간다.

### 규칙 요약

- 손 클릭만 게이지를 채운다. 피버 중 클릭은 채우지 않는다.
- 게이지를 채운 클릭은 평소 대미지, 그다음 대미지부터 두 배다.
- 게이지는 줄어들지 않고, 저장하지 않는다.
- 피버 시간은 게임 시간으로 잰다.
- 기획 값(클릭 수, 피버 시간, 배율)은 SO 표에 두고 게임 시작 때 검사한다.

## 2. 사용자 스토리

| # | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| 1 | 플레이어로서, 누를수록 게이지가 차는 것을 보고 싶다. | 손 클릭 한 번마다 게이지와 `N%`가 오른다. 오리 공격으로는 오르지 않는다 |
| 2 | 플레이어로서, 게이지를 채우면 피버가 시작되는 것을 알고 싶다. | 30번째 클릭에서 배너가 켜지고 게이지 그림이 바뀌며 `MAX!`가 뜬다 |
| 3 | 플레이어로서, 피버 동안 더 많은 골드를 벌고 싶다. | 피버 동안 손과 오리의 대미지 숫자와 골드 증가가 두 배다 |
| 4 | 플레이어로서, 피버가 언제 끝나는지 알고 싶다. | 피버 동안 게이지가 남은 시간에 맞춰 줄고, 끝나면 배너가 꺼지고 0%가 된다 |
| 5 | 기획자로서, 클릭 수·피버 시간·배율을 코드 없이 바꾸고 싶다. | SO 표의 값을 바꾸면 Play에 그대로 반영된다 |
| 6 | 기획자로서, 잘못 넣은 기획 값을 바로 알고 싶다. | 클릭 수 0 이하, 시간 0 이하, 배율 1 이하면 시작할 때 어느 값이 틀렸는지 오류가 뜬다 |

## 3. 기술 결정

### ADR-1. 게이지를 채우는 클릭: 손 클릭만

- **Context:** 정의서는 "카피바라를 누를 때마다" 게이지가 찬다고 했다. 대미지는 손 클릭(`ClickType.Manual`)과 오리 자동 공격(`ClickType.Auto`) 두 곳에서 온다.
- **Decision:** `ClickType.Manual`인 클릭만 게이지를 한 칸 채운다. 판정은 `FeverFeedback`이 `ClickInfo.ClickType`으로 한다(ADR-11).
- **Alternatives:**
  - 손과 오리 모두: 방치만으로 피버가 와서 누를 이유가 약해진다.
  - 오리는 덜 채움: 기획 값이 하나 늘고, 정의서에 근거가 없다.
- **Consequences:** 좋은 점: 피버가 손맛의 보상으로 남고, 이미 있는 `ClickType`만으로 가른다. 단점: 오리 업그레이드에 투자한 플레이어는 피버를 더 자주 볼 수 없다.

### ADR-2. 두 배가 되는 대미지: 손 클릭과 오리 자동 공격 모두

- **Context:** 정의서는 "피버 모드 동안 대미지가 두 배"라고만 했다. 모든 대미지는 `Capybara.Hit` 한 곳으로 들어온다.
- **Decision:** 피버 동안 `Capybara.Hit`에 들어오는 모든 대미지에 배율을 곱한다. 종류를 가리지 않는다.
- **Alternatives:**
  - 손 클릭만 두 배: `ClickType`마다 분기가 생기고, 정의서 문장보다 좁아진다.
- **Consequences:** 좋은 점: 예외 없는 규칙이고, 대미지 숫자가 손과 오리 모두 두 배로 떠서 피버가 눈에 띈다. 단점: 오리 자동 공격도 두 배라, 배율을 키우면 방치 수익도 함께 커진다.

### ADR-3. 기획 값: 30번 클릭, 10초, 배율 2를 SO 표에

- **Context:** 정의서는 클릭 수와 피버 시간을 정하지 않았다. 기획 값은 `Assets/07_Data`의 SO에 두는 것이 프로젝트 방식이다(`UpgradeSpecTable`, `AttendanceRewardTable`).
- **Decision:** `FeverSpecTableSO`에 `_clicksToFever = 30`, `_duration = 10`(초), `_damageMultiplier = 2`를 두고, 에셋은 `Assets/07_Data/FeverSpecTable.asset`이다. `FeverManager`가 인스펙터로 받는다.
- **Alternatives:**
  - 30·5초, 100·15초: 인터뷰에서 30번, 10초로 정했다.
  - 코드 상수: 기획자가 코드 없이 바꿀 수 없다.
- **Consequences:** 좋은 점: Play에서 손맛을 보며 에셋만 바꾸면 된다. 단점: 에셋 연결이 빠지면 시작할 때 오류가 난다(ADR-10). TODO: 30번과 10초가 알맞은지 — Play로 손맛을 본 뒤에만 정할 수 있다.

### ADR-4. 게이지 감소: 없음

- **Context:** 정의서에 줄어든다는 말이 없다. `CLAUDE.md`는 요청에 없는 기능을 더하지 않게 한다.
- **Decision:** 피버가 아닐 때 게이지는 시간이 지나도 줄지 않는다. 다음 손 클릭은 남은 칸에서 이어서 채운다.
- **Alternatives:**
  - 잠시 안 누르면 천천히 감소: 매 프레임 시간을 재는 규칙과 기획 값 두 개, Play 확인이 늘어난다.
- **Consequences:** 좋은 점: 게이지는 클릭으로만 바뀌어 규칙이 단순하다. 단점: 띄엄띄엄 눌러도 결국 피버가 온다.

### ADR-5. 피버 중 클릭: 게이지를 채우지 않음

- **Context:** 정의서는 "피버 모드가 끝나면 게이지가 빈다"고 했다. 피버 동안 게이지는 남은 시간을 보여 준다(ADR-6).
- **Decision:** 피버가 시작되면 찬 칸 수를 0으로 비운다. 피버 동안 `Fever.AddClick()`은 칸을 채우지 않고 `false`를 돌려준다. 피버가 끝나면 0칸에서 다시 시작한다.
- **Alternatives:**
  - 다음 피버용으로 쌓음: 정의서와 어긋나고 피버가 연달아 이어질 수 있다.
- **Consequences:** 좋은 점: 게이지 하나가 피버 전에는 칸 수, 피버 중에는 남은 시간을 겹치지 않게 보여 준다. 단점: 피버 중에 열심히 누른 것이 다음 피버에 도움이 되지 않는다.

### ADR-6. 피버 중 화면: 피버용 Fill이 남은 시간만큼 줄고 `MAX!`

- **Context:** `UI_FeverGauge` 프리팹에는 `Gauge/Fill`(Filled 이미지), `Percent`(예시 `0%`), 꺼진 `Banner`(「FEVER MODE」)가 있고, 평소용 `Main_FeverGaugeFill`과 피버용 `FeverGaugeFill_Fever` 스프라이트가 있다. Animator는 없다.
- **Decision:**
  - 평소: `Fill.sprite`는 평소 그림, `fillAmount`는 찬 칸 수 / 클릭 수, `Percent`는 그 비율을 내림한 `N%`, `Banner`는 꺼짐
  - 피버 시작과 피버 동안: `Banner` 켜짐, `Fill.sprite`는 `FeverGaugeFill_Fever`, `fillAmount`는 남은 시간 비율(1 → 0), `Percent`는 `MAX!`
  - 피버 끝: 평소 상태로 돌아가 0%
  - 화면은 `FeverManager.OnFeverChanged`가 올 때만 다시 그리고 `Update`에서 읽지 않는다. 그래서 매니저가 피버 동안 매 프레임 이벤트를 낸다(ADR-11).
- **Alternatives:**
  - 100%로 멈춤: 끝나는 때를 알 수 없다.
  - 스프라이트를 바꾸지 않음: 이미 있는 피버용 그림을 쓰지 않는다.
  - 피버 동안 `Percent`에 남은 비율 표시: 인터뷰에서 `MAX!`로 정했다.
- **Consequences:** 좋은 점: 끝나는 때가 보여 더 누르게 되고, 에셋을 그대로 쓴다. 단점: 피버 10초 동안 매 프레임 이벤트와 다시 그리기가 일어난다.

### ADR-7. 저장: 하지 않음

- **Context:** 정의서에 저장 이야기가 없고, 30번이면 금방 찬다.
- **Decision:** 게이지와 피버 상태는 저장하지 않는다. 저장소(Repository) 계층을 만들지 않는다. `FeverManager`가 GameScene에서 만들어질 때마다 0칸, 피버 아님으로 시작한다.
- **Alternatives:**
  - 게이지만 계정별 저장: 저장소, 키 규칙, 깨진 값 처리, 계정 전환 확인이 늘어난다.
- **Consequences:** 좋은 점: 로그인·계정과 무관해 코드와 확인이 적다. 단점: 29칸에서 게임을 끄면 다음에 0칸부터다.

### ADR-8. 피버 시간의 시계: 게임 시간

- **Context:** 앱이 백그라운드에 갈 수 있다. `AutoClicker`는 `Time.deltaTime`으로 시간을 잰다. 저장하지 않으므로 실제 시각을 기억할 곳이 없다(ADR-7).
- **Decision:** `FeverManager.Update`가 `Time.deltaTime`을 `Fever.Tick(deltaTime)`에 넘긴다. 앱이 멈춘 동안은 줄지 않는다.
- **Alternatives:**
  - 실제 시간: 앱 밖에 있는 동안 피버가 흘러가 플레이어가 손해를 본다.
- **Consequences:** 좋은 점: 피버 동안 오리 공격 횟수와 시간이 어긋나지 않고, `Tick`에 시간을 넘기므로 EditMode로 테스트할 수 있다. 단점: `Time.timeScale`을 바꾸는 기능이 생기면 피버 시간도 함께 바뀐다.

### ADR-9. 피버 시작 시점: 게이지를 채운 클릭 다음 대미지부터

- **Context:** 한 클릭 안에서 골드 반영과 게이지 채우기 중 무엇이 먼저인지 정해야 한다.
- **Decision:** `Capybara.Hit`는 배율을 곱해 골드를 먼저 올리고, 그다음 연출을 재생한다. 게이지를 채우는 `FeverFeedback`은 연출이므로 골드 반영 뒤에 불린다. 따라서 30번째 클릭은 평소 대미지이고, 그 클릭이 피버를 켠 뒤의 대미지부터 배율이 곱해진다.
- **Alternatives:**
  - 30번째 클릭부터 두 배: 게이지를 먼저 채워야 해서 `Hit` 안의 순서를 바꾸거나 따로 미리 묻는 코드가 필요하다.
- **Consequences:** 좋은 점: 순서가 한 방향이라 한 클릭 안에서 배율이 바뀌지 않는다. 단점: 30번째 클릭의 대미지 숫자는 평소 값으로 뜬다. 이 순서는 `FeedbackContainer`가 골드 반영 뒤에 불린다는 사실에 기대므로 `Capybara.Hit`의 순서를 바꾸면 깨진다.

### ADR-10. 기획 값 검사: 시작 때 검사하고 오류로 멈춤

- **Context:** 클릭 수 0이면 매 클릭이 피버, 시간 0이면 피버가 곧바로 끝나는 식으로 잘못된 값이 이상한 동작을 만든다. 출석 보상 표는 `TryValidate(out string error)`로 검사한다.
- **Decision:** `FeverSpecTableSO.TryValidate(out string error)`를 둔다. 클릭 수 0 이하, 피버 시간 0 이하이거나 유한하지 않음, 배율 1 이하이거나 유한하지 않음이면 `false`와 어느 값이 왜 틀렸는지 담은 문구를 돌려준다. `FeverManager.OnAwake`는 표가 없으면, 검사가 실패하면 `InvalidOperationException`을 던진다. `Fever` 생성자도 같은 값을 `ArgumentOutOfRangeException`으로 막는다.
- **Alternatives:**
  - 경고만 남기고 기본값: 기획자가 경고를 놓치면 잘못된 값으로 계속 돈다.
- **Consequences:** 좋은 점: 출석과 같은 모양이고 규칙이 EditMode로 확인된다. 단점: 값 하나만 틀려도 GameScene이 시작하지 못한다.

### ADR-11. 코드 구조: 파일, 폴더, 이름 구성

- **Context:** 상태를 다루는 기존 방식은 엔티티와 `IReadOnly…`(Upgrade, 출석 기록), 불변 값 객체 교체(Currency), 서비스 위임(Account의 `IAuthService`) 세 가지다. 인게임 규칙상 골드를 올리는 곳은 `Capybara.Hit` 하나이고, 연출은 `IFeedback`으로 더한다. 화면은 `Update`에서 값을 읽지 않는다.
- **Decision:** 엔티티와 `IReadOnlyFever`(안 1)로 한다.
  - `Fever`가 찬 칸 수, 피버 여부, 남은 시간을 들고 `AddClick()`과 `Tick(deltaTime)`으로 바뀐다. 바깥에는 `IReadOnlyFever`만 보인다.
  - `FeverManager`가 `Fever`를 들고, `AddClick()`이 상태를 바꿨을 때와 `Update`의 `Tick`이 상태를 바꿨을 때 `OnFeverChanged(IReadOnlyFever)`를 한 번 낸다. `DamageMultiplier`(피버면 배율, 아니면 1)를 읽기로 내보낸다.
  - 대미지: `Capybara.Hit`가 `clickInfo.Damage × FeverManager.Instance.DamageMultiplier`로 골드를 올리고, 곱한 대미지를 담은 새 `ClickInfo`로 연출을 재생한다.
  - 게이지 채우기: `FeverFeedback`(`IFeedback`)이 `ClickType.Manual`이면 `FeverManager.Instance.AddClick()`을 부른다. 인게임 코드가 매니저를 직접 부르는 것이므로 유스케이스는 두지 않는다.
  - 화면: `UI_FeverGauge`가 `OnFeverChanged`를 구독해 다시 그린다.

| 계층 | 경로 | 파일 | 하는 일 |
| --- | --- | --- | --- |
| Domain | `Assets/01_Script/Outgame/Fever/4.Domain/` | `Fever.cs` | 칸 채우기, 피버 시작, 시간 흐름, 끝나면 0칸 |
| Domain | 같은 곳 | `IReadOnlyFever.cs` | `Charge`, `ChargeRatio`, `IsActive`, `RemainingRatio`, `DamageMultiplier` 읽기 약속 |
| Domain | 같은 곳 | `FeverSpecTableSO.cs` | 클릭 수, 피버 시간, 배율과 `TryValidate` |
| Manager | `Assets/01_Script/Outgame/Fever/3.Manager/` | `FeverManager.cs` | `Fever`를 들고 시간을 흘리고 `OnFeverChanged`를 냄 |
| Ingame | `Assets/01_Script/Ingame/Capybara/` | `Capybara.cs`(수정) | `Hit`에서 배율 곱하기 |
| Ingame | `Assets/01_Script/Ingame/Feedback/` | `FeverFeedback.cs` | 손 클릭이면 `AddClick()` |
| UI | `Assets/01_Script/UI/Fever/` | `UI_FeverGauge.cs` | Fill 그림·양, `Percent`, `Banner`를 다시 그림 |
| 데이터 | `Assets/07_Data/` | `FeverSpecTable.asset` | 30, 10, 2 |
| 테스트 | `Assets/01_Script/Tests/Editor/Fever/` | `FeverTests.cs`, `FeverSpecTableTests.cs` | `Fever` 규칙과 표 검사 |

- **Alternatives:**
  - 불변 값 객체 교체(안 2): 매 프레임 새 값을 만들고 비교하는 코드가 매니저에 생기고, 시간이 흐르는 상태에 처음 쓰는 모양이다.
  - 서비스 위임(안 3): 바꿔 끼울 구현이 없는데 인터페이스만 늘어난다.
  - 배율을 `Clicker`·`AutoClicker`에서 곱함: 인게임 코드가 파워를 계산하지 않는다는 규칙과 어긋나고 두 곳을 고쳐야 한다.
  - 게이지를 `Capybara.Hit` 안에서 채움: 순서를 지키려면 `Hit`이 매니저를 두 번 부르고, 연출로 더하는 규칙과도 멀어진다.
- **Consequences:** 좋은 점: 출석·업그레이드와 모양이 같고, 규칙이 모두 `Fever`에 있어 EditMode로 확인된다. `Capybara`의 연출 쪽(`FeedbackContainer`, `IFeedback`)은 고치지 않는다. 단점: `Capybara.Hit`가 `FeverManager`를 알게 되어, 피버 매니저가 없는 씬에서는 `Hit`가 동작하지 않는다. `FeverFeedback`을 Capybara 프리팹에 붙이는 Editor 작업이 필요하다.

### ADR-12. 확인 방법: 규칙과 표 검사는 EditMode, 화면과 Unity 콜백은 Play

- **Context:** 이 프로젝트의 자동 테스트는 `Assets/01_Script/Tests/Editor`의 EditMode뿐이다.
- **Decision:**
  - EditMode: `Fever`(칸 채우기, 피버 시작, 피버 중 클릭, 배율, `Tick`의 시간 흐름과 끝, 남은 시간 비율, 생성자가 막는 값), `FeverSpecTableSO.TryValidate`
  - Play로 확인: `FeverManager`(시작 검사, `Update`, 이벤트), `Capybara.Hit`의 배율, `FeverFeedback`, `UI_FeverGauge`의 그림·글자·배너
- **Alternatives:**
  - PlayMode 자동 테스트: 이 프로젝트에 없다.
- **Consequences:** 좋은 점: 규칙은 빠르게 반복 확인된다. 단점: 대미지 두 배와 게이지 화면은 사람이 Play에서 봐야 한다.

## 4. Out of Scope

이번 피버 모드에서 만들지 않는다. 구현하다 필요해 보여도 더하지 않고, 필요하면 새 기획으로 다룬다.

| 묶음 | 만들지 않는 것 | 근거 |
| --- | --- | --- |
| 연출·손맛 | 피버 시작 순간의 화면 흔들림, 사운드, 꽃가루 | 정의서는 배너만 말한다(ADR-6) |
| 연출·손맛 | 피버 중 카피바라 색·크기 변화, 대미지 숫자 색 변화 | 두 배는 대미지 숫자 값으로 보인다(ADR-2) |
| 연출·손맛 | 피버 BGM 바꾸기, 배너 깜빡임 같은 애니메이션 | 프리팹에 Animator가 없고, 연출은 켜고 끄기와 Fill뿐이다(ADR-6) |
| 표시 | 남은 초 숫자, `x2` 같은 배율 표시 | 남은 시간은 게이지 양으로 보인다(ADR-6) |
| 표시 | 피버 중 `Icon` 그림 바꾸기 | 프리팹에 자리는 있지만 정의가 없다. `Icon`은 건드리지 않는다 |
| 규칙 확장 | 업그레이드로 피버 시간·배율 올리기 | 기획 값은 SO 표의 고정 값이다(ADR-3) |
| 규칙 확장 | 피버 중 클릭으로 시간 연장 | 피버 중 클릭은 게이지에 영향이 없다(ADR-5) |
| 규칙 확장 | 게이지 자연 감소, 오리 자동 공격으로 게이지 채우기 | ADR-1, ADR-4 |
| 안정성·저장 | 게이지·피버 저장, 앱을 끌 때 피버 처리 | ADR-7 |
| 개발 편의 | 게이지를 바로 채우는 디버그 버튼·치트 | 30번 누르기와 10초는 Play에서 바로 확인된다 |
| 운영 | 피버 횟수 기록과 통계 | `CLAUDE.md`가 통계 화면을 범위 밖으로 둔다 |

### 범위 안이지만 헷갈리기 쉬운 것

- **`Capybara.Hit` 수정:** `.claude/rules/ingame.md`는 새 연출 때문에 `Capybara`, `FeedbackContainer`, `IFeedback`을 고치지 않게 한다. 피버는 연출이 아니라 대미지 규칙이므로 `Hit`에서 배율을 곱하는 한 곳만 고친다(ADR-11). 연출 쪽 세 파일과 `Hit`의 순서(골드 반영 → 연출)는 고치지 않는다(ADR-9).
- **`FeverFeedback`:** 연출(`IFeedback`) 자리에 붙지만 화면 연출을 하지 않고 게이지만 채운다(ADR-11).

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 피버 게이지 | 손 클릭으로 차는 칸. 가득 차면 피버가 시작된다 | `Fever.Charge`, `ChargeRatio` |
| 피버 모드 | 대미지가 배율만큼 커지는 짧은 시간 | `Fever.IsActive`, `RemainingRatio` |
| 피버 | 게이지와 피버 모드를 함께 든 상태 | `Fever`, `IReadOnlyFever`, `FeverManager` |
| 배율 | 피버 동안 대미지에 곱하는 수 | `DamageMultiplier` |
| 피버 기획 값 표 | 클릭 수, 피버 시간, 배율을 담은 SO | `FeverSpecTableSO` |
| 피버 연출 | 손 클릭을 게이지에 넣는 연출 컴포넌트 | `FeverFeedback` |
