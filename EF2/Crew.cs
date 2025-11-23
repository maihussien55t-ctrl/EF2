using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace EF2
{
    public class Crew
    {
        public int Id { get; set; }
        public string Maj_Pilot { get; set; }
        public string Assis_Pilot { get; set; }
        public string Host1 { get; set; }
        public string Host2 { get; set; }
    }
}
