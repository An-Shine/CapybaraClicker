using System;
using UnityEngine;

// 고른 세대 범위와 지금 문제를 들고, 상태가 바뀌면 알리는 싱글톤 클래스
public class PokemonQuizManager : SingletonBehaviour<PokemonQuizManager>
{
    private IPokemonRepository _repository;
    private int _minId;
    private int _maxId;

    // 상태가 바뀔 때마다 한 번 호출되는 이벤트
    public event Action OnStateChanged;

    public PokemonQuizState State { get; private set; } = PokemonQuizState.SelectingGeneration;

    public PokemonQuestion Current { get; private set; }

    public bool IsLastAnswerCorrect { get; private set; }

    public int CorrectCount { get; private set; }

    public void SelectGeneration(int generation)
    {
        // 표에서 범위 읽기, 잘못된 세대는 표가 예외로 막음
        _minId = PokemonGenerationTable.GetFirstId(generation);
        _maxId = PokemonGenerationTable.GetLastId(generation);

        // 새 퀴즈라 맞힌 개수 초기화
        CorrectCount = 0;
    }

    public async void LoadNextQuestion()
    {
        // 불러오기 시작 알림
        SetState(PokemonQuizState.Loading);

        // 범위 안 무작위 번호로 문제 받기, 실패하면 실패 상태
        int id = UnityEngine.Random.Range(_minId, _maxId + 1);
        PokemonQuestion question;
        try
        {
            question = await _repository.LoadQuestionAsync(id);
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
            if (this != null)
            {
                SetState(PokemonQuizState.Failed);
            }
            return;
        }

        // 받는 사이 씬을 떠났으면 그만둠
        if (this == null)
        {
            return;
        }

        // 새 문제 반영과 알림
        Current = question;
        Debug.Log($"{question.Id}번: {question.KoreanName}");
        SetState(PokemonQuizState.Ready);
    }

    public void MarkAnswered(bool isCorrect)
    {
        // 판정 결과 저장, 맞혔으면 개수 증가 후 알림
        IsLastAnswerCorrect = isCorrect;
        if (isCorrect)
        {
            CorrectCount++;
        }
        SetState(PokemonQuizState.Answered);
    }

    protected override void OnAwake()
    {
        // PokeAPI 저장소 만들기
        _repository = new PokeApiPokemonRepository();
    }

    private void SetState(PokemonQuizState state)
    {
        // 상태 바꾸고 알림
        State = state;
        OnStateChanged?.Invoke();
    }
}
