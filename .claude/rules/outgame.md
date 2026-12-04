---
paths:
  - "Assets/01_Script/Outgame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

# 아웃게임 구조

## 폴더

- 기능(도메인)마다 `Assets/01_Script/Outgame/<기능>/` 폴더를 하나 두고, 그 아래를 계층 번호를 붙인 `2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository` 폴더로 나눈다. 쓰지 않는 계층 폴더는 만들지 않는다.
- 1번 계층인 화면은 `Assets/01_Script/UI/<기능>/`에 둔다. 한 기능의 코드는 이 두 폴더 밖으로 나가지 않는다.

## 다섯 계층

1. **Presentation(UI)**: 화면을 그리고 입력을 받는다. 값은 Manager의 읽기 메서드와 이벤트로 받고, 바꾸는 일은 UseCase에 맡긴다. `Update`에서 값을 읽지 않고, 이벤트가 올 때만 다시 그린다.
2. **UseCase**: 사용자가 하려는 일 하나를 처음부터 끝까지 맡는 일반 클래스다. 가능한지 묻는 메서드와 실행하는 메서드로 나누고, 상태는 들지 않는다.
3. **Manager**: 기능의 현재 상태를 들고 바꾸는 싱글톤이다. 바뀌면 저장하고 이벤트를 한 번 부른다. 어떤 일이 허락되는지는 정하지 않는다.
4. **Domain**: 값과 규칙, 그리고 저장소의 약속이다. Unity와 저장 방법을 모른다.
5. **Repository**: Domain의 저장소 약속을 PlayerPrefs 같은 저장 방법으로 구현한다.

## 참조 방향

- 위에서 아래로만 참조한다: UI → UseCase → Manager → Domain, Repository → Domain. Domain은 아무것도 참조하지 않는다.
- 예외 1: UI는 읽기와 이벤트 구독에 한해 UseCase를 거치지 않고 Manager를 직접 쓴다. 상태를 바꾸는 호출은 UseCase를 거친다.
- 예외 2: Manager는 저장소 약속(인터페이스)만 필드로 들고, 구현 클래스 이름은 `OnAwake`에서 만드는 한 줄에만 쓴다.
- 예외 3: 한 기능이 다른 기능의 값 객체(Domain)를 쓸 수 있다. 다른 기능의 Manager는 UseCase와 UI만 부른다.
- 인게임 코드는 Manager를 불러 쓰되, Domain 값으로 주고받는다.

## 구성 요소

- **값 객체**: Domain에 불변 `readonly struct`로 둔다. 만들 때 잘못된 값을 막고, 연산은 같은 종류끼리만 한다.
- **엔티티**: Domain에 둔다. 종류로 서로를 구별하고, 생성자에서 기획 값과 상태가 말이 되는지 확인한다. 상태를 바꾸는 메서드는 있되, 바깥에는 읽기 전용 약속(`IReadOnly…`)만 내보내 Manager만 바꾸게 한다.
- **저장소**: 약속은 Domain에, 구현은 Repository에 둔다. 약속에는 저장 방법이 나오지 않고, 구현은 일반 클래스이며 저장값이 없으면 기본값을 돌려준다. 저장소를 새로 만들 때는 `add-repository` Skill을 따른다.
- **유스케이스**: UseCase에 둔다. 여러 Manager를 엮어 가능 여부를 정하고 실행하며, 중간에 실패하면 이미 바뀐 상태가 남지 않게 순서를 짠다.

## 화면 규칙

- 재화는 `CurrencyManager`로만 바꾼다. 화면은 `CurrencyManager`의 이벤트를 구독해 바뀔 때만 다시 그리고, `Update`에서 값을 읽지 않는다.
- 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.
