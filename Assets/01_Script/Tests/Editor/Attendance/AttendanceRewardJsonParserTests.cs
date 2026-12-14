using NUnit.Framework;

// 서버 JSON 배열을 출석 보상 표로 바꾸는 파서가 정해 둔 규칙을 지키는지 확인하는 테스트
public class AttendanceRewardJsonParserTests
{
    private const string ServerJson = "[{\"day\":1,\"type\":\"Gem\",\"amount\":999},{\"day\":2,\"type\":\"Gem\",\"amount\":999},{\"day\":3,\"type\":\"Gem\",\"amount\":3000},{\"day\":4,\"type\":\"Gem\",\"amount\":4000},{\"day\":5,\"type\":\"Gem\",\"amount\":5000},{\"day\":6,\"type\":\"Gem\",\"amount\":5000},{\"day\":7,\"type\":\"Gem\",\"amount\":7000}]";

    [Test]
    public void 서버_JSON이면_7줄_표를_만든다()
    {
        // 실행: 서버가 주는 JSON 파싱
        bool result = AttendanceRewardJsonParser.TryParse(ServerJson, out AttendanceRewardTable table, out _);

        // 확인: 성공과 7줄인지 확인
        Assert.That(result, Is.True);
        Assert.That(table.Rewards.Count, Is.EqualTo(7));
    }

    [Test]
    public void 서버_JSON의_3일째는_젬_3000이다()
    {
        // 실행: 서버가 주는 JSON 파싱
        AttendanceRewardJsonParser.TryParse(ServerJson, out AttendanceRewardTable table, out _);

        // 확인: 3일째 재화와 금액 확인
        Assert.That(table.Rewards[2].CurrencyType, Is.EqualTo(CurrencyType.Gem));
        Assert.That(table.Rewards[2].Amount, Is.EqualTo(3000));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void 빈_응답이면_false와_비어_있다는_이유를_돌려준다(string json)
    {
        // 실행: 빈 응답 파싱
        bool result = AttendanceRewardJsonParser.TryParse(json, out AttendanceRewardTable table, out string error);

        // 확인: 실패, 표 없음, 이유 문구 확인
        Assert.That(result, Is.False);
        Assert.That(table, Is.Null);
        Assert.That(error, Does.Contain("비어"));
    }

    [Test]
    public void JSON이_아닌_글이면_예외_없이_false와_이유를_돌려준다()
    {
        // 실행: JSON이 아닌 글 파싱
        bool result = AttendanceRewardJsonParser.TryParse("[not json", out AttendanceRewardTable table, out string error);

        // 확인: 실패, 표 없음, 이유 문구 확인
        Assert.That(result, Is.False);
        Assert.That(table, Is.Null);
        Assert.That(error, Does.Contain("JSON"));
    }

    [Test]
    public void 배열이_아닌_객체이면_false와_배열_이유를_돌려준다()
    {
        // 실행: 배열이 아닌 객체 파싱
        bool result = AttendanceRewardJsonParser.TryParse("{\"day\":1}", out AttendanceRewardTable table, out string error);

        // 확인: 실패, 표 없음, 이유 문구 확인
        Assert.That(result, Is.False);
        Assert.That(table, Is.Null);
        Assert.That(error, Does.Contain("배열"));
    }

    [Test]
    public void day_순서가_섞이면_false와_day_이유를_돌려준다()
    {
        // 준비: day가 1, 3, 2 순서인 JSON
        string json = "[{\"day\":1,\"type\":\"Gem\",\"amount\":1},{\"day\":3,\"type\":\"Gem\",\"amount\":1},{\"day\":2,\"type\":\"Gem\",\"amount\":1}]";

        // 실행: 파싱
        bool result = AttendanceRewardJsonParser.TryParse(json, out AttendanceRewardTable table, out string error);

        // 확인: 실패, 표 없음, 이유 문구 확인
        Assert.That(result, Is.False);
        Assert.That(table, Is.Null);
        Assert.That(error, Does.Contain("day"));
    }

    [TestCase("Ruby")]
    [TestCase("Count")]
    public void 지급할_수_없는_재화이면_false와_재화_이유를_돌려준다(string type)
    {
        // 준비: 2일째 재화가 지급할 수 없는 값인 JSON
        string json = "[{\"day\":1,\"type\":\"Gem\",\"amount\":1},{\"day\":2,\"type\":\"" + type + "\",\"amount\":1}]";

        // 실행: 파싱
        bool result = AttendanceRewardJsonParser.TryParse(json, out AttendanceRewardTable table, out string error);

        // 확인: 실패, 표 없음, 이유 문구 확인
        Assert.That(result, Is.False);
        Assert.That(table, Is.Null);
        Assert.That(error, Does.Contain("2일째 재화"));
    }

    [Test]
    public void 재화_이름이_소문자여도_읽는다()
    {
        // 준비: 재화가 소문자 gem인 JSON
        string json = "[{\"day\":1,\"type\":\"gem\",\"amount\":10}]";

        // 실행: 파싱
        bool result = AttendanceRewardJsonParser.TryParse(json, out AttendanceRewardTable table, out _);

        // 확인: 성공과 젬인지 확인
        Assert.That(result, Is.True);
        Assert.That(table.Rewards[0].CurrencyType, Is.EqualTo(CurrencyType.Gem));
    }

    [Test]
    public void 빈_배열이면_빈_표를_만든다()
    {
        // 실행: 빈 배열 파싱
        bool result = AttendanceRewardJsonParser.TryParse("[]", out AttendanceRewardTable table, out _);

        // 확인: 성공과 0줄인지 확인
        Assert.That(result, Is.True);
        Assert.That(table.Rewards.Count, Is.EqualTo(0));
    }
}
