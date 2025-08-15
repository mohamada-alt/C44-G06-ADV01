using System.Collections;

class Program
{
    static void Main()
    {
        #region Q1
        Range<int> intRange = new Range<int>(5, 15);
        Console.WriteLine(intRange.IsInRange(10));
        Console.WriteLine(intRange.IsInRange(20));
        Console.WriteLine(intRange.Length());

        Range<double> doubleRange = new Range<double>(1.5, 4.2);
        Console.WriteLine(doubleRange.IsInRange(2.7));
        Console.WriteLine(doubleRange.Length());
        #endregion

        #region Q2

        ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5 };

        Console.WriteLine("Before reversing:");
        foreach (var item in numbers)
        {
            Console.Write(item + " ");
        }


        ArrayListReverser.Reverse(numbers);

        Console.WriteLine("\nAfter reversing:");
        foreach (var item in numbers)
        {
            Console.Write(item + " ");
        }

        #endregion

        #region Q3

        List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };

        List<int> evens = EvenNumberFilter.GetEvenNumbers(numbers);

        Console.WriteLine("Even numbers:");
        foreach (int num in evens)
        {
            Console.Write(num + " ");
        }

        #endregion

    }
}
