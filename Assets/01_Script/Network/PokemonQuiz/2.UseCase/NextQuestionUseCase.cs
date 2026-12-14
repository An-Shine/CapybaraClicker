// 다음 문제를 불러오는 유스케이스
public class NextQuestionUseCase
{
    public bool CanLoadNext()
    {
        // 불러오는 중이거나 세대를 고르기 전에는 불가
        PokemonQuizState state = PokemonQuizManager.Instance.State;
        return state == PokemonQuizState.Ready
               || state == PokemonQuizState.Answered
               || state == PokemonQuizState.Failed;
    }

    public bool Execute()
    {
        // 불러올 수 없으면 실패
        if (!CanLoadNext())
        {
            return false;
        }

        // 다음 문제 불러오기
        PokemonQuizManager.Instance.LoadNextQuestion();
        return true;
    }
}