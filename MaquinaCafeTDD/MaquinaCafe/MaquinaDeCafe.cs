using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaCafe;

public class MaquinaDeCafe
{
    public Cafetera cafetera;
    public Vaso vasosPequeno;
    public Vaso vasosMediano;
    public Vaso vasosGrande;
    public Azucarero azucarero;


    public void setCafetera(Cafetera cafetera) { this.cafetera = cafetera; }
    public void setVasosPequeno(Vaso vasosPequeno) { this.vasosPequeno = vasosPequeno; }
    public void setVasosMediano(Vaso vasosMediano) { this.vasosMediano = vasosMediano; }
    public void setVasosGrande(Vaso vasosGrande) { this.vasosGrande = vasosGrande; }
    public void setAzucarero(Azucarero azucarero) { this.azucarero = azucarero; }

    public Cafetera getCafetera() { return cafetera; }
    public Vaso getVasosPequeno() { return vasosPequeno; }
    public Vaso getVasosMediano() { return vasosMediano; }
    public Vaso getVasosGrande() { return vasosGrande; }

    public Azucarero getAzucarero() { return azucarero; }

    public Vaso getTipoDeVaso(string tipo)
    {
        if (tipo == null) return null;
        switch (tipo.ToLowerInvariant())
        {
            case "pequeno": return vasosPequeno;
            case "mediano": return vasosMediano;
            case "grande": return vasosGrande;
            default: return null;

        }
    }

    public string getVasoDeCafe(Vaso vaso, int cantidadDeVasos, int cantidadDeAzucar)
    {
        // 1. Validar Café (multiplicando contenido * cantidad de vasos)
        int cafeNecesario = vaso.getContenido() * cantidadDeVasos;
        if (!cafetera.hasCafe(cafeNecesario))

            return "No hay Cafe";

        // 2. Validar Azúcar

        if (!azucarero.hasAzucar(cantidadDeAzucar))
            return "No hay Azucar";

        // 3. Validar existencia de Vasos (stock)
        if (!vaso.hasVasos(cantidadDeVasos))
            return "No hay Vasos";


        // 4. Si todo está bien, restar y devolver feliciotaciones
        cafetera.giveCafe(cafeNecesario);
        azucarero.giveAzucar(cantidadDeAzucar);
        vaso.giveVasos(cantidadDeVasos);

        return "Felicitaciones";
    }


}
