using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaCafe;

public class Cafetera
{
    private int cantidadCafe;
    public Cafetera(int cantidadCafe)
    {
        this.cantidadCafe= cantidadCafe;

    }

    public void setCantidadCafe(int cantidadCafe) { this.cantidadCafe = cantidadCafe; }

    public int getCantidadCafe() { return cantidadCafe; }


    public bool hasCafe(int cantidad)
    {
        return cantidadCafe >= cantidad;


    }
    public void giveCafe(int cantidad)
    {
        if (hasCafe(cantidad))
            cantidadCafe -= cantidad;
    }
}
