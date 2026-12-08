using System;
using NUnit.Framework;

// 피버 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트
public class FeverTests
{
    private const int Clicks = 30;
    private const float Duration = 10f;
    private const float Multiplier = 2f;

    // 게이지를 count칸 채운 피버를 만드는 도우미
    private static Fever CreateCharged(int count)
    {
        Fever fever = new Fever(Clicks, Duration, Multiplier);
        for (int i = 0; i < count; i++)
        {
            fever.AddClick();
        }
        return fever;
    }

    // 피버가 막 켜진 피버를 만드는 도우미
    private static Fever CreateActive()
    {
        Fever fever = CreateCharged(Clicks);
        Assert.That(fever.IsActive, Is.True, "준비: 피버가 켜져 있어야 함");
        return fever;
    }

    [Test]
    public void 클릭_수_30으로_새로_만들면_Charge는_0이다()
    {
        // 준비·실행: 새 피버 생성
        Fever fever = new Fever(Clicks, Duration, Multiplier);

        // 확인: 0칸인지 확인
        Assert.That(fever.Charge, Is.EqualTo(0));
    }

    [Test]
    public void 클릭_수_30으로_새로_만들면_ChargeRatio는_0이다()
    {
        // 준비·실행: 새 피버 생성
        Fever fever = new Fever(Clicks, Duration, Multiplier);

        // 확인: 비율이 0인지 확인
        Assert.That(fever.ChargeRatio, Is.EqualTo(0f));
    }

