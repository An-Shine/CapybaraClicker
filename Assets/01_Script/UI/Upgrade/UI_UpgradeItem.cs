using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄에 레벨, 이름, 설명, 비용을 그리는 UI 클래스
public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private void Start()
    {
        // 업그레이드 변경 이벤트와 구매 버튼 클릭을 구독
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 처음 상태를 한 번 그림
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제
        _buyButton.onClick.RemoveListener(OnBuyButtonClicked);

        // 인스턴스가 이미 사라졌으면 해제할 것이 없음
        if (UpgradeManager.Instance == null)
        {
            return;
        }

        // 업그레이드 변경 이벤트 구독을 해제
        UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
    }

    private void OnUpgradeChanged(Upgrade upgrade)
    {
        // 이 줄의 업그레이드가 아니면 다시 그리지 않음
        if (upgrade.Type != _type)
        {
            return;
        }

        Refresh();
    }

    private void Refresh()
    {
        Upgrade upgrade = UpgradeManager.Instance.Get(_type);

        // 레벨과 이름을 적음
        _levelText.text = $"Lv.{upgrade.Level}";
        _nameText.text = upgrade.Spec.Name;

        // 설명 형식의 {0} 자리에 지금 효과를 넣음
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 다음 레벨의 비용을 적음
        _costText.text = upgrade.IsMaxLevel ? "MAX" : upgrade.Cost.ToFormattedString();
    }

    private void OnBuyButtonClicked()
    {
        // 구매는 다음에 연결
    }
}
