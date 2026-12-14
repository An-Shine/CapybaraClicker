using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// PokeAPI에서 문제 한 개(한국어 이름과 이미지)를 받아 오는 저장소
public sealed class PokeApiPokemonRepository : IPokemonRepository
{
    private const string BaseUrl = "https://pokeapi.co/api/v2";

    public async Task<PokemonQuestion> LoadQuestionAsync(int id)
    {
        // 종 정보에서 한국어 이름 추출
        string speciesJson = await GetTextAsync($"{BaseUrl}/pokemon-species/{id}");
        PokemonSpeciesDto species = JsonUtility.FromJson<PokemonSpeciesDto>(speciesJson);
        string koreanName = FindKoreanName(species, id);

        // 포켓몬 정보에서 이미지 주소 추출
        string pokemonJson = await GetTextAsync($"{BaseUrl}/pokemon/{id}");
        PokemonDto pokemon = JsonUtility.FromJson<PokemonDto>(pokemonJson);
        string imageUrl = pokemon.sprites.front_default;
        if (string.IsNullOrEmpty(imageUrl))
        {
            throw new InvalidOperationException($"{id}번 포켓몬의 이미지 주소가 없다.");
        }

        // 이미지 받기와 문제 생성
        byte[] imageBytes = await GetBytesAsync(imageUrl);
        return new PokemonQuestion(id, koreanName, imageBytes);
    }

    private static string FindKoreanName(PokemonSpeciesDto species, int id)
    {
        // 언어가 ko인 이름 찾기
        foreach (NameEntryDto entry in species.names)
        {
            if (entry.language.name == "ko")
            {
                return entry.name;
            }
        }

        // 한국어 이름이 없으면 예외
        throw new InvalidOperationException($"{id}번 포켓몬의 한국어 이름이 없다.");
    }

    private static async Task<string> GetTextAsync(string url)
    {
        // 받은 바이트를 UTF-8 글로 변환
        byte[] bytes = await GetBytesAsync(url);
        return Encoding.UTF8.GetString(bytes);
    }

    private static async Task<byte[]> GetBytesAsync(string url)
    {
        // 요청 생성과 전송
        using UnityWebRequest request = UnityWebRequest.Get(url);
        await request.SendWebRequest();

        // 실패 시 주소, 응답 코드, 이유를 담은 예외
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException($"요청 실패: {url} ({request.responseCode}) {request.error}");
        }

        // 받은 바이트 반환
        return request.downloadHandler.data;
    }
}
