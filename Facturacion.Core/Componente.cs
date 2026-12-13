using System;

namespace sistemafac
{
    public interface ICalculoImpuesto
    {
        string Nombre { get; }
        decimal Calcular(decimal totalBruto);
    }

    public class ImpuestoITBIS : ICalculoImpuesto
    {
        private readonly decimal tasa;
        public ImpuestoITBIS(decimal tasa = 0.18m) { this.tasa = tasa; }

        public string Nombre
        {
            get { return "ITBIS (" + (tasa * 100).ToString("0") + "%)"; }
        }

        public decimal Calcular(decimal totalBruto)
        {
            return Math.Round(totalBruto * tasa, 2, MidpointRounding.AwayFromZero);
        }
    }

    public class ImpuestoExento : ICalculoImpuesto
    {
        public string Nombre { get { return "Exento"; } }
        public decimal Calcular(decimal totalBruto) { return 0; }
    }

    public class ResultadoFactura
    {
        public decimal TotalBruto { get; set; }
        public decimal Impuestos  { get; set; }
        public decimal TotalNeto  { get; set; }
    }

    public class CalculadoraFactura
    {
        private ICalculoImpuesto impuesto;

        public CalculadoraFactura(ICalculoImpuesto impuesto)
        {
            this.impuesto = impuesto;
        }

        public void CambiarImpuesto(ICalculoImpuesto nuevoImpuesto)
        {
            impuesto = nuevoImpuesto;
        }

        public string NombreImpuesto { get { return impuesto.Nombre; } }

        public ResultadoFactura Calcular(decimal totalBruto)
{
    if (totalBruto < 0)
        throw new ArgumentOutOfRangeException("totalBruto", "El total bruto no puede ser negativo.");

    ResultadoFactura resultado = new ResultadoFactura();
    resultado.TotalBruto = totalBruto;
    resultado.Impuestos  = impuesto.Calcular(totalBruto);
    resultado.TotalNeto  = totalBruto + resultado.Impuestos;
    return resultado;
}
    }
}
