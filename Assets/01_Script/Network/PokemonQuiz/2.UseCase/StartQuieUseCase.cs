// 세대를 골라 첫 문제를 불러오는 유스케이스
public class StartQuizUseCase
{
    public bool CanStart()
    {
        // 세대를 고르는 중일 때만 시작 가능
        return PokemonQuizManager.Instance.State == PokemonQuizState.SelectingGeneration;
    }

    public bool Execute(int generation)
    {
        // 시작할 수 없으면 실패
        if (!CanStart())
        {
            return false;
        }

        // 범위 저장 후 첫 문제 불러오기
        PokemonQuizManager manager = PokemonQuizManager.Instance;
        manager.SelectGeneration(generation);
        manager.LoadNextQuestion();
        return true;
    }
}