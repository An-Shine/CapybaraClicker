using System;
using NUnit.Framework;

// 출석 기록의 받기 가능 판정, 받기, 다음 칸 계산이 정해 둔 규칙을 지키는지 확인하는 테스트
public class AttendanceRecordTests
{
    private static DateTime Dec(int day, int hour = 0, int minute = 0)
    {
        return new DateTime(2026, 12, day, hour, minute, 0);
    }

    [Test]
    public void 총_횟수_0_날짜_없음에서_12월_8일에_받으면_true를_돌려준다()
    {
        // 준비: 총 횟수 0, 날짜 없는 기록 생성
        AttendanceRecord record = new AttendanceRecord(0, null);

        // 실행: 12월 8일 받기
        bool result = record.TryClaim(Dec(8));

        // 확인: true인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 총_횟수_0_날짜_없음에서_12월_8일에_받으면_ClaimCount는_1이다()
    {
        // 준비: 총 횟수 0, 날짜 없는 기록 생성
        AttendanceRecord record = new AttendanceRecord(0, null);

        // 실행: 12월 8일 받기
        record.TryClaim(Dec(8));

        // 확인: 총 횟수가 1인지 확인
        Assert.That(record.ClaimCount, Is.EqualTo(1));
    }

    [Test]
    public void 총_횟수_0_날짜_없음에서_12월_8일에_받으면_LastClaimDate는_12월_8일이다()
    {
        // 준비: 총 횟수 0, 날짜 없는 기록 생성
        AttendanceRecord record = new AttendanceRecord(0, null);

        // 실행: 12월 8일 받기
        record.TryClaim(Dec(8));

        // 확인: 마지막 날짜가 12월 8일인지 확인
        Assert.That(record.LastClaimDate, Is.EqualTo(Dec(8)));
    }

    [Test]
    public void 총_횟수_0_날짜_없음에서_12월_8일에_받으면_NextDay는_2이다()
    {
        // 준비: 총 횟수 0, 날짜 없는 기록 생성
        AttendanceRecord record = new AttendanceRecord(0, null);

        // 실행: 12월 8일 받기
        record.TryClaim(Dec(8));

        // 확인: 다음 칸이 2인지 확인
        Assert.That(record.NextDay, Is.EqualTo(2));
    }

    [Test]
    public void 총_횟수_0인_기록이면_NextDay는_1이다()
    {
        // 준비: 총 횟수 0 기록 생성
        AttendanceRecord record = new AttendanceRecord(0, null);

        // 실행·확인: 다음 칸이 1인지 확인
        Assert.That(record.NextDay, Is.EqualTo(1));
    }

    [Test]
    public void 총_횟수_0_날짜_없음인_기록에서_12월_8일에_물으면_CanClaim은_true이다()
    {
        // 준비: 총 횟수 0, 날짜 없는 기록 생성
        AttendanceRecord record = new AttendanceRecord(0, null);

        // 실행·확인: 12월 8일에 받을 수 있는지 확인
        Assert.That(record.CanClaim(Dec(8)), Is.True);
    }

    [Test]
    public void 기록이_12월_8일에_받은_기록에서_12월_9일에_물으면_CanClaim은_true이다()
    {
        // 준비: 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8));

        // 실행·확인: 12월 9일에 받을 수 있는지 확인
        Assert.That(record.CanClaim(Dec(9)), Is.True);
    }

    [Test]
    public void 총_횟수_1_12월_8일에_받은_기록에서_12월_8일에_다시_받으면_false를_돌려준다()
    {
        // 준비: 총 횟수 1, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8));

        // 실행: 같은 날 받기
        bool result = record.TryClaim(Dec(8));

        // 확인: false인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 총_횟수_1_12월_8일에_받은_기록에서_같은_날_받기에_실패하면_ClaimCount는_1_그대로이다()
    {
        // 준비: 총 횟수 1, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8));

        // 실행: 같은 날 받기
        record.TryClaim(Dec(8));

        // 확인: 총 횟수가 그대로인지 확인
        Assert.That(record.ClaimCount, Is.EqualTo(1));
    }

    [Test]
    public void 총_횟수_1_12월_8일에_받은_기록에서_같은_날_받기에_실패하면_LastClaimDate는_12월_8일_그대로이다()
    {
        // 준비: 총 횟수 1, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8));

        // 실행: 같은 날 받기
        record.TryClaim(Dec(8));

        // 확인: 마지막 날짜가 그대로인지 확인
        Assert.That(record.LastClaimDate, Is.EqualTo(Dec(8)));
    }

    [Test]
    public void 기록이_12월_8일_0시에_받은_기록에서_12월_8일_23시_59분으로_물으면_CanClaim은_false이다()
    {
        // 준비: 12월 8일 00:00에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8, 0, 0));

        // 실행·확인: 같은 날 23:59에 받을 수 없는지 확인
        Assert.That(record.CanClaim(Dec(8, 23, 59)), Is.False);
    }

    [Test]
    public void 기록이_12월_8일_23시_59분에_받은_기록에서_12월_9일_0시로_물으면_CanClaim은_true이다()
    {
        // 준비: 12월 8일 23:59에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8, 23, 59));

        // 실행·확인: 12월 9일 00:00에 받을 수 있는지 확인
        Assert.That(record.CanClaim(Dec(9, 0, 0)), Is.True);
    }

    [Test]
    public void 총_횟수_1_12월_8일에_받은_기록에서_12월_7일로_받으면_false를_돌려준다()
    {
        // 준비: 총 횟수 1, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8));

        // 실행: 과거 날짜로 받기
        bool result = record.TryClaim(Dec(7));

        // 확인: false인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 총_횟수_1_12월_8일에_받은_기록에서_12월_7일_받기에_실패하면_ClaimCount는_1_그대로이다()
    {
        // 준비: 총 횟수 1, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8));

        // 실행: 과거 날짜로 받기
        record.TryClaim(Dec(7));

        // 확인: 총 횟수가 그대로인지 확인
        Assert.That(record.ClaimCount, Is.EqualTo(1));
    }

    [Test]
    public void 총_횟수_1_12월_8일에_받은_기록에서_12월_7일_받기에_실패하면_LastClaimDate는_12월_8일_그대로이다()
    {
        // 준비: 총 횟수 1, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8));

        // 실행: 과거 날짜로 받기
        record.TryClaim(Dec(7));

        // 확인: 마지막 날짜가 그대로인지 확인
        Assert.That(record.LastClaimDate, Is.EqualTo(Dec(8)));
    }

    [Test]
    public void 총_횟수_7_12월_8일에_받은_기록에서_12월_9일에_받으면_true를_돌려준다()
    {
        // 준비: 총 횟수 7, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(7, Dec(8));

        // 실행: 12월 9일 받기
        bool result = record.TryClaim(Dec(9));

        // 확인: true인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 총_횟수_7_12월_8일에_받은_기록에서_12월_9일에_받으면_ClaimCount는_8이다()
    {
        // 준비: 총 횟수 7, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(7, Dec(8));

        // 실행: 12월 9일 받기
        record.TryClaim(Dec(9));

        // 확인: 총 횟수가 8인지 확인
        Assert.That(record.ClaimCount, Is.EqualTo(8));
    }

    [Test]
    public void 총_횟수_7_12월_8일에_받은_기록에서_12월_9일에_받으면_NextDay는_2이다()
    {
        // 준비: 총 횟수 7, 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(7, Dec(8));

        // 실행: 12월 9일 받기
        record.TryClaim(Dec(9));

        // 확인: 다음 칸이 2인지 확인
        Assert.That(record.NextDay, Is.EqualTo(2));
    }

    [Test]
    public void 총_횟수_6인_기록이면_NextDay는_7이다()
    {
        // 준비: 총 횟수 6 기록 생성
        AttendanceRecord record = new AttendanceRecord(6, Dec(8));

        // 실행·확인: 다음 칸이 7인지 확인
        Assert.That(record.NextDay, Is.EqualTo(7));
    }

    [Test]
    public void 총_횟수_7인_기록이면_NextDay는_1이다()
    {
        // 준비: 총 횟수 7 기록 생성
        AttendanceRecord record = new AttendanceRecord(7, Dec(8));

        // 실행·확인: 다음 칸이 1인지 확인
        Assert.That(record.NextDay, Is.EqualTo(1));
    }

    [Test]
    public void 총_횟수_14인_기록이면_NextDay는_1이다()
    {
        // 준비: 총 횟수 14 기록 생성
        AttendanceRecord record = new AttendanceRecord(14, Dec(8));

        // 실행·확인: 다음 칸이 1인지 확인
        Assert.That(record.NextDay, Is.EqualTo(1));
    }

    [Test]
    public void 총_횟수_3_12월_5일에_받은_기록이면_받기_전_NextDay는_4이다()
    {
        // 준비: 총 횟수 3, 12월 5일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(3, Dec(5));

        // 실행·확인: 다음 칸이 4인지 확인
        Assert.That(record.NextDay, Is.EqualTo(4));
    }

    [Test]
    public void 총_횟수_3_12월_5일에_받은_기록에서_12월_8일에_받으면_true를_돌려준다()
    {
        // 준비: 총 횟수 3, 12월 5일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(3, Dec(5));

        // 실행: 12월 8일 받기
        bool result = record.TryClaim(Dec(8));

        // 확인: true인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 총_횟수_3_12월_5일에_받은_기록에서_12월_8일에_받으면_ClaimCount는_4이다()
    {
        // 준비: 총 횟수 3, 12월 5일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(3, Dec(5));

        // 실행: 12월 8일 받기
        record.TryClaim(Dec(8));

        // 확인: 총 횟수가 4인지 확인
        Assert.That(record.ClaimCount, Is.EqualTo(4));
    }

    [Test]
    public void 총_횟수_3_12월_5일에_받은_기록에서_12월_8일에_받으면_NextDay는_5이다()
    {
        // 준비: 총 횟수 3, 12월 5일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(3, Dec(5));

        // 실행: 12월 8일 받기
        record.TryClaim(Dec(8));

        // 확인: 다음 칸이 5인지 확인
        Assert.That(record.NextDay, Is.EqualTo(5));
    }

    [Test]
    public void 총_횟수_0으로_만들면_예외_없이_만들어진다()
    {
        // 실행·확인: 총 횟수 0 생성이 예외 없이 되는지 확인
        Assert.DoesNotThrow(() => new AttendanceRecord(0, null));
    }

    [Test]
    public void 총_횟수_음수_1로_만들면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행·확인: 총 횟수 -1 생성이 예외를 던지는지 확인
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceRecord(-1, null));
    }

    [Test]
    public void 기록이_12월_8일에_받은_기록에서_12월_7일로_물으면_CanClaim은_false이다()
    {
        // 준비: 12월 8일에 받은 기록 생성
        AttendanceRecord record = new AttendanceRecord(1, Dec(8));

        // 실행·확인: 과거 날짜로 받을 수 없는지 확인
        Assert.That(record.CanClaim(Dec(7)), Is.False);
    }
}
