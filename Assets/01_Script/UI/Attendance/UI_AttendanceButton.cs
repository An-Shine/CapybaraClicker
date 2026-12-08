using UnityEngine;
using UnityEngine.UI;

// HUD 출석 버튼을 눌러 출석 팝업을 여는 UI 클래스
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
}
