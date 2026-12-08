using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// 피버 기획 값 표의 검사가 규칙대로 동작하는지 확인하는 테스트
public class FeverSpecTableTests
{
    private FeverSpecTableSO _table;

    [TearDown]
    public void TearDown()
    {
        // 정리: 테스트에서 만든 SO 삭제
        if (_table != null)
        {
            Object.DestroyImmediate(_table);
        }
    }

    // 직렬화 전용 필드를 리플렉션으로 채운 표를 만드는 도우미
    private FeverSpecTableSO CreateTable(int clicks, float duration, float multiplier)
    {
        _table = ScriptableObject.CreateInstance<FeverSpecTableSO>();
        SetField("_clicksToFever", clicks);
        SetField("_duration", duration);
        SetField("_damageMultiplier", multiplier);
        return _table;
    }

    private void SetField(string name, object value)
    {
        typeof(FeverSpecTableSO).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(_table, value);
    }

    [Test]
    public void 클릭_수_30_피버_시간_10_배율_2이면_true를_돌려준다()
    {
        // 준비: 정상 표 생성
        FeverSpecTableSO table = CreateTable(30, 10f, 2f);

        // 실행·확인: 검사 통과 확인
        Assert.That(table.TryValidate(out string _), Is.True);
    }

    [Test]
    public void 클릭_수_1_피버_시간_10_배율_2이면_true다()
    {
        // 준비: 클릭 수 경계 표 생성
        FeverSpecTableSO table = CreateTable(1, 10f, 2f);

        // 실행·확인: 검사 통과 확인
        Assert.That(table.TryValidate(out string _), Is.True);
    }

    [Test]
    public void 피버_시간_0점01이면_true다()
    {
        // 준비: 피버 시간 경계 표 생성
        FeverSpecTableSO table = CreateTable(30, 0.01f, 2f);

        // 실행·확인: 검사 통과 확인
        Assert.That(table.TryValidate(out string _), Is.True);
    }

    [Test]
    public void 배율_1점01이면_true다()
    {
        // 준비: 배율 경계 표 생성
        FeverSpecTableSO table = CreateTable(30, 10f, 1.01f);

        // 실행·확인: 검사 통과 확인
        Assert.That(table.TryValidate(out string _), Is.True);
    }

    [Test]
    public void 클릭_수_0이면_false이고_error에_0이_들어_있다()
    {
        // 준비: 클릭 수 0 표 생성
        FeverSpecTableSO table = CreateTable(0, 10f, 2f);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("0"));
    }

    [Test]
    public void 클릭_수_마이너스_1이면_false이고_error에_마이너스_1이_들어_있다()
    {
        // 준비: 클릭 수 -1 표 생성
        FeverSpecTableSO table = CreateTable(-1, 10f, 2f);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("-1"));
    }

    [Test]
    public void 피버_시간_0이면_false이고_error에_0이_들어_있다()
    {
        // 준비: 피버 시간 0 표 생성
        FeverSpecTableSO table = CreateTable(30, 0f, 2f);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("0"));
    }

    [Test]
    public void 피버_시간_마이너스_1이면_false이고_error에_마이너스_1이_들어_있다()
    {
        // 준비: 피버 시간 -1 표 생성
        FeverSpecTableSO table = CreateTable(30, -1f, 2f);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("-1"));
    }

    [Test]
    public void 피버_시간_무한대이면_false이고_error에_피버_시간_값이_들어_있다()
    {
        // 준비: 피버 시간 무한대 표 생성
        FeverSpecTableSO table = CreateTable(30, float.PositiveInfinity, 2f);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain(float.PositiveInfinity.ToString()));
    }

    [Test]
    public void 피버_시간_NaN이면_false이고_error에_피버_시간_값이_들어_있다()
    {
        // 준비: 피버 시간 NaN 표 생성
        FeverSpecTableSO table = CreateTable(30, float.NaN, 2f);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain(float.NaN.ToString()));
    }

    [Test]
    public void 배율_1이면_false이고_error에_1이_들어_있다()
    {
        // 준비: 배율 1 표 생성
        FeverSpecTableSO table = CreateTable(30, 10f, 1f);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("1"));
    }

    [Test]
    public void 배율_0점5이면_false이고_error에_0점5가_들어_있다()
    {
        // 준비: 배율 0.5 표 생성
        FeverSpecTableSO table = CreateTable(30, 10f, 0.5f);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain(0.5f.ToString()));
    }

    [Test]
    public void 배율_무한대이면_false이고_error에_배율_값이_들어_있다()
    {
        // 준비: 배율 무한대 표 생성
        FeverSpecTableSO table = CreateTable(30, 10f, float.PositiveInfinity);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain(float.PositiveInfinity.ToString()));
    }

    [Test]
    public void 배율_NaN이면_false이고_error에_배율_값이_들어_있다()
    {
        // 준비: 배율 NaN 표 생성
        FeverSpecTableSO table = CreateTable(30, 10f, float.NaN);

        // 실행: 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain(float.NaN.ToString()));
    }
}
