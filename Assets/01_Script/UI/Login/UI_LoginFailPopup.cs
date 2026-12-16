using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_LoginFailPopup : MonoBehaviour
{
    [SerializeField] private Button _restartButton;

    private void Awake()
    {
        _restartButton.onClick.AddListener(OnRestartClicked);
    }

    private void OnDestroy()
    {
        _restartButton.onClick.RemoveListener(OnRestartClicked);
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    private void OnRestartClicked()
    {
        SceneManager.LoadScene("LoginScene");
    }
}
