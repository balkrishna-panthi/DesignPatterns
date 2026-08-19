using System;
using System.Collections.Generic;
using System.Text;

namespace BehavioralPatterns.Strategy
{
    public class SortingContext
    {
        private ISortingStrategy sortingStrategy;

        public SortingContext(ISortingStrategy sortingStrategy)
        {
            this.sortingStrategy = sortingStrategy;
        }

        public void SetSortingStrategy(ISortingStrategy sortingStrategy)
        {
            this.sortingStrategy = sortingStrategy;
        }

        public void PerformSort(int[] array)
        {
            sortingStrategy.Sort(array);
        }
    }

}
