using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using sistemafac;

namespace PruebasFacturacion
{
    [TestClass]
    public class PruebasCalculo
    {
        [TestMethod]
        public void CP01_CrearFactura_TresItems_TotalesCorrectos()
        {
            CalculadoraFactura calc = new CalculadoraFactura(new ImpuestoITBIS());
            ResultadoFactura r = calc.Calcular(2 * 1500m + 1 * 850m + 3 * 350m);
            Assert.AreEqual(4900m, r.TotalBruto);
            Assert.AreEqual(882.00m, r.Impuestos);
            Assert.AreEqual(5782.00m, r.TotalNeto);
        }

        [TestMethod]
        public void CP01_CrearFactura_SinItems_TotalesEnCero()
        {
            CalculadoraFactura calc = new CalculadoraFactura(new ImpuestoITBIS());
            ResultadoFactura r = calc.Calcular(0m);
            Assert.AreEqual(0m, r.Impuestos);
            Assert.AreEqual(0m, r.TotalNeto);
        }

        [TestMethod]
        public void CP02_CalcularITBIS_LimiteRedondeo()
        {
            Assert.AreEqual(0.05m, new ImpuestoITBIS().Calcular(0.25m));
        }

        [TestMethod]
        public void CP02_CalcularITBIS_TotalNegativo_LanzaExcepcion()
        {
            CalculadoraFactura calc = new CalculadoraFactura(new ImpuestoITBIS());
            try
            {
                calc.Calcular(-100m);
                Assert.Fail("Debía lanzar ArgumentOutOfRangeException.");
            }
            catch (ArgumentOutOfRangeException) { }
        }

        [TestMethod]
        public void CP02_CalcularITBIS_CambioDeEstrategia_Exento()
        {
            CalculadoraFactura calc = new CalculadoraFactura(new ImpuestoITBIS());
            calc.CambiarImpuesto(new ImpuestoExento());
            ResultadoFactura r = calc.Calcular(1000m);
            Assert.AreEqual(0m, r.Impuestos);
            Assert.AreEqual(1000m, r.TotalNeto);
        }
                [TestMethod]
        public void COB01_ImpuestoITBIS_Nombre_MuestraLaTasa()
        {
            Assert.AreEqual("ITBIS (18%)", new ImpuestoITBIS().Nombre);
        }
    }
}
