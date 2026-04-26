using System;
using System.Collections.Generic;
using System.Text;
using EjercicioFactoryMethod.Interfaces;
using EjercicioFactoryMethod.Productos;

namespace EjercicioFactoryMethod.Fabricas
{
	public class MonedaFactory
	{
		public static IMoneda CrearMoneda(string tipoMoneda)
		{
			switch (tipoMoneda.ToUpper())
			{
				case "USD":
					return new MonedaUSD();
				case "EUR":
					return new MonedaEUR();
				case "BTC":
					return new MonedaBTC();
				default:
					throw new ArgumentException($"El tipo de moneda '{tipoMoneda}' no es valida en el sistema.");
			}
		}
	}
}
