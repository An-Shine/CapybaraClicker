using System;

// 룰렛의 원시 값(쓴 횟수, 마지막으로 돌린 날짜)을 읽고 쓰는 저장소의 약속, 저장 방법은 구현이 정함
public interface IRouletteRepository
{
    // 없거나 읽을 수 없으면 0
    int LoadUsedCount();

    // 없거나 읽을 수 없으면 null
    DateTime? LoadLastSpinDate();

    void Save(int usedCount, DateTime lastSpinDate);
}
