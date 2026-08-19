using BehavioralPatterns;
using BehavioralPatterns.Strategy;
using DesignPatterns.PatternsManager;

namespace DesignPatterns
{
    internal class Program
    {
        static void Main(string[] args)
        {
           BehavioralPatternManager behavioralPatternManager = new BehavioralPatternManager();
           behavioralPatternManager.ExecuteBehavioralPattern();

        }
    }
}
