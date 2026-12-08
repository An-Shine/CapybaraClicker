# 이슈 3. 껐다 켜도 계정별 출석 상태 이어가기

- 기준: [issues.md](issues.md) 이슈 3, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: 없음
- 이슈 1, 2에서 승인된 타입은 다시 정하지 않고, 이번 이슈에서 더하는 것만 정한다.

## 시그니처

이 이슈는 EditMode 완료 조건이 없다(ADR-10). 아래 타입은 모두 Play로만 확인한다.

```csharp
// Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs
// 출석의 원시 값(총 횟수, 마지막으로 받은 날짜)을 읽고 쓰는 저장소의 약속, 저장 방법은 구현이 정함
public interface IAttendanceRepository
{
    int LoadClaimCount();                       // 없거나 읽을 수 없으면 0
    DateTime? LoadLastClaimDate();              // 없거나 읽을 수 없으면 null
    void Save(int claimCount, DateTime lastClaimDate);
}
```

```csharp
// Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs
// 출석 값을 계정(이메일)별로 PlayerPrefs에 저장하고 읽는 저장소 클래스
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public PlayerPrefsAttendanceRepository(string email);

    public int LoadClaimCount();                // 키 {email}_Attendance_ClaimCount, 정수가 아니면 0
    public DateTime? LoadLastClaimDate();       // 키 {email}_Attendance_LastClaimDate, yyyy-MM-dd(InvariantCulture)가 아니면 null
    public void Save(int claimCount, DateTime lastClaimDate);   // 두 값을 쓰고 PlayerPrefs.Save
}
```

```csharp
// Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs (변경분)
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // private IAttendanceRepository _repository;   // 추가
    // OnAwake: 로그인 확인 뒤 new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email),
    //          읽은 값으로 new AttendanceRecord(count, date), 엔티티가 막는 값(음수 횟수)이면 new AttendanceRecord(0, null)
    // TryClaim: 기록 갱신 성공 뒤 _repository.Save(...)를 먼저 하고 OnAttendanceChanged를 부름
    // 공개 멤버 변화 없음
}
```

`AttendanceRecord`, `ClaimAttendanceUseCase`(순서는 이미 기록 저장 후 재화 지급), `UI_AttendancePopup`은 바뀌지 않는다.

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `LoadClaimCount()` | 키 없음, 숫자가 아닌 값 | `0` |
| `LoadLastClaimDate()` | 키 없음, 형식이 틀린 값 | `null` |
| `AttendanceManager.OnAwake` | 저장된 총 횟수가 음수 | 한 번도 받지 않은 상태(0, 날짜 없음)로 시작 |
| `AttendanceManager.OnAwake` | 이메일이 없어 로그인 씬을 여는 경우 | 저장소를 만들지 않음(`Email`을 읽지 않음) |
| `AttendanceManager.TryClaim` | `Record.CanClaim`이 `false` | `false`, 저장 안 함, 이벤트 안 부름 |

- PRD와 다르게 정한 것: 없음.
- PRD에 없어 새로 만든 이름: `IAttendanceRepository`의 `LoadClaimCount`, `LoadLastClaimDate`, `Save`(PRD는 파일 이름만 정함).
- EditMode 대상: 없음. Play: 저장소, 매니저 변경분.

## 테스트 시나리오

없음(EditMode 완료 조건 없음).

## Play로 확인

issues.md 이슈 3의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] Given 오늘 보상을 받은 계정, When 게임을 끄고 다시 켜 같은 계정으로 들어와 팝업을 열면, Then 받은 칸이 체크돼 있고 `ClaimButton`이 꺼져 있다. (AC-1)
- [ ] Given 어제 2일째까지 받은 계정, When 기기 날짜를 하루 뒤로 바꾸고 들어와 팝업을 열면, Then 3일째 칸이 강조되고 받을 수 있다. (AC-2)
- [ ] Given A 계정이 오늘 받은 상태, When B 계정으로 처음 들어와 팝업을 열면, Then B는 1일째 칸이 강조되고 받을 수 있다. (AC-3)
- [ ] Given 저장된 총 횟수 값을 숫자가 아닌 값으로 바꾼 상태, When 들어와 팝업을 열면, Then 오류 없이 1일째 칸부터 시작한다. (AC-4)
- [ ] Given `CurrencyManager.Add`에 중단점을 건 상태, When `ClaimButton`을 누르고 중단점에서 Play를 멈춘 뒤 다시 들어와 팝업을 열면, Then 오늘 칸은 받음으로 표시되고 `ClaimButton`이 꺼져 있으며 재화는 늘지 않았다. (AC-5)

## 완료 조건 대조

issues.md 이슈 3의 EditMode 완료 조건은 「없음」이다. Play 완료 조건은 위에서부터 AC-1~AC-5로 센다.

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 껐다 켜도 받은 칸과 ClaimButton 꺼짐 유지 | Play | 「Play로 확인」 |
| AC-2 다음 날 들어오면 3일째 강조 | Play | 「Play로 확인」 |
| AC-3 다른 계정은 1일째부터 | Play | 「Play로 확인」 |
| AC-4 총 횟수가 깨져도 1일째부터 | Play | 「Play로 확인」 |
| AC-5 재화 지급 전에 멈춰도 기록이 먼저 저장됨 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 0, Play 5 |
| 시나리오 | OK | 시그니처만(IAttendanceRepository, PlayerPrefsAttendanceRepository, AttendanceManager) |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | EditMode 조건 없음 |
| 화면 코드 | OK | 저장소 약속과 PlayerPrefs 구현, 매니저가 로그인 이메일로 읽고 받을 때마다 저장. 시그니처 추가 0 |
| 검증 | OK | Play 5/5 코드 있음 |
| Refactor | OK | 고침 2(매니저 주석, 저장소 키를 생성자에서 한 번 만듦), 건너뜀 1, 테스트 83 그대로 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

- 없음

### Play로 확인

- [ ] (AC-1) 오늘 받고 Play를 껐다 같은 계정으로 다시 들어와 팝업을 열면 받은 칸이 체크돼 있고 ClaimButton이 꺼져 있는지 본다
- [ ] (AC-2) 2일째까지 받고 기기 날짜를 하루 뒤로 바꿔 들어오면 3일째 칸이 강조되고 받을 수 있는지 본다
- [ ] (AC-3) A 계정이 오늘 받은 뒤 B 계정으로 처음 들어오면 1일째 칸이 강조되고 받을 수 있는지 본다
- [ ] (AC-4) PlayerPrefs의 `{이메일}_Attendance_ClaimCount`를 `abc`로 바꾸고(날짜 키는 지우거나 과거로) 들어오면 오류 없이 1일째부터 시작하는지 본다
- [ ] (AC-5) ClaimAttendanceUseCase의 `CurrencyManager.Instance.Add` 줄에 중단점을 걸고 받기 → 정지 → 다시 들어오면 오늘 칸이 받음이고 재화가 그대로인지 본다
- [ ] (리팩터 뒤 다시 볼 것) 받기 → 재시작 → 상태 유지(AC-1과 같음)

참고(검증 메모, 결함 아님):
- AC-4에서 횟수만 깨지고 날짜 키가 오늘로 남아 있으면 오늘은 이미 받은 것으로 보여 1일째가 강조되지 않는다.
- 로그인하지 않은 채 GameScene이 열리면 저장소 없이 LoginScene으로 넘어간다. 그 한 프레임 사이에 받기를 부르면 오류가 날 수 있지만 정상 경로에서는 일어나지 않는다.
