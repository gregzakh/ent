using System;
using System.IO;
using System.Linq;

namespace Entropy;

internal sealed class Program
{
    static void Main(string[] args)
    {
        if (1 != args.Length)
        {
            var ai = new AssemblyInfo();
            Console.WriteLine(Utils.StrMsg(
              $"{ai.Title} v{ai.Version} - {ai.Description}\n" +
              $"Usage: {ai.Title} <file>"
            ));
            return;
        }

        try
        {
            var file = Path.GetFullPath(args[0]);
            Console.WriteLine(Utils.StrMsg(
            $"{Math.Round(Utils.Entropy(File.ReadAllBytes(file)), 3)} *{file}"
            ));
        }
        catch (Exception e)
        {
            Console.WriteLine(Utils.StrMsg($"{e.Message}"));
        }
    }
}
