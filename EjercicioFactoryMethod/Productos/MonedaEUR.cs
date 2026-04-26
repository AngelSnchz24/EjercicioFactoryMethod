using System;
using System.Collections.Generic;
using System.Text;
using EjercicioFactoryMethod.Interfaces;

namespace EjercicioFactoryMethod.Productos
{
	public class MonedaEUR : IMoneda
	{
		public string ObtenerSimbolo() => "EUR (€)";

		public void MostrarDetalles()
		{
			Console.WriteLine($"[{ObtenerSimbolo()}] => Euro: Moneda oficial de la Unión Europea, utilizada por 19 de los 27 países miembros.");
		}
	}
}
