using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaquinaCafe;

namespace MaquinaCafe.Tests;

[TestClass]
public class TestVaso
{

    [TestMethod]
    public void deberiaDevolverVerdaderoSiExistenVasos()
    {
        Vaso vasosPequenos = new Vaso(2, 10);
        bool resultado = vasosPequenos.hasVasos(1);
        Assert.IsTrue(resultado);

    }

    [TestMethod]
    public void deberiaDevolverFalsoSiNoExistenVasos()
    {
        Vaso vasosPequenos = new Vaso(1, 10);

        bool resultado = vasosPequenos.hasVasos(2);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void deberiaRestarCantidadDeVaso()
    {
        Vaso vasosPequenos = new Vaso(5, 10);
        vasosPequenos.giveVasos(1);
        Assert.AreEqual(4, vasosPequenos.getCantidadVasos());
    }
}
