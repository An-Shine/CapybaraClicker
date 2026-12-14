// 지금 문제에 답을 내고 정답 여부를 기록하는 유스케이스
public class SubmitAnswerUseCase
{
    public bool CanSubmit()
    {
        // 문제가 나와 있고 아직 답하지 않았을 때만 제출 가능
        return PokemonQuizManager.Instance.State == PokemonQuizState.Ready;
    }

    public bool Execute(string answer)
    {
        // 제출할 수 없으면 실패
        if (!CanSubmit())
        {
            return false;
        }

        // 정답 판정 후 결과 기록
        PokemonQuizManager manager = PokemonQuizManager.Instance;
        bool isCorrect = manager.Current.IsCorrect(answer);
        manager.MarkAnswered(isCorrect);
        return true;
    }
}