using System.Threading.Tasks;

// 출석 보상 표 CSV 원문을 받아 오는 저장소의 약속, 받는 방법은 구현이 정함
public interface IAttendanceRewardRepository
{
    // 받지 못하면 예외
    Task<string> LoadCsvAsync();
}
