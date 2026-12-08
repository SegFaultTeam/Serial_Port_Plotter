using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
namespace AvaloniaSerDem.Services
{
    public static class SerialPortScanner
    {
        public static IReadOnlyList<string> GetAvailablePorts()
        {
            string[] rawPorts = SerialPort.GetPortNames();
            List<string> ports = rawPorts.ToList();
            if (OperatingSystem.IsLinux())
            {
                ports.RemoveAll(p => !p.StartsWith("/dev/ttyACM") && !p.StartsWith("/dev/ttyUSB"));
            }

            ports.Sort();


            return ports;
        }
    }
}
