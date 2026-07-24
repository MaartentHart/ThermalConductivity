using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThermalConductivitySimulator
{
  public class Material
  {
    /// <summary>
    /// Nothing is an undefined material that does nothing. It is not a vaccuum. 
    /// </summary>
    public static Material Nothing = new Material("Nothing");

    private double _MeltingTemperaturePartial = Constants.MinTemperaturePartial;
    private double _BoilingTemperaturePartial = Constants.MinTemperaturePartial;

    public string Name { get; set; } 
    public double Density { get; set; }
    public double HeatCapacity { get; set;  }
    public double ThermalConductivity { get; set; }

    /// <summary>
    /// The bottom temperature the material starts to boil. 
    /// </summary>
    public Temperature BoilingTemperatureCelsius { get; set; }

    /// <summary>
    /// The bottom temperature the material starts to melt. 
    /// </summary>
    public Temperature MeltingTemperatureCelsius { get; set; }

    /// <summary>
    /// The temperature added to full boiling (minimal 0.0001)
    /// </summary>
    public Temperature BoilingTemperaturePartial 
    { 
      get => _BoilingTemperaturePartial; 
      set => _BoilingTemperaturePartial = value < Constants.MinTemperaturePartial ? Constants.MinTemperaturePartial : value; 
    }

    /// <summary>
    /// The temperature added to full melting (minimal 0.0001)
    /// </summary>
    public Temperature MeltingTemperaturePartial
    {
      get => _MeltingTemperaturePartial;
      set => _MeltingTemperaturePartial = value < Constants.MinTemperaturePartial ? Constants.MinTemperaturePartial : value;
    }
    public double LatentHeatCapacityBoil { get; set; }
    public double LatentHeatCapacityMelt { get; set; }


    public Material(string name)
    {
      Name = name;
    }

    internal Temperature CalculateTemperature(double heatEnergy, double area)
    {
      throw new NotImplementedException();
    }

    internal double CalculateHeatEnergy(Temperature temperature, double area)
    {
      throw new NotImplementedException();
    }
  }
}
