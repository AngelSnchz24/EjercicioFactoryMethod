using System;
using System.Collections.Generic;
using System.Text;
using EjercicioFactoryMethod.Interfaces;

namespace EjercicioFactoryMethod.Productos
{
	public class MonedaUSD : IMoneda
	{
		public string ObtenerSimbolo() => "USD ($)";

		public void MostrarDetalles()
		{ 
			Console.WriteLine($"[{ObtenerSimbolo()}] => Dolar Estadounidense: Moneda perteneciente a Estados Unidos y adoptada por paises como El Salvador.");
		}
	}
}
