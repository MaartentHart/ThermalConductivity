using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ThermalConductivitySimulator
{
  public struct Temperature
  {
    public double Kelvin;

    public Temperature(double value, TemperatureUnit type = TemperatureUnit.Celsius)
    {
      switch (type)
      {
        case TemperatureUnit.Celsius:
          Kelvin = value + Constants.CelsiusAbsoluteZero; 
          break;
        case TemperatureUnit.Kelvin:
        default:
          Kelvin = value; 
          break;
      }
    }

    public static implicit operator double(Temperature temperature) => temperature.Kelvin;
    public static implicit operator Temperature(double temperature) => new Temperature(temperature, TemperatureUnit.Kelvin);

  }
}
