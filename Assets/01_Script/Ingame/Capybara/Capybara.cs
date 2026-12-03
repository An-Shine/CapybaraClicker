using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 데미지만큼 골드를 올린다.
public class Capybara : MonoBehaviour
{
    public void Hit(double damage)
    {
        // 데미지가 0 이하면 아무것도 하지 않는다.
        if (damage <= 0)
        {
            return;
        }

        // 데미지만큼 골드를 올린다.
        GameManager.Instance.AddGold(damage);
    }
}