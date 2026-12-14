using System;

// PokeAPI 응답 JSON을 그대로 옮겨 담는 DTO 모음
// JsonUtility는 필드 이름과 JSON 키가 같아야 채우므로 public 소문자 필드 사용

[Serializable]
public class PokemonDto
{
    public SpritesDto sprites;
}

[Serializable]
public class SpritesDto
{
    public string front_default;
}

[Serializable]
public class PokemonSpeciesDto
{
    public NameEntryDto[] names;
}

[Serializable]
public class NameEntryDto
{
    public string name;
    public LanguageDto language;
}

[Serializable]
public class LanguageDto
{
    public string name;
}