// 재화 잔액을 읽고 쓰는 저장소의 약속. 저장 방법은 구현이 정한다.
public interface ICurrencyRepository
{
    Currency Load(CurrencyType type);

    void Save(Currency balance);
}
