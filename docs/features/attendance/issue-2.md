# 이슈 2. 오늘 보상 받기

- 기준: [issues.md](issues.md) 이슈 2, [prd.md](prd.md)
- 상태: REFACTOR 완료 (Play 대상 코드 구현됨, Play 확인 대기)
- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRecordTests.cs`
- 이슈 1에서 승인된 `AttendanceReward`, `AttendanceRewardTableSO`, `AttendanceManager`, `UI_AttendancePopup`, `UI_AttendanceButton`은 다시 정하지 않고, 이번 이슈에서 더하는 멤버만 정한다.

## 시그니처

### EditMode 테스트 대상

```csharp
// Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendanceRecord.cs
// 출석 기록을 읽기만 하는 약속, 받기는 AttendanceManager.TryClaim으로만
public interface IReadOnlyAttendanceRecord
{
    int ClaimCount { get; }
    DateTime? LastClaimDate { get; }
    int NextDay { get; }
    bool CanClaim(DateTime today);
}
```

```csharp
// Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRecord.cs
// 총 받은 횟수와 마지막으로 받은 날짜를 들고 날짜 규칙을 판정하는 엔티티
public class AttendanceRecord : IReadOnlyAttendanceRecord
{
    public AttendanceRecord(int claimCount, DateTime? lastClaimDate);

    public int ClaimCount { get; }
    public DateTime? LastClaimDate { get; }
    public int NextDay { get; }                 // ClaimCount % 7 + 1
    public bool CanClaim(DateTime today);
    public bool TryClaim(DateTime today);
}
```

### Play로만 확인하는 대상

```csharp
// Assets/01_Script/Outgame/Attendance/4.Domain/IDateProvider.cs
public interface IDateProvider
{
    DateTime Today { get; }
}
```

```csharp
// Assets/01_Script/Outgame/Attendance/4.Domain/DeviceDateProvider.cs
// 기기 현지 날짜를 돌려주는 구현, DateTime.Now를 읽는 유일한 곳
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today { get; }              // DateTime.Now.Date
}
```

```csharp
// Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs (멤버 추가)
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    public event Action OnAttendanceChanged;

    public IReadOnlyAttendanceRecord Record { get; }
    public bool CanClaim();                     // Record.CanClaim(오늘)
    public bool TryClaim();                     // 기록 갱신 후 OnAttendanceChanged 한 번
}
```

```csharp
// Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs
// 검사, 출석 기록, 재화 지급 순서로 오늘 보상을 받는 유스케이스
public class ClaimAttendanceUseCase
{
    public bool CanClaim();
    public bool Execute();
}
```

```csharp
// Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs (멤버 추가)
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _claimButton;   // ClaimButton
    // private: OnEnable/OnDisable에서 OnAttendanceChanged 구독, Refresh로 Check/Highlight/ClaimButton 다시 그림
}
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `AttendanceRecord(...)` | `claimCount`가 음수 | `ArgumentOutOfRangeException` |
| `CanClaim(today)` | `LastClaimDate`가 없음 | `true` |
| `CanClaim(today)` | `today`의 날짜가 마지막으로 받은 날짜와 같거나 과거 | `false` |
| `TryClaim(today)` | `CanClaim(today)`가 `false` | `false`, `ClaimCount`와 `LastClaimDate` 그대로 |
| `TryClaim(today)` | 성공 | `true`, `ClaimCount` + 1, `LastClaimDate` = `today.Date` |
| `AttendanceManager.TryClaim` | `Record.CanClaim`이 `false` | `false`, 이벤트 안 부름 |
| `ClaimAttendanceUseCase.Execute` | `CanClaim()`이 `false` | `false`, 기록과 재화 그대로 |

- 날짜 비교는 `.Date`(시각 제외)로 한다.
- PRD에 없어 새로 만든 이름: `IDateProvider.Today`, `AttendanceManager.Record`, `AttendanceManager.CanClaim`, `AttendanceManager.TryClaim`.
- EditMode: `AttendanceRecord`. Play: 매니저, 유스케이스, 날짜 제공자, 팝업.

## 테스트 시나리오

「맞는 기록」은 `new AttendanceRecord(claimCount, lastClaimDate)`이다. 날짜는 2026년이다.

