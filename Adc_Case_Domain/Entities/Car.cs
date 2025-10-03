using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adc_Case_Domain.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public string LicensePlate { get; set; }
        public decimal ActiveWorkingTime { get; set; }
        public decimal MaintananceTime { get; set; }
        public decimal IdleTime { get; set; }
        public string CarName { get; set; }
    }
}
