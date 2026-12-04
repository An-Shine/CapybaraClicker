---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 Assets/01_Script/Ingame/Feedback/에 추가한다. 피드백 추가, 타격 시 화면 흔들기, 대미지 숫자 띄우기 같은 요청에 쓴다.
---

# add-feedback

IFeedback을 구현하는 새 피드백 컴포넌트 하나를 추가한다.

## 먼저 읽을 것

- `CLAUDE.md`
- `Assets/01_Script/Ingame/Feedback/`의 `IFeedback.cs`, `FeedbackContainer.cs`, 기존 피드백 파일

## 작업 순서

1. `IFeedback.PlayFeedback`의 매개변수와, 새 연출에 필요한 참조·조절값을 확인한다.
2. Capybara, FeedbackContainer, IFeedback, CurrencyManager, UpgradeManager, 기존 피드백 중 하나라도 바꿔야 하면 **파일을 만들기 전에 멈추고** 이유를 알린다.
3. `Assets/01_Script/Ingame/Feedback/`에 `<이름>Feedback.cs` 하나만 만든다.
4. `dotnet format` 서식 검사를 돌린다. Unity CLI가 연결돼 있으면 다시 컴파일해 Console을 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.

## 구현 규칙

- `PlayFeedback`은 연출만 한다. 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, Capybara, CurrencyManager, UpgradeManager를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 둔다. 고정된 참조는 `Awake`에서 한 번 찾는다.
- 같은 대상에 Tween을 다시 시작하면 이전 Tween을 끊고(`Kill`) 기준값에서 시작한다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. 오류 로그를 남긴다.
- 씬과 프리팹은 건드리지 않는다.
- 코드 규칙(네이밍, 한국어 주석, `private` 표기, 중괄호 새 줄)은 `CLAUDE.md`를 따른다.

## 보고할 것

- 새 파일과 기존 파일 변경 여부 (기존 파일은 바꾸지 않았다고 명시)
- 서식 검사 결과와 Console 확인 여부
- 붙일 오브젝트, 연결할 Inspector 칸, Play에서 볼 동작
