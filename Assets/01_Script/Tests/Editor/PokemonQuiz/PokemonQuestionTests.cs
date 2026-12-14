using System;
using NUnit.Framework;

// 퀴즈 문제 한 개가 잘못된 값을 막고 정답을 바르게 판정하는지 확인하는 테스트
public class PokemonQuestionTests
{
    private const string Pikachu = "피카츄";
    private static readonly byte[] AnyImage = { 1, 2, 3 };

    [Test]
    public void 정답과_같은_이름이면_정답이다()
    {
        // 준비: 피카츄 문제 생성
        PokemonQuestion question = CreateQuestion();

        // 실행: 같은 이름으로 판정
        bool result = question.IsCorrect("피카츄");

        // 확인: 정답인지 확인
        Assert.That(result, Is.True);
    }

    [TestCase(" 피카츄")]
    [TestCase("피카츄 ")]
    [TestCase("  피카츄  ")]
    public void 앞뒤에_공백이_있어도_정답이다(string answer)
    {
        // 준비: 피카츄 문제 생성
        PokemonQuestion question = CreateQuestion();

        // 실행: 공백이 붙은 입력으로 판정
        bool result = question.IsCorrect(answer);

        // 확인: 정답인지 확인
        Assert.That(result, Is.True);
    }

    [TestCase("피카")]
    [TestCase("라이츄")]
    [TestCase("피 카츄")]
    [TestCase("")]
    [TestCase(null)]
    public void 정답과_다른_입력이면_오답이다(string answer)
    {
        // 준비: 피카츄 문제 생성
        PokemonQuestion question = CreateQuestion();

        // 실행: 다른 입력으로 판정
        bool result = question.IsCorrect(answer);

        // 확인: 오답인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 도감_번호가_1이면_문제를_만들_수_있다()
    {
        // 실행·확인: 예외 없이 생성되는지 확인
        Assert.DoesNotThrow(() => new PokemonQuestion(1, Pikachu, AnyImage));
    }

    [Test]
    public void 도감_번호가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행·확인: 번호 0으로 생성 시 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new PokemonQuestion(0, Pikachu, AnyImage));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void 이름이_비어_있으면_ArgumentException을_던진다(string koreanName)
    {
        // 실행·확인: 빈 이름으로 생성 시 예외 확인
        Assert.Throws<ArgumentException>(() => new PokemonQuestion(25, koreanName, AnyImage));
    }

    [Test]
    public void 이미지가_null이면_ArgumentException을_던진다()
    {
        // 실행·확인: 이미지 없이 생성 시 예외 확인
        Assert.Throws<ArgumentException>(() => new PokemonQuestion(25, Pikachu, null));
    }

    [Test]
    public void 이미지가_빈_배열이면_ArgumentException을_던진다()
    {
        // 실행·확인: 빈 이미지로 생성 시 예외 확인
        Assert.Throws<ArgumentException>(() => new PokemonQuestion(25, Pikachu, new byte[0]));
    }

    private static PokemonQuestion CreateQuestion()
    {
        // 25번 피카츄 문제 생성
        return new PokemonQuestion(25, Pikachu, AnyImage);
    }
}
