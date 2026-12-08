# 출석체크 설계

원본 기능 정의서: [spec-original.md](spec-original.md)

하루에 한 번 출석 보상을 받는다. 7일 보상을 다 받으면 1일째부터 다시 받는다.

## 규칙

| 항목 | 결정 |
| --- | --- |
| 출석 방식 | 누적 출석. 하루를 빠져도 진행이 유지되고, 7일째 다음은 다시 1일째 |
| 하루 기준 | 기기 현지 시간의 자정(00:00:00 ~ 23:59:59) |
| 시간 되돌리기 | 기기 날짜가 마지막으로 받은 날짜보다 과거면 받을 수 없음 |
| 출석으로 세는 것 | 보상을 받은 날만 셈. 접속만 하고 받지 않은 날은 세지 않음 |
| 자정 처리 | 팝업을 열 때와 받기 버튼을 누를 때 그 순간의 날짜로 판정. 실시간 타이머 없음 |

## 보상

`Assets/07_Data/AttendanceRewardTable.asset`(ScriptableObject)에 7줄로 둔다. 매 주기 같은 표를 쓴다. 7줄이 아니면 오류로 본다.

| 일째 | 재화 | 금액 |
| --- | --- | --- |
| 1 | 골드 | 100 |
| 2 | 골드 | 100 |
| 3 | 젬 | 5 |
| 4 | 골드 | 100 |
| 5 | 골드 | 100 |
| 6 | 젬 | 5 |
| 7 | 젬 | 5 |

칸의 아이콘(`UI_ic_gold`, `UI_ic_gem`)과 금액은 표를 보고 그린다. 프리팹에 적힌 예시 글자는 실행하면 코드가 덮어쓴다.

## 저장

계정(이메일)마다 `PlayerPrefs`에 두 값을 저장한다.

| 키 | 값 | 예 |
| --- | --- | --- |
| `{email}_Attendance_LastClaimDate` | 마지막으로 받은 날짜, `yyyy-MM-dd` 고정 형식 | `2026-12-08` |
| `{email}_Attendance_ClaimCount` | 지금까지 받은 총 횟수 | `9` |

- 다음에 받을 칸: `ClaimCount % 7 + 1`
- 저장값이 없거나 읽을 수 없으면 한 번도 받지 않은 상태(날짜 없음, 0회)로 본다.

## 지급 순서

1. 검사: 오늘 받을 수 있는지, 보상 표에서 오늘 칸의 보상을 읽을 수 있는지
2. 출석 기록(날짜, 횟수) 저장
3. `CurrencyManager.Add`로 재화 지급

두 저장 사이에 앱이 꺼지면 그날 보상 하나를 잃는다. 반대 순서는 중복 지급을 만들어 악용할 수 있으므로 이 순서를 쓴다.

## 화면 흐름

- 로그인 후 GameScene에 들어왔을 때 오늘 받을 보상이 있으면 출석 팝업이 자동으로 열린다. 이미 받은 날에는 열리지 않는다.
- HUD `AttendanceButton`을 누르면 받을 수 있든 없든 언제나 팝업이 열린다.
- 오늘 받을 칸은 `Highlight`로 강조한다. 받은 칸은 `DoneCover`, `Check`로 표시한다.
- `ClaimButton`을 누르면 보상을 받고 연출(`Confetti`, `FxGlow`, `FxRays`)을 재생한 뒤 버튼을 끈다.
- 받지 않고 닫으면 그 접속 동안 자동으로 다시 열리지 않는다. `RedDot`은 켜진 채로 남는다.
- `RedDot`은 오늘 받을 보상이 남아 있을 때만 켠다. 씬에 들어올 때, 보상을 받을 때, 팝업을 닫을 때 갱신한다.

## 코드 배치

| 계층 | 파일 | 하는 일 |
| --- | --- | --- |
| Domain | `Outgame/Attendance/4.Domain/AttendanceRecord` | 받을 수 있는지, 다음 칸, 받은 것 기록. 오늘 날짜를 인자로 받음 |
| Domain | `IReadOnlyAttendanceRecord`, `IAttendanceRepository` | 읽기 전용 약속과 저장소 약속 |
| Domain | `AttendanceRewardTableSO` | 7일 보상 표 |
| Repository | `Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository` | 계정별 저장과 읽기 |
| Manager | `Outgame/Attendance/3.Manager/AttendanceManager` | 기록을 들고 저장하고, 바뀌면 이벤트 |
| UseCase | `Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase` | `CanClaim`과 `Execute` |
| UI | `UI/Attendance/UI_AttendancePopup` | 7칸 그리기, 받기, 연출, 자동 열기 |
| UI | HUD 출석 버튼 | 팝업 열기, `RedDot` |

## 테스트

`Tests/Editor/Attendance`에 `AttendanceRecord` 단위 테스트를 둔다.

- 처음 받기
- 같은 날 두 번 받기
- 날짜를 과거로 되돌린 뒤 받기
- 7일째를 받은 다음 1일째로 돌아가기
- 며칠 빠진 뒤 받기(다음 칸으로 이어짐)

## 범위 밖

- 서버 시간 판정과 서버 저장
- 기기 시간을 앞으로 돌리는 조작 방지
- 주기가 돌 때마다 보상이 커지는 규칙
- 자정에 실시간으로 `RedDot`을 켜는 타이머
