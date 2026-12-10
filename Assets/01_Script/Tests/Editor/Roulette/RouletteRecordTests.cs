using System;
using NUnit.Framework;

// 룰렛 기록의 읽기, 남은 횟수, 돌리기 규칙을 확인하는 테스트
public class RouletteRecordTests
{
    private static readonly DateTime Today = new DateTime(2026, 12, 10);

    [Test]
    public void 쓴_횟수_2_날짜_2026_12_10으로_만들면_UsedCount는_2이다()
    {
        // 준비: 쓴 횟수 2 기록 생성
        RouletteRecord record = new RouletteRecord(2, Today);

        // 실행: 쓴 횟수 읽기
        int used = record.UsedCount;

        // 확인: 2인지 확인
        Assert.That(used, Is.EqualTo(2));
    }

    [Test]
    public void 쓴_횟수_2_날짜_2026_12_10으로_만들면_LastSpinDate는_그_날짜이다()
    {
        // 준비: 날짜 있는 기록 생성
        RouletteRecord record = new RouletteRecord(2, Today);

        // 실행: 마지막 날짜 읽기
        DateTime? date = record.LastSpinDate;

        // 확인: 같은 날짜인지 확인
        Assert.That(date, Is.EqualTo(Today));
    }

    [Test]
    public void 쓴_횟수_음수_1로_만들면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행·확인: 음수로 만들면 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => new RouletteRecord(-1, null));
    }

    [Test]
    public void 쓴_횟수_0_날짜_없음인_기록에서_하루_횟수_3으로_물으면_남은_횟수는_3이다()
    {
        // 준비: 처음 기록 생성
        RouletteRecord record = new RouletteRecord(0, null);

        // 실행: 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Today, 3);

        // 확인: 3인지 확인
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 오늘_1번_쓴_기록에서_하루_횟수_3으로_물으면_남은_횟수는_2이다()
    {
        // 준비: 1번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(1, Today);

        // 실행: 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Today, 3);

        // 확인: 2인지 확인
        Assert.That(remaining, Is.EqualTo(2));
    }

    [Test]
    public void 오늘_3번_쓴_기록에서_하루_횟수_3으로_물으면_남은_횟수는_0이다()
    {
        // 준비: 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Today);

        // 실행: 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Today, 3);

        // 확인: 0인지 확인
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 오늘_3번_쓴_기록에서_하루_횟수_2로_물으면_남은_횟수는_0이다()
    {
        // 준비: 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Today);

        // 실행: 하루 횟수 2로 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Today, 2);

        // 확인: 음수가 아닌 0인지 확인
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 쓴_횟수_0_날짜_없음인_기록에서_하루_횟수_3으로_CanSpin을_물으면_true이다()
    {
        // 준비: 처음 기록 생성
        RouletteRecord record = new RouletteRecord(0, null);

        // 실행: 돌릴 수 있는지 묻기
        bool result = record.CanSpin(Today, 3);

        // 확인: true인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 오늘_2번_쓴_기록에서_하루_횟수_3으로_CanSpin을_물으면_true이다()
    {
        // 준비: 2번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(2, Today);

        // 실행: 돌릴 수 있는지 묻기
        bool result = record.CanSpin(Today, 3);

        // 확인: true인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 오늘_3번_쓴_기록에서_하루_횟수_3으로_CanSpin을_물으면_false이다()
    {
        // 준비: 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Today);

        // 실행: 돌릴 수 있는지 묻기
        bool result = record.CanSpin(Today, 3);

        // 확인: false인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 쓴_횟수_0인_기록에서_오늘_TrySpin을_부르면_true를_돌려준다()
    {
        // 준비: 처음 기록 생성
        RouletteRecord record = new RouletteRecord(0, null);

        // 실행: 돌리기 시도
        bool result = record.TrySpin(Today, 3);

        // 확인: 성공인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 쓴_횟수_0인_기록에서_오늘_TrySpin을_부르면_UsedCount는_1이다()
    {
        // 준비: 처음 기록 생성
        RouletteRecord record = new RouletteRecord(0, null);

        // 실행: 돌리기 시도
        record.TrySpin(Today, 3);

        // 확인: 쓴 횟수가 1인지 확인
        Assert.That(record.UsedCount, Is.EqualTo(1));
    }

    [Test]
    public void 쓴_횟수_0인_기록에서_오늘_TrySpin을_부르면_LastSpinDate는_오늘이다()
    {
        // 준비: 처음 기록 생성
        RouletteRecord record = new RouletteRecord(0, null);

        // 실행: 돌리기 시도
        record.TrySpin(Today, 3);

        // 확인: 마지막 날짜가 오늘인지 확인
        Assert.That(record.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_2번_쓴_기록에서_하루_횟수_3으로_TrySpin을_부르면_true를_돌려주고_UsedCount는_3이다()
    {
        // 준비: 2번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(2, Today);

        // 실행: 돌리기 시도
        bool result = record.TrySpin(Today, 3);

        // 확인: 성공과 쓴 횟수 3 확인
        Assert.That(result, Is.True);
        Assert.That(record.UsedCount, Is.EqualTo(3));
    }

    [Test]
    public void 시각이_낀_오늘로_TrySpin을_부르면_LastSpinDate는_그날_0시이다()
    {
        // 준비: 처음 기록과 15시 30분 오늘 생성
        RouletteRecord record = new RouletteRecord(0, null);
        DateTime todayWithTime = new DateTime(2026, 12, 10, 15, 30, 0);

        // 실행: 돌리기 시도
        record.TrySpin(todayWithTime, 3);

        // 확인: 0시로 잘렸는지 확인
        Assert.That(record.LastSpinDate, Is.EqualTo(new DateTime(2026, 12, 10)));
    }

    [Test]
    public void 오늘_3번_쓴_기록에서_하루_횟수_3으로_TrySpin을_부르면_false를_돌려준다()
    {
        // 준비: 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Today);

        // 실행: 돌리기 시도
        bool result = record.TrySpin(Today, 3);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 오늘_3번_쓴_기록에서_TrySpin이_실패한_뒤_UsedCount는_3_그대로다()
    {
        // 준비: 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Today);

        // 실행: 돌리기 시도
        record.TrySpin(Today, 3);

        // 확인: 쓴 횟수가 그대로인지 확인
        Assert.That(record.UsedCount, Is.EqualTo(3));
    }

    [Test]
    public void 오늘_3번_쓴_기록에서_TrySpin이_실패한_뒤_LastSpinDate는_그대로다()
    {
        // 준비: 오늘 날짜로 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Today);

        // 실행: 같은 날 15시로 돌리기 시도
        record.TrySpin(Today.AddHours(15), 3);

        // 확인: 마지막 날짜가 그대로인지 확인
        Assert.That(record.LastSpinDate, Is.EqualTo(Today));
    }

    // 이슈 5: 날짜가 바뀌면 횟수가 다시 채워지는 규칙
    private static readonly DateTime Day5Today = new DateTime(2026, 12, 11);
    private static readonly DateTime Day5Yesterday = new DateTime(2026, 12, 10);
    private static readonly DateTime Day5Tomorrow = new DateTime(2026, 12, 12);

    [Test]
    public void 어제_3번_쓴_기록에서_오늘_하루_횟수_3으로_물으면_남은_횟수는_3이다()
    {
        // 준비: 어제 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Yesterday);

        // 실행: 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Day5Today, 3);

        // 확인: 3인지 확인
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 어제_23시_59분에_2번_쓴_기록에서_오늘_0시_0분으로_물으면_남은_횟수는_3이다()
    {
        // 준비: 어제 23시 59분 기록 생성
        RouletteRecord record = new RouletteRecord(2, Day5Yesterday.AddHours(23).AddMinutes(59));

        // 실행: 오늘 0시 0분으로 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Day5Today, 3);

        // 확인: 3인지 확인
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 오늘_09시에_2번_쓴_기록에서_같은_날_23시로_물으면_남은_횟수는_1이다()
    {
        // 준비: 오늘 9시 기록 생성
        RouletteRecord record = new RouletteRecord(2, Day5Today.AddHours(9));

        // 실행: 같은 날 23시로 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Day5Today.AddHours(23), 3);

        // 확인: 1인지 확인
        Assert.That(remaining, Is.EqualTo(1));
    }

    [Test]
    public void 마지막_날짜가_오늘_23시_59분이고_2번_쓴_기록에서_오늘_0시_0분으로_물으면_남은_횟수는_1이다()
    {
        // 준비: 오늘 23시 59분 기록 생성
        RouletteRecord record = new RouletteRecord(2, Day5Today.AddHours(23).AddMinutes(59));

        // 실행: 오늘 0시 0분으로 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Day5Today, 3);

        // 확인: 1인지 확인
        Assert.That(remaining, Is.EqualTo(1));
    }

    [Test]
    public void 마지막_날짜가_내일이고_3번_쓴_기록에서_오늘로_물으면_남은_횟수는_0이다()
    {
        // 준비: 내일 날짜 3번 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Tomorrow);

        // 실행: 오늘로 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Day5Today, 3);

        // 확인: 0인지 확인
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 마지막_날짜가_내일이고_1번_쓴_기록에서_오늘로_물으면_남은_횟수는_2이다()
    {
        // 준비: 내일 날짜 1번 기록 생성
        RouletteRecord record = new RouletteRecord(1, Day5Tomorrow);

        // 실행: 오늘로 남은 횟수 묻기
        int remaining = record.GetRemainingCount(Day5Today, 3);

        // 확인: 2인지 확인
        Assert.That(remaining, Is.EqualTo(2));
    }

    [Test]
    public void 어제_3번_쓴_기록에서_오늘_CanSpin을_물으면_true이다()
    {
        // 준비: 어제 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Yesterday);

        // 실행: 돌릴 수 있는지 묻기
        bool result = record.CanSpin(Day5Today, 3);

        // 확인: true인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 마지막_날짜가_내일이고_3번_쓴_기록에서_오늘_CanSpin을_물으면_false이다()
    {
        // 준비: 내일 날짜 3번 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Tomorrow);

        // 실행: 돌릴 수 있는지 묻기
        bool result = record.CanSpin(Day5Today, 3);

        // 확인: false인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 어제_3번_쓴_기록에서_오늘_TrySpin을_부르면_true를_돌려준다()
    {
        // 준비: 어제 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Yesterday);

        // 실행: 돌리기 시도
        bool result = record.TrySpin(Day5Today, 3);

        // 확인: 성공인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 어제_3번_쓴_기록에서_오늘_TrySpin을_부른_뒤_UsedCount는_1이다()
    {
        // 준비: 어제 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Yesterday);

        // 실행: 돌리기 시도
        record.TrySpin(Day5Today, 3);

        // 확인: 쓴 횟수가 1인지 확인
        Assert.That(record.UsedCount, Is.EqualTo(1));
    }

    [Test]
    public void 어제_3번_쓴_기록에서_오늘_TrySpin을_부른_뒤_LastSpinDate는_오늘_0시이다()
    {
        // 준비: 어제 3번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Yesterday);

        // 실행: 돌리기 시도
        record.TrySpin(Day5Today, 3);

        // 확인: 마지막 날짜가 오늘 0시인지 확인
        Assert.That(record.LastSpinDate, Is.EqualTo(Day5Today));
    }

    [Test]
    public void 어제_1번_쓴_기록에서_오늘_TrySpin을_부른_뒤_UsedCount는_1이다()
    {
        // 준비: 어제 1번 쓴 기록 생성
        RouletteRecord record = new RouletteRecord(1, Day5Yesterday);

        // 실행: 돌리기 시도
        record.TrySpin(Day5Today, 3);

        // 확인: 어제 횟수에 더하지 않고 1인지 확인
        Assert.That(record.UsedCount, Is.EqualTo(1));
    }

    [Test]
    public void 마지막_날짜가_내일이고_1번_쓴_기록에서_오늘_TrySpin을_부르면_true를_돌려준다()
    {
        // 준비: 내일 날짜 1번 기록 생성
        RouletteRecord record = new RouletteRecord(1, Day5Tomorrow);

        // 실행: 돌리기 시도
        bool result = record.TrySpin(Day5Today, 3);

        // 확인: 성공인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 마지막_날짜가_내일이고_1번_쓴_기록에서_오늘_TrySpin을_부른_뒤_UsedCount는_2이다()
    {
        // 준비: 내일 날짜 1번 기록 생성
        RouletteRecord record = new RouletteRecord(1, Day5Tomorrow);

        // 실행: 돌리기 시도
        record.TrySpin(Day5Today, 3);

        // 확인: 쓴 횟수가 2인지 확인
        Assert.That(record.UsedCount, Is.EqualTo(2));
    }

    [Test]
    public void 마지막_날짜가_내일이고_1번_쓴_기록에서_오늘_TrySpin을_부른_뒤_LastSpinDate는_내일_그대로이다()
    {
        // 준비: 내일 날짜 1번 기록 생성
        RouletteRecord record = new RouletteRecord(1, Day5Tomorrow);

        // 실행: 돌리기 시도
        record.TrySpin(Day5Today, 3);

        // 확인: 마지막 날짜가 내일 그대로인지 확인
        Assert.That(record.LastSpinDate, Is.EqualTo(Day5Tomorrow));
    }

    [Test]
    public void 날짜를_되돌려_돌린_뒤_내일로_돌아와_남은_횟수를_물으면_1이다()
    {
        // 준비: 내일 날짜 1번 기록 생성
        RouletteRecord record = new RouletteRecord(1, Day5Tomorrow);

        // 실행: 오늘로 돌린 뒤 내일로 남은 횟수 묻기
        record.TrySpin(Day5Today, 3);
        int remaining = record.GetRemainingCount(Day5Tomorrow, 3);

        // 확인: 횟수를 다시 받지 않아 1인지 확인
        Assert.That(remaining, Is.EqualTo(1));
    }

    [Test]
    public void 마지막_날짜가_내일이고_3번_쓴_기록에서_오늘_TrySpin을_부르면_false를_돌려준다()
    {
        // 준비: 내일 날짜 3번 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Tomorrow);

        // 실행: 돌리기 시도
        bool result = record.TrySpin(Day5Today, 3);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 마지막_날짜가_내일이고_3번_쓴_기록에서_TrySpin이_실패한_뒤_상태는_그대로이다()
    {
        // 준비: 내일 날짜 3번 기록 생성
        RouletteRecord record = new RouletteRecord(3, Day5Tomorrow);

        // 실행: 돌리기 시도
        record.TrySpin(Day5Today, 3);

        // 확인: 쓴 횟수와 마지막 날짜가 그대로인지 확인
        Assert.That(record.UsedCount, Is.EqualTo(3));
        Assert.That(record.LastSpinDate, Is.EqualTo(Day5Tomorrow));
    }
}
