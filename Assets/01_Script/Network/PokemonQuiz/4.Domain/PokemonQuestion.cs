using System;

// 퀴즈 문제 한 개: 도감 번호, 한국어 이름, 이미지 바이트
public sealed class PokemonQuestion
{
    public PokemonQuestion(int id, string koreanName, byte[] imageBytes)
    {
        // 번호 확인
        if (id < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "도감 번호는 1 이상이다.");
        }

        // 이름 확인
        if (string.IsNullOrWhiteSpace(koreanName))
        {
            throw new ArgumentException("한국어 이름이 비어 있다.", nameof(koreanName));
        }

        // 이미지 확인
        if (imageBytes == null || imageBytes.Length == 0)
        {
            throw new ArgumentException("이미지가 비어 있다.", nameof(imageBytes));
        }

        // 값 저장
        Id = id;
        KoreanName = koreanName;
        ImageBytes = imageBytes;
    }

    public int Id { get; }
    public string KoreanName { get; }
    public byte[] ImageBytes { get; }

    public bool IsCorrect(string answer)
    {
        // 입력이 없으면 오답
        if (answer == null)
        {
            return false;
        }

        // 앞뒤 공백 제거 후 비교
        return answer.Trim() == KoreanName;
    }
}