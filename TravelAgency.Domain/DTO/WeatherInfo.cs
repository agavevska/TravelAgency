using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.DTO
{
    public class WeatherInfo
    {
        public string? City { get; set; }
        public string? Temperature { get; set; }
        public string? Condition { get; set; }
        public string IconUrl { get; set; }
    }
}
