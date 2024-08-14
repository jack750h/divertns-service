using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Timers;

namespace DataImport
{
    public partial class DivertDataImport : ServiceBase
    {
        private static Timer timer;

        public DivertDataImport()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            timer = new Timer(/*60000*/600000); // 60000 milliseconds = 1 minute 
            //CURRENTLY SET TO 10 MINUTES FOR TESTING 
            //WE MIGHT JUST LEAVE IT THIS WAY, PAUL WILL LET ME KNOW
            timer.Elapsed += TimerElapsed;
            timer.Start();
        }

        protected override void OnStop()
        {
            timer.Stop();
            timer.Dispose();
        }

        private static void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            //DISABLED FOR TESTING
            //if (IsMidnight())
            //{
                DataService service = new DataService();

                LogToEventViewer($"Data import starting...", EventLogEntryType.Information);

                List<Scanline> scanlines = service.GetUnsentScanlines();
                List<QualityControl> qcScanlines = service.GetUnsetQCScanlines();
                List<QCE> qceScanlines = service.GetUnsetQCEScanlines();
                List<Receiving> receivingScanlines = service.GetUnsentReceivingScanlines();
                List<Shipping> shippingScanlines = service.GetUnsentShippingScanlines();

                foreach (Scanline info in scanlines)
                {
                    try
                    {
                        SaveScanlines(info);
                        service.UpdateScanlineStatus(info.TagNumber);
                    } 
                    catch (Exception ex)
                    {
                        LogToEventViewer($"SCANLINE ERROR! - {ex.Message}", EventLogEntryType.Error);
                    }
                }

                foreach (Receiving info in receivingScanlines)
                {
                    try
                    {
                        SaveReceivingScanlines(info);
                        service.UpdateReceivingScanlineStatus(info.TagNumber);
                    } 
                    catch (Exception ex)
                    {
                        LogToEventViewer($"RECEIVING ERROR! - {ex.Message}", EventLogEntryType.Error);
                    }
                }

                foreach (Shipping info in shippingScanlines)
                {
                    try
                    {
                        SaveShippingScanlines(info);
                        service.UpdateShippingScanlineStatus(info.TagNumber);
                    }
                    catch (Exception ex)
                    {
                        LogToEventViewer($"SHIPPING ERROR! - {ex.Message}", EventLogEntryType.Error);
                    }
                }

                foreach (QualityControl info in qcScanlines)
                {
                    try
                    {
                        SaveQCScanlines(info);
                        service.UpdateQCScanlineStatus(info.QCSeal);
                    }
                    catch (Exception ex)
                    {
                        LogToEventViewer($"QC SCANLINE ERROR! - {ex.Message}", EventLogEntryType.Error);
                    }
                }

                foreach (QCE info in qceScanlines)
                {
                    try
                    {
                        SaveQCEScanlines(info);
                        service.UpdateQCEScanlineStatus(info.TagNumber);
                    }
                    catch (Exception ex)
                    {
                        LogToEventViewer($"QCE SCANLINE ERROR! - {ex.Message}", EventLogEntryType.Error);
                    }
                }

                LogToEventViewer("Data import completed successfully.", EventLogEntryType.Information);

                timer.Start();

