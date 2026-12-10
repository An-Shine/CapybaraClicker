using UnityEngine;
using UnityEngine.UI;

// HUD 룰렛 버튼을 눌러 룰렛 팝업을 여는 UI 클래스
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;

    private void Awake()
    {
        // 버튼을 누르면 팝업 열기
        _button.onClick.AddListener(_popup.Open);
    }

    private void OnDestroy()
    {
        // 버튼 연결 해제
        _button.onClick.RemoveListener(_popup.Open);
    }
}
