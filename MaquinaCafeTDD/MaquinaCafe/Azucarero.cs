using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaCafe;

public class Azucarero
{
    private int cantidadAzucar;
    public Azucarero(int cantidadAzucar)
    {
        this.cantidadAzucar = cantidadAzucar;
    }

    public void setCantidadDeAzucar(int cantidadAzucar) { this.cantidadAzucar = cantidadAzucar; }
    public int getCantidadAzucar() { return cantidadAzucar; }

    public bool hasAzucar(int cantidad)
    {
        return cantidadAzucar >= cantidad;

    }

    public void giveAzucar(int cantidad)
    {
        if (hasAzucar(cantidad))
            cantidadAzucar -= cantidad;
    }


}


