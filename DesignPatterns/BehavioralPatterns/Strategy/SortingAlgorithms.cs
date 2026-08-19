using System;
using System.Collections.Generic;
using System.Text;

namespace BehavioralPatterns.Strategy
{
   
    public class BubbleSort : ISortingStrategy
    {
        public void Sort(int[] array)
        {
           Console.WriteLine("Sorting using Bubble Sort");
            // Implement bubble sort algorithm here
        }
    }

    public class QuickSort : ISortingStrategy
    {
        public void Sort(int[] array)
        {
            Console.WriteLine("Sorting using Quick Sort");
            // Implement quick sort algorithm here
        }
    }

    public class MergeSort : ISortingStrategy
    {
        public void Sort(int[] array)
        {
            Console.WriteLine("Sorting using Merge Sort");
            // Implement merge sort algorithm here
        }
    }
}
