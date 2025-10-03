using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acd_Case_Business.Dtos.CarDtos
{
    public class CarActivePercentDto
    {
        public string LicensePlate { get; set; }
        public string CarName { get; set; }
        public decimal ActivePercent { get; set; }
    }
}
