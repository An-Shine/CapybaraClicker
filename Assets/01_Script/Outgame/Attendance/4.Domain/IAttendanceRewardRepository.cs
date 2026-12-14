using System.Threading.Tasks;

// 출석 보상 표를 받아 오는 저장소의 약속, 어디서 어떻게 받는지는 구현이 정함
public interface IAttendanceRewardRepository
{
    // 받지 못하면 예외
    Task<AttendanceRewardTable> LoadAsync();
}
