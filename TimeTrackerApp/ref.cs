using System;
using System.Reflection;

namespace Reflector
{
    class Program
    {
        static void Main()
        {
            var assembly = Assembly.LoadFile(@"E:\__-__\Code\MyProject\Time Traker\TimeTrackerApp\bin\Debug\LottieSharp.dll");
            var type = assembly.GetType("LottieSharp.LottieAnimationView");
            var prop = type.GetProperty("Composition");
            var method = prop.GetSetMethod();
            var instructions = method.GetMethodBody().GetILAsByteArray();
            Console.WriteLine(BitConverter.ToString(instructions));
        }
    }
}