### AttendanceRecord
- [x] [정상] AttendanceRecord.TryClaim — 총 횟수 0, 날짜 없음인 기록에서 12월 8일에 받으면 true를 돌려준다 (AC-1)
- [x] [정상] AttendanceRecord.ClaimCount — 총 횟수 0, 날짜 없음인 기록에서 12월 8일에 받으면 ClaimCount는 1이다 (AC-1)
- [x] [정상] AttendanceRecord.LastClaimDate — 총 횟수 0, 날짜 없음인 기록에서 12월 8일에 받으면 LastClaimDate는 12월 8일이다 (AC-1)
- [x] [정상] AttendanceRecord.NextDay — 총 횟수 0, 날짜 없음인 기록에서 12월 8일에 받으면 NextDay는 2이다 (AC-1)
- [x] [정상] AttendanceRecord.NextDay — 총 횟수 0인 기록이면 NextDay는 1이다 (AC-1)
- [x] [정상] AttendanceRecord.CanClaim — 총 횟수 0, 날짜 없음인 기록에서 12월 8일에 물으면 true이다
- [x] [정상] AttendanceRecord.CanClaim — 12월 8일에 받은 기록에서 12월 9일에 물으면 true이다
- [x] [경계] AttendanceRecord.TryClaim — 총 횟수 1, 12월 8일에 받은 기록에서 12월 8일에 다시 받으면 false를 돌려준다 (AC-2)
- [x] [경계] AttendanceRecord.ClaimCount — 총 횟수 1, 12월 8일에 받은 기록에서 같은 날 받기에 실패하면 ClaimCount는 1 그대로이다 (AC-2)
- [x] [경계] AttendanceRecord.LastClaimDate — 총 횟수 1, 12월 8일에 받은 기록에서 같은 날 받기에 실패하면 LastClaimDate는 12월 8일 그대로이다 (AC-2)
- [x] [경계] AttendanceRecord.CanClaim — 12월 8일 00:00에 받은 기록에서 12월 8일 23:59로 물으면 false이다 (AC-2)
- [x] [경계] AttendanceRecord.CanClaim — 12월 8일 23:59에 받은 기록에서 12월 9일 00:00으로 물으면 true이다
- [x] [경계] AttendanceRecord.TryClaim — 총 횟수 1, 12월 8일에 받은 기록에서 12월 7일로 받으면 false를 돌려준다 (AC-3)
- [x] [경계] AttendanceRecord.ClaimCount — 총 횟수 1, 12월 8일에 받은 기록에서 12월 7일 받기에 실패하면 ClaimCount는 1 그대로이다 (AC-3)
- [x] [경계] AttendanceRecord.LastClaimDate — 총 횟수 1, 12월 8일에 받은 기록에서 12월 7일 받기에 실패하면 LastClaimDate는 12월 8일 그대로이다 (AC-3)
- [x] [경계] AttendanceRecord.TryClaim — 총 횟수 7, 12월 8일에 받은 기록에서 12월 9일에 받으면 true를 돌려준다 (AC-4)
- [x] [경계] AttendanceRecord.ClaimCount — 총 횟수 7, 12월 8일에 받은 기록에서 12월 9일에 받으면 ClaimCount는 8이다 (AC-4)
- [x] [경계] AttendanceRecord.NextDay — 총 횟수 7, 12월 8일에 받은 기록에서 12월 9일에 받으면 NextDay는 2이다 (AC-4)
- [x] [경계] AttendanceRecord.NextDay — 총 횟수 6인 기록이면 NextDay는 7이다 (AC-4)
- [x] [경계] AttendanceRecord.NextDay — 총 횟수 7인 기록이면 NextDay는 1이다 (AC-4)
- [x] [경계] AttendanceRecord.NextDay — 총 횟수 14인 기록이면 NextDay는 1이다 (AC-4)
- [x] [경계] AttendanceRecord.NextDay — 총 횟수 3, 12월 5일에 받은 기록이면 받기 전 NextDay는 4이다 (AC-5)
- [x] [경계] AttendanceRecord.TryClaim — 총 횟수 3, 12월 5일에 받은 기록에서 12월 8일에 받으면 true를 돌려준다 (AC-5)
- [x] [경계] AttendanceRecord.ClaimCount — 총 횟수 3, 12월 5일에 받은 기록에서 12월 8일에 받으면 ClaimCount는 4이다 (AC-5)
- [x] [경계] AttendanceRecord.NextDay — 총 횟수 3, 12월 5일에 받은 기록에서 12월 8일에 받으면 NextDay는 5이다 (AC-5)
- [x] [경계] AttendanceRecord 생성자 — 총 횟수 0으로 만들면 예외 없이 만들어진다 (AC-6)
- [x] [예외] AttendanceRecord 생성자 — 총 횟수 -1로 만들면 ArgumentOutOfRangeException을 던진다 (AC-6)
- [x] [예외] AttendanceRecord.CanClaim — 12월 8일에 받은 기록에서 12월 7일로 물으면 false이다 (AC-3)

## Play로 확인

