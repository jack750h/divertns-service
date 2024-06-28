using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Scanline
    {
        public string TagNumber { get; set; }
        public string QCTagNumber { get; set; }
        public string Prefix { get; set; }
        public string IDCode { get; set; }
        public string DriverInitials { get; set; }
        public string TrailerNumber { get; set; }
        public string DepotCard { get; set; }
        public string ProductID { get; set; }
        public string Quantity { get; set; }
        public string Container { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Type { get; set; }
        public bool Rejected { get; set; }
        public bool Printed { get; set; }
        public bool IsQC { get; set; }
        public bool Sent { get; set; }
    }

    public class QualityControl
    {
        public string ContainerNumber { get; set; }
        public string TagNumber { get; set; }
        public string ProductID { get; set; }
        public string DepotCard { get; set; }
        public string Date { get; set; }
        public string QCSeal { get; set; }
        public string IDCard { get; set; }
        public string Quantity { get; set; }
        public string Time { get; set; }
        public bool Sent { get; set; }
    }

    public class Receiving
    {
        public int ID { get; set; }
        public string TagNumber { get; set; }
        public string Prefix { get; set; }
        public string IDCode { get; set; }
        public string TrailerNumber { get; set; }
        public string Container { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public bool Printed { get; set; }
    }

    public class Shipping
    {
        public int ID { get; set; }
        public string TagNumber { get; set; }
        public string Prefix { get; set; }
        public string IDCode { get; set; }
        public string LCNumber { get; set; }
        public string BOLNumber { get; set; }
        public string TrailerNumber { get; set; }
        public string Container { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public bool Printed { get; set; }
        public bool Sent { get; set; }
    }

    public class QCE
    {
        public int ID { get; set; }
        public string TagNumber { get; set; }
        public string Prefix { get; set; }
        public string GoodCount { get; set; }
        public string WrongProduct { get; set; }
        public string RejectCount { get; set; }
        public string Product { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public bool Printed { get; set; }
        public bool Sent { get; set; }
    }
}
