namespace Gna.Example
{
    internal static partial class Program
    { 
        static async Task RunSsimExamples()
        {
            Console.Clear();
            Console.WriteLine("SSIM Examples");
            Console.WriteLine("Which to run? (enter number and press [Enter] key)"); 
            Console.WriteLine("[1] Synchronously reading and writing to/from SSIM file");
            Console.WriteLine("[2] Asynchronously reading and writing to/from compressed SSIM file");
            Console.WriteLine("[3] Reading from non compliant IATA SSIM file");
            Console.WriteLine("[4] Display previous,current and next IATA seasons");
            Console.WriteLine("[5] Read SSIM file metadata");
            Console.WriteLine("[6] Write SSIM file metadata");
            
            var nbr = Console.ReadLine();

            if (int.TryParse(nbr, out var choice))
            {
                switch (choice)
                {
                    case 1:
                        FileSynchronousReadWriteExample();
                        break;
                    case 2:
                        await ZipFileAsynchronousReadWriteExample();
                        break;
                    case 3:
                        Example03_ReadIATANonCompliantExample();
                        break;
                    case 4:
                        Example04_IataSeasonExample();
                        break;
                    case 5:
                        Example05_ReadMetadataExample();
                        break;
                    case 6:
                        Example06_WriteMetdataExample();
                        break;
                }
            }
        }
        static async Task RunSlotExamples()
        {
            Console.Clear();
            Console.WriteLine("SLOT Examples");
            Console.WriteLine("Which to run? (enter number and press [Enter] key)");
            Console.WriteLine("[1] Synchronously reading and writing SIR slot message file");

            var nbr = Console.ReadLine();

            if (int.TryParse(nbr, out var choice))
            {
                switch (choice)
                {
                    case 1:
                        SlotFileSynchronousReadWriteExample();
                        break; 
                }
            }
        }
        
        static Task Main(string[] _)
        {
            Console.WriteLine("Which example to run? (enter and press [Enter] key)");
            Console.WriteLine("");
            Console.WriteLine("[1] SSIM file examples");
            Console.WriteLine("[2] SLOT file examples");

            var nbr = Console.ReadLine();

            if (int.TryParse(nbr, out var choice))
            {
                switch (choice)
                {
                    case 1:
                        return RunSsimExamples();
                    case 2:
                        return RunSlotExamples();
                }
            }

            return Task.CompletedTask;
        }
    }
}
