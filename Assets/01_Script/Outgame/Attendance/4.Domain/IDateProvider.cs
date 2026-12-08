using System;

// 오늘 날짜를 돌려주는 약속
public interface IDateProvider
{
    DateTime Today { get; }
}
