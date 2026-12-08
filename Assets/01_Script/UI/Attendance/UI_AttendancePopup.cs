using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업의 7칸에 보상 아이콘과 금액을 그리고 열고 닫는 UI 클래스
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Image[] _coinImages;
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private GameObject[] _checks;
    [SerializeField] private GameObject[] _highlights;
    [SerializeField] private GameObject _confetti;
    [SerializeField] private GameObject _fxGlow;
    [SerializeField] private GameObject _fxRays;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private Button _closeButton;

    public void Open()
    {
        throw new NotImplementedException();
    }

    public void Close()
    {
        throw new NotImplementedException();
    }
}
