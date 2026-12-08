using UnityEngine;

// 클릭으로 맞는 카피바라, 맞으면 피버 배율을 곱한 대미지만큼 골드를 올리고 붙어 있는 연출을 모두 재생
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 같은 오브젝트의 연출 묶음을 찾아 둠
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        // 대미지가 0 이하면 아무것도 하지 않음
        if (clickInfo.Damage <= 0)
        {
            return;
        }

        // 피버 배율을 곱한 대미지 계산
        var damage = clickInfo.Damage * FeverManager.Instance.DamageMultiplier;

        // 곱한 대미지만큼 골드를 올림
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage));

        // 곱한 대미지를 담은 클릭 정보로 연출을 모두 재생
        _feedbackContainer.PlayAll(new ClickInfo(damage, clickInfo.HitPosition, clickInfo.ClickType));
    }
}