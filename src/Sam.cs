using System;
using System.Runtime.InteropServices;
using System.Threading;

[assembly: System.Reflection.AssemblyTitle("Sam Altman")]
[assembly: System.Reflection.AssemblyProduct("Sam Altman")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

class Sam {
    const long MB = 1048576;
    [StructLayout(LayoutKind.Sequential)]
    class Memory {
        public uint size = 64, load;
        public long total, free, commit, remaining, space, available, extended;
    }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx([In,Out] Memory data);
    [DllImport("kernel32.dll")] static extern IntPtr VirtualAlloc(IntPtr address, UIntPtr size, uint flags, uint access);
    [DllImport("kernel32.dll")] static extern bool VirtualFree(IntPtr address, UIntPtr size, uint flags);
    static Memory ram = new Memory();
    static bool Stop() {
        while (!Console.IsInputRedirected && Console.KeyAvailable)
            if (Console.ReadKey(true).Key == ConsoleKey.Escape) return true;
        return false;
    }
    static void Main(string[] args) {
        Environment.ExitCode = 1;
        if (args.Length > 1 || (args.Length == 1 && args[0] != "--test")) {
            Console.WriteLine("Sam only knows one trick: --test");
            return;
        }
        bool first;
        using (var session = new Mutex(false, @"Local\SamAltmanRam_3B1C129F", out first)) {
            if (!first) { Console.WriteLine("One Sam is plenty."); return; }
            Run(args.Length == 1);
        }
    }

    static void Run(bool test) {
        if (!test) Console.Title = "Sam Altman";
        if (!GlobalMemoryStatusEx(ram)) return;
        long target = ram.free * 4 / 5 / MB;
        if (test) target = Math.Min(256,target);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Sam Altman connected to your PC...");
        Console.ResetColor();
        Console.WriteLine("You had {0:N0} MiB of free space. Sam claimed {1:N0} MiB.",ram.free/MB,target);
        Console.WriteLine("Press ESC or Ctrl+C to Disconnect Sam from your computer.");
        long used = 0, baseline = Math.Max(0,target-200), goal = target;
        var random = new Random();
        int turns = 0;
        IntPtr pool = VirtualAlloc(IntPtr.Zero,(UIntPtr)(200*MB),0x2000,4);
        if (pool == IntPtr.Zero) return;
        while (GlobalMemoryStatusEx(ram)) {
            if (Stop()) { Environment.ExitCode = test ? 1 : 0; return; }
            long room = Math.Min(ram.free,ram.remaining)/MB - 1024;
            if (room < 0) { Console.WriteLine("\nSam left before Windows could complain."); return; }
            Console.Write("\rSam ate {0,7} MiB  |  Chrome gets the last {1,7} MiB  ",used,ram.free/MB);
            if (used == goal) {
                if (test && ++turns == 5) { Environment.ExitCode = 0; Console.WriteLine("\nSam passed the vibe check."); return; }
                goal = goal == target ? Math.Max(baseline,target-random.Next(150,201)) : target;
            }
            bool startup = used < baseline;
            int chunk = (int)(startup ? Math.Min(32,baseline-used) : Math.Min(random.Next(4,17),Math.Abs(goal-used)));
            UIntPtr size = (UIntPtr)(chunk*MB);
            if (used > goal) {
                IntPtr tail = IntPtr.Add(pool,(int)((used-baseline-chunk)*MB));
                if (!VirtualFree(tail,size,0x4000)) { Console.WriteLine("\nSam dropped the RAM."); return; }
                used -= chunk;
            } else {
                if (room < chunk) { Console.WriteLine("\nSam saved the last GiB for dessert."); return; }
                IntPtr address = startup ? IntPtr.Zero : IntPtr.Add(pool,(int)((used-baseline)*MB));
                IntPtr block = VirtualAlloc(address,size,startup ? 0x3000u : 0x1000u,4);
                if (block == IntPtr.Zero) { Console.WriteLine("\nWindows declined Sam's card."); return; }
                for (int i=0;i<chunk*MB;i+=4096) Marshal.WriteByte(block,i,1);
                used += chunk;
            }
            Thread.Sleep(test ? 1 : startup ? 10 : random.Next(80,201));
        }
    }
}
