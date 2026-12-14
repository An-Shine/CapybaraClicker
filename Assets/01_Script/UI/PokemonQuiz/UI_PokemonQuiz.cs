using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 포켓몬 퀴즈 화면: 매니저 상태를 그리고 버튼 입력을 유스케이스에 넘김
public class UI_PokemonQuiz : MonoBehaviour
{
    [SerializeField] private GameObject _generationPanel;
    [SerializeField] private TMP_Dropdown _generationDropdown;
    [SerializeField] private Button _startButton;

    [SerializeField] private RawImage _pokemonImage;
    [SerializeField] private TMP_InputField _answerInput;
    [SerializeField] private Button _submitButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private TMP_Text _resultText;

    private readonly StartQuizUseCase _startUseCase = new StartQuizUseCase();
    private readonly SubmitAnswerUseCase _submitUseCase = new SubmitAnswerUseCase();
    private readonly NextQuestionUseCase _nextUseCase = new NextQuestionUseCase();

    private PokemonQuestion _shownQuestion;

    private void Awake()
    {
        // 버튼 연결
        _startButton.onClick.AddListener(OnStartClicked);
        _submitButton.onClick.AddListener(OnSubmitClicked);
        _nextButton.onClick.AddListener(OnNextClicked);

        // 입력칸에서 엔터를 누르면 제출 버튼과 같은 처리
        _answerInput.onSubmit.AddListener(OnAnswerSubmitted);

        // 세대 목록 채우기
        FillGenerationOptions();
    }

    private void Start()
    {
        // 모든 Awake가 끝난 뒤라 매니저가 준비됨, 구독 후 첫 그리기
        PokemonQuizManager.Instance.OnStateChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 파괴됐을 수 있어 확인 후 구독 해제
        if (PokemonQuizManager.Instance != null)
        {
            PokemonQuizManager.Instance.OnStateChanged -= Refresh;
        }

        // 마지막으로 만든 텍스처 정리
        DestroyTexture();
    }

    private void FillGenerationOptions()
    {
        // 표의 세대 수만큼 "N세대" 문구 생성
        List<string> options = new List<string>();
        for (int generation = 1; generation <= PokemonGenerationTable.Count; generation++)
        {
            options.Add($"{generation}세대");
        }

        // 드롭다운 목록 교체와 1세대 선택
        _generationDropdown.ClearOptions();
        _generationDropdown.AddOptions(options);
        _generationDropdown.value = 0;
    }

    private void OnStartClicked()
    {
        // 고른 항목 순서를 세대 번호로 바꿔 시작
        _startUseCase.Execute(_generationDropdown.value + 1);
    }

    private void OnSubmitClicked()
    {
        // 입력한 답 제출
        _submitUseCase.Execute(_answerInput.text);
    }

    private void OnAnswerSubmitted(string answer)
    {
        // 엔터로 받은 답 제출, 제출할 수 없는 상태면 유스케이스가 무시
        _submitUseCase.Execute(answer);
    }

    private void OnNextClicked()
    {
        // 다음 문제 요청
        _nextUseCase.Execute();
    }

    private void Refresh()
    {
        // 지금 상태 읽기
        PokemonQuizManager manager = PokemonQuizManager.Instance;
        PokemonQuizState state = manager.State;
        bool hasQuestion = state == PokemonQuizState.Ready || state == PokemonQuizState.Answered;

        // 세대 패널은 고르는 중에만 표시
        _generationPanel.SetActive(state == PokemonQuizState.SelectingGeneration);

        // 버튼은 유스케이스 판정대로 잠금
        _startButton.interactable = _startUseCase.CanStart();
        _submitButton.interactable = _submitUseCase.CanSubmit();
        _nextButton.interactable = _nextUseCase.CanLoadNext();

        // 새 문제를 받는 중이면 입력칸 비우기, 답을 받을 때만 입력 허용
        if (state == PokemonQuizState.Loading)
        {
            _answerInput.text = string.Empty;
        }
        _answerInput.interactable = state == PokemonQuizState.Ready;

        // 문제가 있을 때만 이미지 표시
        if (hasQuestion)
        {
            ShowImage(manager.Current);
        }
        _pokemonImage.enabled = hasQuestion;

        // 상태에 맞는 안내 글자
        _resultText.text = GetMessage(manager);
    }

    private void ShowImage(PokemonQuestion question)
    {
        // 이미 그린 문제면 그대로 둠
        if (question == _shownQuestion)
        {
            return;
        }

        // 이전 텍스처 정리 후 바이트를 텍스처로 변환
        DestroyTexture();
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(question.ImageBytes);
        texture.filterMode = FilterMode.Point;

        // 화면에 반영하고 그린 문제 기억
        _pokemonImage.texture = texture;
        _shownQuestion = question;
    }

    private void DestroyTexture()
    {
        // 만든 텍스처가 있으면 파괴
        if (_pokemonImage.texture != null)
        {
            Destroy(_pokemonImage.texture);
            _pokemonImage.texture = null;
        }
    }

    private static string GetMessage(PokemonQuizManager manager)
    {
        // 상태별 안내 문구
        return manager.State switch
        {
            PokemonQuizState.Loading => "불러오는 중...",
            PokemonQuizState.Ready => "이 포켓몬의 이름은?",
            PokemonQuizState.Answered => manager.IsLastAnswerCorrect
                ? $"정답! {manager.Current.KoreanName}"
                : $"오답! 정답은 {manager.Current.KoreanName}",
            PokemonQuizState.Failed => "불러오지 못했습니다. 다음을 눌러 다시 시도하세요",
            _ => string.Empty,
        };
    }
}
