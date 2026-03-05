using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DTO;

namespace TravelAgency.Service.Interface
{
    public interface IWeatherService
    {
        Task<WeatherInfo> GetWeatherForCityAsync(string cityName);
    }
}
