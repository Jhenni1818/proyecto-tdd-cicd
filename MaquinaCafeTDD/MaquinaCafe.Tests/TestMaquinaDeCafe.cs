using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaquinaCafe;

namespace MaquinaCafe.Tests;

[TestClass]
public class TestMaquinaDeCafe
{
    private Cafetera cafetera;
    private Vaso vasosPequeno;
     private Vaso vasosMediano;
    private Vaso vasosGrande;
    private Azucarero azucarero;
    private MaquinaDeCafe maquinaDeCafe;

    [TestInitialize]
    public void setUp()
    {
        cafetera = new Cafetera(50);
        vasosPequeno = new Vaso(5, 3);
        vasosMediano = new Vaso(5, 5);
        vasosGrande = new Vaso(5, 7);
        azucarero = new Azucarero(20);

        maquinaDeCafe = new MaquinaDeCafe();
        maquinaDeCafe.setCafetera(cafetera);
        maquinaDeCafe.setVasosPequeno(vasosPequeno);
        maquinaDeCafe.setVasosMediano(vasosMediano);
        maquinaDeCafe.setVasosGrande(vasosGrande);
        maquinaDeCafe.setAzucarero(azucarero);
    }

    [TestMethod]
    public void deberiaDevolverUnVasoPequeno()
    {
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno");
        Assert.AreEqual(maquinaDeCafe.vasosPequeno, vaso);

    }

    [TestMethod]
    public void deberiaDevolverUnVasoMediano()
    {
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("mediano");

        Assert.AreEqual(maquinaDeCafe.vasosMediano, vaso);
    }

    [TestMethod]
    public void deberiaDevolverUnVasoGrande()
    {
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("grande");
        Assert.AreEqual(maquinaDeCafe.vasosGrande, vaso);
    }

    [TestMethod]
    public void deberiaDevolverNoHayCafe()
    {
        maquinaDeCafe.setCafetera(new Cafetera(2));
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno");
        string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1, 2);
        Assert.AreEqual("No hay Cafe", resultado);
    }

    [TestMethod]
    public void deberiaDevolverNoHayAzucar()
    {
        maquinaDeCafe.setAzucarero(new Azucarero(2));
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno");
        string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);
        Assert.AreEqual("No hay Azucar", resultado);
    }
    [TestMethod]
    public void deberiaDevolverNoHayVasos()
    {
       
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno");
        string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 6, 2);
        Assert.AreEqual("No hay Vasos", resultado);
    }

    [TestMethod]
    public void deberiaRestarCafe()
    {
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno");
        maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);
        int resultado = maquinaDeCafe.getCafetera().getCantidadCafe();
        
        Assert.AreEqual(47, resultado); 
    }

    [TestMethod]
    public void deberiaRestarVaso()
    {
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno");
        maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);
        int resultado = maquinaDeCafe.getVasosPequeno().getCantidadVasos();
        Assert.AreEqual(4, resultado);


    }

    [TestMethod]
    public void deberiaRestarAzucar()
    {
        Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno");
        maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);
        int resultado = maquinaDeCafe.getAzucarero().getCantidadAzucar();
        Assert.AreEqual(17, resultado); 
    }

    [TestMethod]
    public void deberiaDevolverFelicitaciones()
    {

        Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno");
        string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);
        Assert.AreEqual("Felicitaciones", resultado);
    }


}


