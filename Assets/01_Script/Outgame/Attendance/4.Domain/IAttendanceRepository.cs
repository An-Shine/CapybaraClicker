using System;

// 출석의 원시 값(총 횟수, 마지막으로 받은 날짜)을 읽고 쓰는 저장소의 약속, 저장 방법은 구현이 정함
public interface IAttendanceRepository
{
    // 없거나 읽을 수 없으면 0
    int LoadClaimCount();

    // 없거나 읽을 수 없으면 null
    DateTime? LoadLastClaimDate();

    void Save(int claimCount, DateTime lastClaimDate);
}
