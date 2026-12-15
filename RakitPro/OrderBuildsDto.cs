using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RakitPro
{
    public class OrderBuildsDto
    {
        public int BuildId { get; set; }
        public int No { get; set; }
        public string Type { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
