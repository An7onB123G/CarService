using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarService.Model
{
    public class CarType
    {
        public int CarTypeId { get; set; }
        public string TypeName { get; set; }
        public ICollection<Car> Cars { get; set; }
    }
}
