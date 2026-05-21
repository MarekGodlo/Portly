using System.IO.Ports;

namespace UART;

public class Program
{
    public static void Main()
    {
        SerialHandler serialHandler = new SerialHandler(new SerialPort());
        
        serialHandler.TransmissionInit("com4", 115200, 8, Parity.None, StopBits.One);

        Thread serial = new Thread(() =>
        {
            while (true)
            {
                Console.WriteLine(serialHandler.ReceiveData());
            }
        });
        
        serial.Start();

        while (true) 
        {
            Console.WriteLine("Test");
        }

    }
}
