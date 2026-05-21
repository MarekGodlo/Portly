using System.IO.Ports;

namespace UART;

public class SerialHandler
{
    private SerialPort _serialPort;

    public SerialHandler(SerialPort serialPort)
    {
        _serialPort = serialPort;
    }

    public string[] GetPortNames()
    {
        return SerialPort.GetPortNames();
    }

    public void TransmissionInit(string portName, int baudRate, int dataBits, Parity parity, StopBits stopBits)
    {
        _serialPort.PortName = portName;
        _serialPort.BaudRate = baudRate;
        _serialPort.DataBits = dataBits;
        _serialPort.Parity = parity;
        _serialPort.StopBits = stopBits;
        
        _serialPort.Handshake = Handshake.None;
        
        _serialPort.ReadTimeout = 500;
        _serialPort.WriteTimeout = 500;

        _serialPort.NewLine = "\r\n";
        
        
        _serialPort.Open();
    }

    public string ReceiveData()
    {
        return _serialPort.ReadLine();
    }

    public void SetPortName(string portName)
    {
        _serialPort.PortName = portName;
    }

    public void SetTransitionSpeed(int speed)
    {
        _serialPort.BaudRate = speed;
    }
}