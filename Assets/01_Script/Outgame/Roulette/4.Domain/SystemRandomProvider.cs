using System;

// System.Random으로 난수를 돌려주는 구현
public class SystemRandomProvider : IRandomProvider
{
    private readonly Random _random = new Random();

    public double NextDouble()
    {
        // 0 이상 1 미만 난수
        return _random.NextDouble();
    }
}
