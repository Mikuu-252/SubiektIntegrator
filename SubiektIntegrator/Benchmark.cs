using System;
using System.Diagnostics;


namespace SubiektIntegrator
{
    internal class Benchmark : IDisposable
    {
        private readonly string Name;
        private readonly Stopwatch sw;
        private readonly long BytesBefore;
            
        public Benchmark(string name)
        {
            Name = name;
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            BytesBefore = GC.GetAllocatedBytesForCurrentThread();
            sw = Stopwatch.StartNew();
        }

        public void Dispose()
        {
            sw.Stop();
            long bytesAfter = GC.GetAllocatedBytesForCurrentThread();
            long allocatedBytes = bytesAfter - BytesBefore;
            double allocatedMB = allocatedBytes / (1024.0 * 1024.0);

            Console.WriteLine($"[{Name}] Czas: {sw.ElapsedMilliseconds} ms | RAM: {allocatedMB:F2} MB ({allocatedBytes:N0} B)");
        }

        public static Benchmark Start(string name) => new Benchmark(name);
    }
}
