using System;
using System.ServiceProcess;

namespace DataImport
{
    static class Program
    {
        
        static void Main()
        {
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                    new DivertDataImport()
            };
            ServiceBase.Run(ServicesToRun);
        }
    }
}
