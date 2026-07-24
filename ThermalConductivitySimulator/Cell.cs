using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThermalConductivitySimulator
{
  public class Cell
  {
    private double _HeatEnergy;
    private Temperature _Temperature; 
    public int X { get; }
    public int Y { get; }
    public Grid Grid { get; } 
    public Material Material { get; set; }    
    public double HeatEnergy 
    { 
      get => _HeatEnergy;
      set
      {
        _HeatEnergy = value;
        _Temperature = Material.CalculateTemperature(_HeatEnergy, Grid.CellArea);
      }
    }


    public Temperature Temperature
    {
      get => _Temperature;
      set
      {
        _Temperature = value;
        _HeatEnergy = Material.CalculateHeatEnergy(_Temperature, Grid.CellArea); 
      }
    }

    public Cell(Grid grid, int x, int y)
    {
      Grid = grid;
      X = x;
      Y = y;
      Material = Material.Nothing;
    }




  }
}
