using System;

public class Range<T> where T : IComparable<T>
{
    public T Min { get; }
    public T Max { get; }

    public Range(T min, T max)
    {
        if (min.CompareTo(max) > 0)
            throw new ArgumentException("Minimum value cannot be greater than maximum value.");

        Min = min;
        Max = max;
    }

    
    public bool IsInRange(T value)
    {
        return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
    }

   
    public double Length()
    {
        // Convert to double for subtraction
        double minDouble = Convert.ToDouble(Min);
        double maxDouble = Convert.ToDouble(Max);
        return maxDouble - minDouble;
    }
}
