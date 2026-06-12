using System;
using UnityEngine;

[Serializable]
public class MonthDay
{
    [SerializeField, Range(1, 12)] private int month = 1;
    [SerializeField, Range(1, 31)] private int day = 1;

    public int Month => month;
    public int Day => day;

    public MonthDay(int month, int day)
    {
        this.month = month;
        this.day = day;
    }

    public bool IsValid()
    {
        return month >= 1 &&
               month <= 12 &&
               day >= 1 &&
               day <= DateTime.DaysInMonth(2000, month);
    }

    public DateTime ToReferenceDate()
    {
        return new DateTime(2000, month, day);
    }

    public override string ToString()
    {
        return ToReferenceDate().ToString("MMMM d");
    }
}