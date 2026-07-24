using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThermalConductivitySimulator
{
  public class Grid
  {
    /// <summary>
    /// The cell width / height in meters. 
    /// </summary>
    public double CellSize { get; } 
    /// <summary>
    /// The area of a cell in square meters. 
    /// </summary>
    public double CellArea { get; }
    public int Width { get; }
    public int Height { get; }
    public Cell[,] Cells { get; }
    public Grid(int width, int height, double cellSize)
    {
      Width = width;
      Height = height;
      CellSize = cellSize;
      CellArea = CellSize * CellSize; 
      Cells = new Cell[Width, Height];
      for (int x = 0; x < Width; x++)
        for (int y = 0; y < Height; y++)
          Cells[x, y] = new Cell(this, x, y); 
    }
  }
}
