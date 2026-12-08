using UnityEngine;

// 손으로 누를 때 피버 게이지를 채우는 연출 컴포넌트
public class FeverFeedback : MonoBehaviour, IFeedback
{
    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 자동 공격은 게이지를 채우지 않음
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 손으로 누르면 한 칸 채움
        FeverManager.Instance.AddClick();
    }
}
