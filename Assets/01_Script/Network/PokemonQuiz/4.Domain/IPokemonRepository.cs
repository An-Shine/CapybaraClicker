using System.Threading.Tasks;

// 포켓몬 문제를 받아 오는 저장소 약속
public interface IPokemonRepository
{
    // 번호의 문제를 받아 옴, 받지 못하면 예외
    Task<PokemonQuestion> LoadQuestionAsync(int id);
}