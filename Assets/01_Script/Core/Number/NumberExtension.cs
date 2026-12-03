using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드 모음.
public static class NumberExtension
{
    private static readonly string[] Units = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 1000으로 나눌 수 있는 만큼 나누며 단위를 올린다.
        int unitIndex = 0;
        while (unitIndex < Units.Length - 1 && Math.Abs(value) >= 1000)
        {
            value /= 1000;
            unitIndex++;
        }

        // 자릿수에 맞춰 반올림한다.
        int decimals = GetDecimals(value, unitIndex);
        double rounded = Math.Round(value, decimals, MidpointRounding.AwayFromZero);

        // 반올림으로 1000이 되었으면 다음 단위로 올리고 다시 반올림한다.
        if (unitIndex < Units.Length - 1 && Math.Abs(rounded) >= 1000)
        {
            value /= 1000;
            unitIndex++;
            decimals = GetDecimals(value, unitIndex);
            rounded = Math.Round(value, decimals, MidpointRounding.AwayFromZero);
        }

        // 반올림으로 10이나 100을 넘겼으면 소수 자릿수를 줄여 다시 반올림한다.
        int roundedDecimals = GetDecimals(rounded, unitIndex);
        if (roundedDecimals < decimals)
        {
            decimals = roundedDecimals;
            rounded = Math.Round(value, decimals, MidpointRounding.AwayFromZero);
        }

        // 기기 언어와 관계없이 마침표 소수점으로 적고 단위를 붙인다.
        return rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
    }

    private static int GetDecimals(double value, int unitIndex)
    {
        // 단위가 없으면 소수 없이 적는다.
        if (unitIndex == 0)
        {
            return 0;
        }

        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리로 적는다.
        double absolute = Math.Abs(value);
        if (absolute >= 100)
        {
            return 0;
        }

        if (absolute >= 10)
        {
            return 1;
        }

        return 2;
    }
}
