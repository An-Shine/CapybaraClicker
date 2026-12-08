using System;

// 기기 현지 날짜를 돌려주는 구현, DateTime.Now를 읽는 유일한 곳
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today => DateTime.Now.Date;
}
