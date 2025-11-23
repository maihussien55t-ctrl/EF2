using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace EF2
{
    public class AirCraft
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int Capacity { get; set; }
    }
}
