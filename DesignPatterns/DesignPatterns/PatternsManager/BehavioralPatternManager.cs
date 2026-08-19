using BehavioralPatterns;
using BehavioralPatterns.Strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.PatternsManager
{
    public class BehavioralPatternManager
    {
        public void ExecuteBehavioralPattern()
        {
            ExecuteStrategyPattern();
        }

        private void ExecuteStrategyPattern()
        {
            Director director = new Director();
            ISortingStrategy sortingStrategy = new QuickSort();
            director.SortArray(new int[] { 5, 2, 9, 1, 5, 6 }, sortingStrategy);
            sortingStrategy = new MergeSort();
            director.SortArray(new int[] { 5, 2, 9, 1, 5, 6 }, sortingStrategy);
        } 
    }
}
