using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaquinaCafe;

namespace MaquinaCafe.Tests;

[TestClass]
public class TestAzucarero
{
    private Azucarero azucarero;

    [TestInitialize]
    public void setUp()
    {
        azucarero = new Azucarero(10);

    }

    [TestMethod]
    public void deberiadevolverVerdaderoSiHaySuficienteAzucarEnElAzucarero()
    {
        bool resultado = azucarero.hasAzucar(5);
        Assert.IsTrue(resultado);

        resultado = azucarero.hasAzucar(10);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void deberiadevolverFalsoPorqueNoHaySuficienteAzucarEnElAzucarero()
    {  
        bool resultado = azucarero.hasAzucar(15);
        Assert.IsFalse(resultado);


    }

    [TestMethod]
    public void deberiaRestarAzucarAlAzucarero()
    {
        azucarero.giveAzucar(5);
        Assert.AreEqual(5, azucarero.getCantidadAzucar());
        azucarero.giveAzucar(2);
        Assert.AreEqual(3, azucarero.getCantidadAzucar());

    }
}
