// 출석 보상 표 한 줄의 기획 값, 만든 뒤에는 읽기만 함
public class AttendanceReward
{
    public AttendanceReward(CurrencyType currencyType, double amount)
    {
        // 값 보관, 검사는 표가 맡음
        CurrencyType = currencyType;
        Amount = amount;
    }

    public CurrencyType CurrencyType { get; }
    public double Amount { get; }
}
