using System;

// 세대별 전국도감 번호 범위 표
public static class PokemonGenerationTable
{
    private static readonly int[] FirstIds = { 1, 152, 252, 387, 494, 650, 722, 810, 906 };
    private static readonly int[] LastIds = { 151, 251, 386, 493, 649, 721, 809, 905, 1025 };

    public static int Count => FirstIds.Length;

    public static int GetFirstId(int generation)
    {
        // 세대 번호 확인 후 첫 번호 반환
        Validate(generation);
        return FirstIds[generation - 1];
    }

    public static int GetLastId(int generation)
    {
        // 세대 번호 확인 후 끝 번호 반환
        Validate(generation);
        return LastIds[generation - 1];
    }

    private static void Validate(int generation)
    {
        // 1부터 세대 수까지만 허용
        if (generation < 1 || generation > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(generation), generation, $"세대는 1부터 {Count}까지다.");
        }
    }
}