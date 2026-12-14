using System;
using NUnit.Framework;

// 세대 범위 표의 숫자와 잘못된 세대 막기를 확인하는 테스트
public class PokemonGenerationTableTests
{
    [Test]
    public void 세대는_9개다()
    {
        // 실행: 세대 수 읽기
        int count = PokemonGenerationTable.Count;

        // 확인: 9인지 확인
        Assert.That(count, Is.EqualTo(9));
    }

    [Test]
    public void 세대_1세대는_1번부터_151번까지다()
    {
        // 실행: 1세대 범위 읽기
        int first = PokemonGenerationTable.GetFirstId(1);
        int last = PokemonGenerationTable.GetLastId(1);

        // 확인: 1~151인지 확인
        Assert.That(first, Is.EqualTo(1));
        Assert.That(last, Is.EqualTo(151));
    }

    [Test]
    public void 세대_9세대의_끝_번호는_1025번이다()
    {
        // 실행: 9세대 끝 번호 읽기
        int last = PokemonGenerationTable.GetLastId(9);

        // 확인: 1025인지 확인
        Assert.That(last, Is.EqualTo(1025));
    }

    [Test]
    public void 각_세대의_첫_번호는_앞_세대의_끝_번호_다음이다()
    {
        // 실행·확인: 2세대부터 앞 세대와 이어지는지 확인
        for (int generation = 2; generation <= PokemonGenerationTable.Count; generation++)
        {
            int previousLast = PokemonGenerationTable.GetLastId(generation - 1);
            int first = PokemonGenerationTable.GetFirstId(generation);
            Assert.That(first, Is.EqualTo(previousLast + 1), $"{generation}세대가 앞 세대와 이어지지 않음");
        }
    }

    [TestCase(0)]
    [TestCase(10)]
    [TestCase(-1)]
    public void 범위_밖_세대의_첫_번호를_구하면_ArgumentOutOfRangeException을_던진다(int generation)
    {
        // 실행·확인: 범위 밖 세대로 첫 번호 요청 시 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => PokemonGenerationTable.GetFirstId(generation));
    }

    [TestCase(0)]
    [TestCase(10)]
    [TestCase(-1)]
    public void 범위_밖_세대의_끝_번호를_구하면_ArgumentOutOfRangeException을_던진다(int generation)
    {
        // 실행·확인: 범위 밖 세대로 끝 번호 요청 시 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => PokemonGenerationTable.GetLastId(generation));
    }
}