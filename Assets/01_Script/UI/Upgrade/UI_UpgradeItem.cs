using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄에 레벨, 이름, 설명, 비용을 그리고 구매 버튼을 이어 주는 UI 클래스
public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;

    private void Start()
    {
        // 구매 UseCase를 만듦
        _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();

        // 업그레이드 변경 이벤트, 재화 변경 이벤트, 구매 버튼 클릭을 구독
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 처음 상태를 한 번 그림
        Refresh();
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 업그레이드가 아니면 다시 그리지 않음
        if (upgrade.Type != _type)
        {
            return;
        }

        Refresh();
    }

    private void OnCurrencyChanged(Currency currency)
    {
        // 재화가 바뀌면 살 수 있는지가 달라질 수 있으니 다시 그림
        Refresh();
    }

    private void Refresh()
    {
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(_type);

        // 레벨과 이름을 적음
        _levelText.text = $"Lv.{upgrade.Level}";
        _nameText.text = upgrade.Spec.Name;

        // 설명 형식의 {0} 자리에 지금 효과를 넣음
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 다음 레벨의 비용을 적음
        _costText.text = upgrade.IsMaxLevel ? "MAX" : upgrade.Cost.ToFormattedString();

        // UseCase가 살 수 있다고 할 때만 구매 버튼을 켬
        _buyButton.interactable = _purchaseUpgradeUseCase.CanExecute(_type);
    }

    private void OnBuyButtonClicked()
    {
        // UseCase로 구매, 결과는 이벤트로 돌아와 화면이 바뀜
        _purchaseUpgradeUseCase.Execute(_type);
    }
}
