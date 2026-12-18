using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 업그레이드 기획 값 표를 받아 오는 저장소의 약속, 어디서 어떻게 받는지는 구현이 정함
public interface IUpgradeSpecRepository
{
    // 받지 못하면 예외
    UniTask<IReadOnlyList<UpgradeSpec>> LoadAsync();
}