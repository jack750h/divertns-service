using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Depot
    {
        [Display(Name = "Depot ID")]
        public int DepotID { get; set; }

        [Display(Name = "Depot Card")]
        public string DepotCard { get; set; }

        [Display(Name = "Depot")]
        public string DepotName { get; set;}

        [Display(Name = "Address")]
        public string DepotAddress { get; set; }

        [Display(Name = "Phone Number")]
        public string DepotPhoneNumber { get; set; }

        [Display(Name = "Quality Control Interval")]
        public int QCIntervalID { get; set; }

        [Display(Name = "Quantiy Control Interval")]
        public string QCIntervalName { get; set; }

        [Display(Name = "Enabled?")]
        public bool Enabled { get; set; }
    }
}
