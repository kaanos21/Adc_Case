using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acd_Case_Business.Dtos.CarDtos
{
    public class AddDetailCarDto
    {
        public int Id { get; set; }
        public decimal ActiveWorkingTime { get; set; }
        public decimal MaintananceTime { get; set; }
        public decimal IdleTime { get; set; }
    }
}
