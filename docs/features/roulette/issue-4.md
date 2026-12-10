# 이슈 4. 껐다 켜도 오늘 남은 횟수가 남는다

- 기준: [issues.md](issues.md) 이슈 4, [prd.md](prd.md)
- 상태: REFACTOR 완료
- 테스트 파일: 없음

## 시그니처

PRD ADR-8, ADR-11을 따르고, 출석의 `IAttendanceRepository`, `PlayerPrefsAttendanceRepository`, `AttendanceManager` 모양을 그대로 따른다. 이름은 모두 PRD에 있다. 이슈 1·2의 `RouletteManager`는 저장소 연결만 더한다.

```csharp
// Assets/01_Script/Outgame/Roulette/4.Domain/IRouletteRepository.cs
public interface IRouletteRepository
{
    int LoadUsedCount();                  // 없거나 읽을 수 없으면 0
    DateTime? LoadLastSpinDate();         // 없거나 읽을 수 없으면 null
    void Save(int usedCount, DateTime lastSpinDate);
}

// Assets/01_Script/Outgame/Roulette/5.Repository/PlayerPrefsRouletteRepository.cs
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    public PlayerPrefsRouletteRepository(string email);   // 키: {email}_Roulette_UsedCount, {email}_Roulette_LastSpinDate
    public int LoadUsedCount();
    public DateTime? LoadLastSpinDate();
    public void Save(int usedCount, DateTime lastSpinDate); // 문자열 저장(yyyy-MM-dd), PlayerPrefs.Save()까지
}

// Assets/01_Script/Outgame/Roulette/3.Manager/RouletteManager.cs (필드와 동작만 더함)
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    private IRouletteRepository _repository;
    // OnAwake: 로그인한 이메일로 저장소를 만들고 불러와 RouletteRecord를 만듦
    // TrySpin: 기록 갱신 성공 시 _repository.Save 뒤에 OnRouletteChanged
}
```

### 실패하는 경우

| 대상 | 경우 | 결과 |
| --- | --- | --- |
| `LoadUsedCount()` | 키가 없거나 숫자가 아님 | `0` |
| `LoadLastSpinDate()` | 키가 없거나 형식이 틀림 | `null` |
| `RouletteManager.OnAwake` | 로그인한 이메일이 없음 | 경고 뒤 LoginScene을 열고 빈 기록(0, null)으로 둠 |
| `RouletteManager.OnAwake` | 저장된 쓴 횟수가 음수 | 0과 `null`로 시작 |

EditMode로 테스트할 타입은 없다. 저장소는 PlayerPrefs, 매니저는 싱글톤과 씬에 기대어 Play로 확인한다(ADR-12).

## 테스트 시나리오

없음. 이 이슈에는 EditMode 완료 조건이 없다.

## Play로 확인

issues.md 이슈 4의 「Play로 확인」 완료 조건이다. 테스트 시나리오로 만들지 않는다.

- [ ] Given 계정 A로 2번 돌린 상태, When Play를 멈췄다가 다시 시작해 계정 A로 들어가 팝업을 열면, Then `남은 횟수: 1/3`이다.
- [ ] Given 계정 A가 0회 남은 상태, When 로그아웃 뒤 계정 B로 들어가 팝업을 열면, Then `남은 횟수: 3/3`이다.
- [ ] Given PlayerPrefs의 `{email}_Roulette_UsedCount`를 `abc`로 바꾼 상태, When 다시 시작해 팝업을 열면, Then `남은 횟수: 3/3`이고 오류가 나지 않는다.
- [ ] Given 1번 돌린 상태, When PlayerPrefs를 확인하면(Editor 메뉴나 레지스트리), Then `{email}_Roulette_UsedCount`는 `1`, `{email}_Roulette_LastSpinDate`는 오늘 날짜(`yyyy-MM-dd`)다.

## 완료 조건 대조

| 완료 조건 | 확인 방법 | 시나리오 |
| --- | --- | --- |
| EditMode 없음 | EditMode | 없음 |
| AC-P1 껐다 켜도 남은 횟수 유지 | Play | 「Play로 확인」 |
| AC-P2 계정별로 따로 셈 | Play | 「Play로 확인」 |
| AC-P3 깨진 저장값은 3/3, 오류 없음 | Play | 「Play로 확인」 |
| AC-P4 저장 키와 값 형식 | Play | 「Play로 확인」 |

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 0 사전 점검 | OK | EditMode 조건 0개 |
| 시나리오 | OK | 시그니처만 정함, Play 4개 |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | |
| 화면 코드 | OK | IRouletteRepository, PlayerPrefsRouletteRepository, RouletteManager 로그인 확인·불러오기·저장 |
| 검증 | OK | Play 4개 코드 있음 |
| Refactor | OK | 고칠 것 없음, 테스트 195 → 195 |
| 커밋 | OK | 이 커밋 |

### Editor 연결 (사람이 할 일)

1. 씬·프리팹 연결 변경 없음

### Play로 확인

- [ ] (AC-P1) 계정 A로 2번 돌린 뒤 Play를 멈췄다 다시 시작해 A로 들어가면 `남은 횟수: 1/3`인지 본다
- [ ] (AC-P2) A를 0회로 만든 뒤 로그아웃하고 B로 들어가면 `3/3`인지, 다시 A로 들어가면 `0/3`인지 본다(로그아웃을 부르는 UI가 있는지도 확인)
- [ ] (AC-P3) PlayerPrefs의 `{email}_Roulette_UsedCount`를 `abc`(그리고 `-1`)로 바꾸고 다시 시작하면 `3/3`이고 Console에 오류가 없는지 본다
- [ ] (AC-P4) 1번 돌린 뒤 PlayerPrefs에서 `{email}_Roulette_UsedCount`가 `1`, `{email}_Roulette_LastSpinDate`가 오늘 `yyyy-MM-dd`인지 본다
