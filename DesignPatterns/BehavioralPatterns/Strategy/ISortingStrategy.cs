using System;
using System.Collections.Generic;
using System.Text;

namespace BehavioralPatterns.Strategy
{
    public interface ISortingStrategy
    {
        void Sort(int[] array);
    }
}
