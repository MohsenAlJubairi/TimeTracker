using System;
using System.IO;
using LottieSharp;

namespace TestLottie
{
    class Program
    {
        [STAThread]
        static void Main()
        {
            try {
                var comp = LottieCompositionFactory.FromFileSync("E:\\__-__\\Code\\MyProject\\Time Traker\\TimeTrackerApp\\bin\\Debug\\UI\\Assets\\splash.json");
                Console.WriteLine("Comp is: " + (comp == null ? "null" : "loaded"));
            } catch (Exception ex) {
                Console.WriteLine(ex);
            }
        }
    }
}
