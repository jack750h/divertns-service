using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class QCInterval
    {
        [Display(Name = "Quality Control Interval")]
        public int QCIntervalID { get; set; }

        [Display(Name = "Quality Control Interval")]
        public string QCIntervalName { get; set; }
    }
}
