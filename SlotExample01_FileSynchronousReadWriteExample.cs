using Gna.Iata.Slot;
using Gna.Iata.Ssim;

namespace Gna.Example
{
    static partial class Program
    {
        private static void SlotFileSynchronousReadWriteExample()
        {
            // Create Slot reader
            var slotReader = SlotMessageReader.Create();

            // Synchronously read from plain file
            var slotMessage = slotReader.ReadFromFile("sample.sir").First();

            slotMessage.Header.IncomingMessageReference = null;
            slotMessage.Header.CreatorReference = $"TEST{DateTime.UtcNow.Ticks}";
            slotMessage.SupplementaryInformation = "Testing Gna.Iata slot";            

            //Create Slot writer, with LocalTime output
            var slotMessageWriter = SlotMessageWriter.Create(slotMessage);

            var newFileName = System.IO.Path.GetRandomFileName() + ".sir";

            // Synchronous save to plain file
            slotMessageWriter.SaveToFile(newFileName);

            Console.WriteLine($"File {newFileName} created");
        }
    }
}