                service.ArchiveSentRecords();
            //}
        }

        private static void SaveScanlines(Scanline info)
        {
            using (StreamWriter writer = new StreamWriter("C:\\ROCAPS\\Uploads\\scanner.txt", true))
            {
                writer.WriteLine($"LCD{info.IDCode.ToUpper()}" +
                    $"{info.TrailerNumber.PadLeft(10, ' ').ToUpper()}" +
                    $"{info.DepotCard.ToUpper()}" +
                    $"{info.TagNumber.PadLeft(8, '0')}" +
                    $"{info.ProductID.PadLeft(2, '0')}" +
                    $"{info.Quantity.PadLeft(5, '0')}" +
                    $"{info.Container.PadLeft(12, '0')}" +
                    $"{info.Date.Replace("-", string.Empty).PadLeft(8, '0')}" +
                    $"{info.Time.Replace(":", string.Empty).PadLeft(6, '0')}");
            }
        }

        private static void SaveReceivingScanlines(Receiving info)
        {
            using (StreamWriter writer = new StreamWriter("C:\\ROCAPS\\Uploads\\receiving.txt", true))
            {
                writer.WriteLine($"RRJ{info.IDCode.ToUpper()}" +
                    $"{info.TrailerNumber.PadLeft(10, ' ').ToUpper()}" +
                    $"{info.TagNumber.PadLeft(8, '0')}" +
                    $"{info.Container.PadLeft(12, '0')}" +
                    $"{info.Date.Replace("-", string.Empty).PadLeft(8, '0')}" +
                    $"{info.Time.Replace(":", string.Empty).PadLeft(6, '0')}");
            }
        }

        private static void SaveShippingScanlines(Shipping info)
        {
            using (StreamWriter writer = new StreamWriter("C:\\ROCAPS\\Uploads\\shipping.txt", true))
            {
                writer.WriteLine($"RSN{info.IDCode.ToUpper()}" +
                    $"{info.LCNumber.ToUpper()}" +
                    $"{info.BOLNumber.PadLeft(8, ' ').ToUpper()}" +
                    $"{info.TrailerNumber.PadLeft(10, ' ').ToUpper()}" +
                    $"{info.TagNumber.PadLeft(8, '0')}" +
                    $"{info.Container.PadLeft(12, '0')}" +
                    $"000000" +
                    $"{info.Date.Replace("-", string.Empty).PadLeft(8, '0')}" +
                    $"{info.Time.Replace(":", string.Empty).PadLeft(6, '0')}");
            }
        }

        private static void SaveQCScanlines(QualityControl info)
        {
            using (StreamWriter writer = new StreamWriter("C:\\ROCAPS\\Uploads\\markedQC.txt", true))
            {
                writer.WriteLine($"{info.ContainerNumber.PadLeft(12, '0')}|" +
                    $"{info.TagNumber.PadLeft(8, '0')}|" +
                    $"{info.ProductID.PadLeft(2, '0')}|" +
                    $"{info.DepotCard.ToUpper()}|" +
                    $"{info.Date.Replace("-", string.Empty).PadLeft(8, '0')}|" +
                    $"{info.QCSeal.PadLeft(6, '0')}|" +
                    $"{info.IDCard.ToUpper()}|" +
                    $"{info.Quantity.PadLeft(4, '0')}|" +
                    $"{info.Time.Replace(":", string.Empty).PadLeft(6, '0')}");
            }
        }

        private static void SaveQCEScanlines(QCE info)
        {
            using (StreamWriter writer = new StreamWriter("C:\\ROCAPS\\Uploads\\QCE.txt", true))
            {
                writer.WriteLine($"QCEXXX{info.TagNumber.PadLeft(8, '0')}" +
                    $"{info.GoodCount.PadLeft(5, '0')}" +
                    $"{info.WrongProduct.PadLeft(5, '0')}" +
                    $"{info.RejectCount.PadLeft(5, '0')}" +
                    $"{info.Product.PadLeft(2, '0')}3" +
                    $"{info.Date.Replace("-", string.Empty).PadLeft(8, '0')}" +
                    $"{info.Time.Replace(":", string.Empty).PadLeft(6, '0')}");
            }
        }

        private static bool IsMidnight()
        {
            DateTime localNow = DateTime.Now;

            return localNow.Hour == 0 && localNow.Minute == 0;
        }

        private static void LogToEventViewer(string message, EventLogEntryType type)
        {
            string source = "Advatek - Data Import";
            string logName = "Application";

            if (!EventLog.SourceExists(source))
            {
                EventLog.CreateEventSource(source, logName);
            }

            EventLog.WriteEntry(source, message, type);
        }
    }
}