issues.md 이슈 2의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] Given 오늘 받지 않은 상태, When 출석 팝업을 열면, Then 다음 칸에만 `Highlight`가 켜지고 `ClaimButton`이 켜져 있다. (AC-7)
- [ ] Given 오늘 받지 않은 상태, When `ClaimButton`을 누르면, Then HUD의 골드나 젬이 그 칸의 금액만큼 늘고, 그 칸에 `Check`가 켜지고 `Highlight`가 꺼지며, `ClaimButton`이 꺼진다. (AC-8)
- [ ] Given 오늘 이미 받은 상태, When 팝업을 닫았다가 다시 열면, Then 받은 칸은 체크된 채이고 `ClaimButton`은 꺼져 있다. (AC-9)
- [ ] Given 3일째 칸(젬 5)을 받을 차례, When 받으면, Then 젬이 5 늘고 골드는 그대로다. (AC-10)

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| AC-1 처음 받기 성공, 횟수 1, 날짜 오늘, 다음 칸 2 | EditMode | TryClaim, ClaimCount, LastClaimDate, NextDay 정상 |
| AC-2 같은 날 다시 받으면 실패, 그대로 | EditMode | TryClaim, ClaimCount, LastClaimDate, CanClaim 경계 |
| AC-3 과거 날짜로 받으면 실패, 그대로 | EditMode | TryClaim, ClaimCount, LastClaimDate 경계, CanClaim 예외 |
| AC-4 총 횟수 7 다음 날 성공, 8, 다음 칸 2 | EditMode | TryClaim, ClaimCount, NextDay 경계 (6, 7, 14 순환 포함) |
| AC-5 빠진 날과 상관없이 다음 칸 | EditMode | 총 횟수 3, 3일 전 기록 경계 4개 |
| AC-6 음수 횟수면 예외 | EditMode | 생성자 경계(0)와 예외(-1) |
| AC-7 열 때 다음 칸 강조, ClaimButton 켜짐 | Play | 「Play로 확인」 |
| AC-8 받으면 재화 증가, Check, Highlight 꺼짐, ClaimButton 꺼짐 | Play | 「Play로 확인」 |
| AC-9 다시 열어도 받음 상태 유지 | Play | 「Play로 확인」 |
| AC-10 3일째 젬 5 지급 | Play | 「Play로 확인」 |

- 6단계에서 더한 시나리오: 없음. 이슈에 없던 시나리오(경계·예외에서 새로 뽑음): 시각이 다른 같은 날과 자정 경계, NextDay 순환(6, 7, 14), 총 횟수 0 생성, `CanClaim`의 `null` 날짜와 다음 날 정상 판정.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 6, Play 4 |
| 시나리오 | OK | 정상 7, 경계 19, 예외 2, 이미 동작 0 |
| Red | OK | 새 테스트 28개 중 28개 실패(구현 없음 28), 기존 55 통과 |
| Green | OK | 1번째 시도, 실패 28 → 0, 전체 83 통과 |
| 화면 코드 | OK | IDateProvider, DeviceDateProvider, ClaimAttendanceUseCase, AttendanceManager 기록·이벤트, UI_AttendancePopup 받기·Check·Highlight. 시그니처 추가 0 |
| 검증 | OK | EditMode 6/6 충족, Play 4/4 코드 있음 |
| Refactor | OK | 고침 1(DrawRewards의 rewards[i] 한 번 읽기), 테스트 83 그대로 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. UI_AttendancePopup(프리팹 또는 씬 인스턴스)의 UI_AttendancePopup 컴포넌트 `_claimButton` 칸에 ClaimButton을 끌어 넣는다. 비어 있으면 Awake에서 NullReferenceException이 난다.
2. GameScene의 AttendanceManager `_rewardTable`이 연결돼 있는지 확인한다(이슈 1에서 연결함).
3. 프리팹과 씬을 저장한다.

### Play로 확인

- [ ] (AC-7) 팝업을 열면 다음 칸(처음엔 1일째)에만 Highlight가 켜지고 ClaimButton이 켜져 있는지 본다
- [ ] (AC-8) ClaimButton을 누르면 HUD 골드나 젬이 그 칸 금액만큼 늘고, 그 칸 Check가 켜지고 Highlight와 ClaimButton이 꺼지는지 본다
- [ ] (AC-9) 받은 뒤 팝업을 닫고 다시 열어 받은 칸이 체크된 채이고 ClaimButton이 꺼져 있는지 본다
- [ ] (AC-10) 3일째 차례에서 받으면 젬이 5 늘고 골드는 그대로인지 본다(기기 날짜를 하루씩 옮겨야 함)
- [ ] (리팩터 뒤 다시 볼 것) 출석 버튼 → 팝업 → 7칸 아이콘과 금액

참고: 기록은 아직 메모리에만 있다(저장은 다음 이슈 범위). Play를 다시 켜면 1일째부터 시작한다.

검증 제안 시나리오(경계, 미반영):
- [ ] [경계] AttendanceRecord.CanClaim — 12월 8일에 받은 기록에서 이전 해 12월 8일(2025년)로 물으면 false이다 (AC-3)
- [ ] [경계] AttendanceRecord.TryClaim — 총 횟수 0, 날짜 없음인 기록에서 12월 8일에 받은 뒤 같은 날 다시 받으면 두 번째는 false이고 ClaimCount는 1 그대로이다 (AC-2)
- [ ] [경계] AttendanceRecord.TryClaim — 총 횟수 7, 12월 8일에 받은 기록에서 12월 8일 23:59로 받으면 false이고 ClaimCount는 7 그대로이다 (AC-4)