    [Test]
    public void 클릭_수_30으로_새로_만들면_IsActive는_false다()
    {
        // 준비·실행: 새 피버 생성
        Fever fever = new Fever(Clicks, Duration, Multiplier);

        // 확인: 피버가 아닌지 확인
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 영칸에서_AddClick을_한_번_부르면_true를_돌려준다()
    {
        // 준비: 0칸 피버 생성
        Fever fever = CreateCharged(0);

        // 실행: 클릭 더하기
        bool result = fever.AddClick();

        // 확인: true인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 영칸에서_AddClick을_한_번_부르면_Charge는_1이다()
    {
        // 준비: 0칸 피버 생성
        Fever fever = CreateCharged(0);

        // 실행: 클릭 더하기
        fever.AddClick();

        // 확인: 1칸인지 확인
        Assert.That(fever.Charge, Is.EqualTo(1));
    }

    [Test]
    public void 클릭_수_30_14칸에서_AddClick을_한_번_부르면_ChargeRatio는_0점5다()
    {
        // 준비: 14칸 피버 생성
        Fever fever = CreateCharged(14);

        // 실행: 클릭 더하기
        fever.AddClick();

        // 확인: 비율이 0.5인지 확인
        Assert.That(fever.ChargeRatio, Is.EqualTo(0.5f));
    }

    [Test]
    public void 클릭_수_1_피버_시간_10_배율_2이면_예외_없이_만들어진다()
    {
        // 실행·확인: 경계 값으로 생성해도 예외가 없는지 확인
        Assert.DoesNotThrow(() => new Fever(1, 10f, 2f));
    }

    [Test]
    public void 클릭_수_30_29칸에서_AddClick을_부르면_Charge_0_ChargeRatio_0_IsActive_true다()
    {
        // 준비: 29칸 피버 생성
        Fever fever = CreateCharged(29);

        // 실행: 클릭 더하기
        fever.AddClick();

        // 확인: 값들을 모아 한 번에 확인
        object[] actual = { fever.Charge, fever.ChargeRatio, fever.IsActive };
        Assert.That(actual, Is.EqualTo(new object[] { 0, 0f, true }));
    }

    [Test]
    public void 피버_중에_AddClick을_부르면_false를_돌려준다()
    {
        // 준비: 피버가 켜진 피버 생성
        Fever fever = CreateCharged(30);
        Assert.That(fever.IsActive, Is.True, "준비: 피버가 켜져 있어야 함");

        // 실행: 클릭 더하기
        bool result = fever.AddClick();

        // 확인: false인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 피버_중에_AddClick을_부른_뒤에도_Charge는_0이고_IsActive는_true다()
    {
        // 준비: 피버가 켜진 피버 생성
        Fever fever = CreateCharged(30);

        // 실행: 클릭 더하기
        fever.AddClick();

        // 확인: 값들을 모아 한 번에 확인
        object[] actual = { fever.Charge, fever.IsActive };
        Assert.That(actual, Is.EqualTo(new object[] { 0, true }));
    }

    [Test]
    public void 피버가_아닌_Fever에서_DamageMultiplier는_1이다()
    {
        // 준비: 새 피버 생성
        Fever fever = new Fever(Clicks, Duration, Multiplier);

        // 확인: 배율이 1인지 확인
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1f));
    }

    [Test]
    public void 피버_중인_Fever에서_DamageMultiplier는_2다()
    {
        // 준비: 피버가 켜진 피버 생성
        Fever fever = CreateCharged(30);

        // 확인: 배율이 2인지 확인
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2f));
    }

    [Test]
    public void 클릭_수_30_28칸에서_AddClick을_부르면_IsActive는_false다()
    {
        // 준비: 28칸 피버 생성
        Fever fever = CreateCharged(28);

        // 실행: 클릭 더하기
        fever.AddClick();

        // 확인: 피버가 아닌지 확인
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 클릭_수_1인_Fever에서_AddClick을_한_번_부르면_IsActive는_true다()
    {
        // 준비: 클릭 수 1 피버 생성
        Fever fever = new Fever(1, Duration, Multiplier);

        // 실행: 클릭 더하기
        fever.AddClick();

        // 확인: 피버가 켜졌는지 확인
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 생성자_클릭_수_0이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(0, Duration, Multiplier));
    }

    [Test]
    public void 생성자_클릭_수_마이너스_1이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(-1, Duration, Multiplier));
    }

    [Test]
    public void 생성자_피버_시간_0이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(Clicks, 0f, Multiplier));
    }

    [Test]
    public void 생성자_피버_시간_마이너스_1이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(Clicks, -1f, Multiplier));
    }

    [Test]
    public void 생성자_피버_시간_무한대이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(Clicks, float.PositiveInfinity, Multiplier));
    }

    [Test]
    public void 생성자_피버_시간_NaN이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(Clicks, float.NaN, Multiplier));
    }

    [Test]
    public void 생성자_배율_1이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(Clicks, Duration, 1f));
    }

    [Test]
    public void 생성자_배율_0점5이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(Clicks, Duration, 0.5f));
    }

    [Test]
    public void 생성자_배율_무한대이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(Clicks, Duration, float.PositiveInfinity));
    }

    [Test]
    public void 생성자_배율_NaN이면_ArgumentOutOfRangeException이_난다()
    {
        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(Clicks, Duration, float.NaN));
    }

    [Test]
    public void 피버가_막_켜진_Fever의_RemainingRatio는_1이다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 확인: 결과 확인
        Assert.That(fever.RemainingRatio, Is.EqualTo(1f));
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_5를_부르면_RemainingRatio는_0점5다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(5f);

        // 확인: 결과 확인
        Assert.That(fever.RemainingRatio, Is.EqualTo(0.5f));
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_5를_부르면_IsActive는_true다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(5f);

        // 확인: 결과 확인
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_5가_true를_돌려준다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        bool result = fever.Tick(5f);

        // 확인: 결과 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_10을_부르면_IsActive는_false다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(10f);

        // 확인: 결과 확인
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_10을_부르면_DamageMultiplier는_1이다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(10f);

        // 확인: 결과 확인
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1f));
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_10을_부르면_Charge는_0이다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(10f);

        // 확인: 결과 확인
        Assert.That(fever.Charge, Is.EqualTo(0));
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_15를_부르면_IsActive는_false다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(15f);

        // 확인: 결과 확인
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_15를_부르면_RemainingRatio는_0이다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(15f);

        // 확인: 결과 확인
        Assert.That(fever.RemainingRatio, Is.EqualTo(0f));
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_0을_부르면_IsActive는_true다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(0f);

        // 확인: 결과 확인
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_0을_부르면_RemainingRatio는_1이다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(0f);

        // 확인: 결과 확인
        Assert.That(fever.RemainingRatio, Is.EqualTo(1f));
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_9점99를_부르면_아직_IsActive는_true다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();

        // 실행: 시간 흘리기
        fever.Tick(9.99f);

        // 확인: 결과 확인
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 피버가_끝난_Fever에서_AddClick을_부르면_Charge는_1이다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateActive();
        fever.Tick(Duration);
        Assert.That(fever.IsActive, Is.False, "준비: 피버가 끝나 있어야 함");

        // 실행: 시간 흘리기
        fever.AddClick();

        // 확인: 결과 확인
        Assert.That(fever.Charge, Is.EqualTo(1));
    }

    [Test]
    public void 피버가_아닌_Fever의_RemainingRatio는_0이다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateCharged(5);

        // 확인: 결과 확인
        Assert.That(fever.RemainingRatio, Is.EqualTo(0f));
    }

    [Test]
    public void 피버가_아닌_5칸_Fever에서_Tick_3을_부르면_false를_돌려준다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateCharged(5);
        Assert.That(fever.Charge, Is.EqualTo(5), "준비: 5칸이어야 함");
        Assert.That(fever.IsActive, Is.False, "준비: 피버가 아니어야 함");

        // 실행: 시간 흘리기
        bool result = fever.Tick(3f);

        // 확인: 결과 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 피버가_아닌_5칸_Fever에서_Tick_3을_부른_뒤에도_Charge는_5다()
    {
        // 준비: 피버 상태 만들기
        Fever fever = CreateCharged(5);
        Assert.That(fever.Charge, Is.EqualTo(5), "준비: 5칸이어야 함");
        Assert.That(fever.IsActive, Is.False, "준비: 피버가 아니어야 함");

        // 실행: 시간 흘리기
        fever.Tick(3f);

        // 확인: 결과 확인
        Assert.That(fever.Charge, Is.EqualTo(5));
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_음수를_부르면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 피버 켜기
        Fever fever = CreateActive();

        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => fever.Tick(-1f));
    }

    [Test]
    public void 피버가_막_켜진_Fever에서_Tick_NaN을_부르면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 피버 켜기
        Fever fever = CreateActive();

        // 실행·확인: 예외 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => fever.Tick(float.NaN));
    }

    [Test]
    public void Tick_음수가_예외를_낸_뒤에도_RemainingRatio는_1이고_IsActive는_true다()
    {
        // 준비: 피버 켜기
        Fever fever = CreateActive();

        // 실행: 음수 Tick 시도
        try { fever.Tick(-1f); } catch (ArgumentOutOfRangeException) { }

        // 확인: 상태가 그대로인지 확인
        Assert.That(new object[] { fever.RemainingRatio, fever.IsActive }, Is.EqualTo(new object[] { 1f, true }));
    }
}
