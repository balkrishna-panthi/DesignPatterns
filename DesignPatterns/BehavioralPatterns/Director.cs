using BehavioralPatterns.Strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace BehavioralPatterns
{
    public class Director
    {
        #region Strategy Pattern
        private readonly SortingContext sortingContext = new SortingContext(new BubbleSort());
        public void SortArray(int[] array, ISortingStrategy sortingStrategy)
        {
            sortingContext.SetSortingStrategy(sortingStrategy);
            sortingContext.PerformSort(array);
        } 
        #endregion


    }
}
