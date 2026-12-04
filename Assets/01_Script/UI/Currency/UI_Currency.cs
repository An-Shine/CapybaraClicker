using TMPro;
using UnityEngine;

// 상단 골드 칸과 젬 칸에 현재 잔액을 표시하는 UI 클래스.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 이벤트를 구독한다.
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 현재 잔액으로 두 칸의 표시를 한 번 맞춘다.
        Refresh(CurrencyManager.Instance.Get(CurrencyType.Gold));
        Refresh(CurrencyManager.Instance.Get(CurrencyType.Gem));
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        // 재화 변경 이벤트 구독을 해제한다.
        CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
    }

    private void Refresh(Currency balance)
    {
        // 잔액을 1.50K 같은 줄임 형식 글자로 만든다.
        string text = balance.ToFormattedString();

        // 종류에 맞는 칸을 고른다.
        if (balance.Type == CurrencyType.Gold)
        {
            _goldText.text = text;
        }
        else if (balance.Type == CurrencyType.Gem)
        {
            _gemText.text = text;
        }
    }
}
