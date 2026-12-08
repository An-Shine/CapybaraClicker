using UnityEngine;

// 피버 기획 값을 들고 있는 ScriptableObject
[CreateAssetMenu(fileName = "FeverSpecTable", menuName = "CapybaraClicker/Fever Spec Table")]
public class FeverSpecTableSO : ScriptableObject
{
    [SerializeField] private int _clicksToFever;
    [SerializeField] private float _duration;
    [SerializeField] private float _damageMultiplier;

    public int ClicksToFever => _clicksToFever;

    public float Duration => _duration;

    public float DamageMultiplier => _damageMultiplier;

    public bool TryValidate(out string error)
    {
        // 클릭 수 검사
        if (_clicksToFever <= 0)
        {
            error = $"클릭 수가 {_clicksToFever}이다. 1 이상이어야 한다.";
            return false;
        }

        // 피버 시간 검사
        if (!float.IsFinite(_duration) || _duration <= 0f)
        {
            error = $"피버 시간이 {_duration}이다. 0보다 큰 유한한 값이어야 한다.";
            return false;
        }

        // 배율 검사
        if (!float.IsFinite(_damageMultiplier) || _damageMultiplier <= 1f)
        {
            error = $"배율이 {_damageMultiplier}이다. 1보다 큰 유한한 값이어야 한다.";
            return false;
        }

        // 통과
        error = null;
        return true;
    }
}
