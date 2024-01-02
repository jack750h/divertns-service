using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Product
    {
        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Display(Name = "Product")]
        public string ProductName { get; set; }

        [Display(Name = "Minimum Quantity")]
        public int? MinimumQuantity { get; set; }

        [Display(Name = "Maximum Quantity")]
        public int? MaximumQuantity { get; set; }

        [Display(Name = "Enabled?")]
        public bool Enabled { get; set; }
    }
}
