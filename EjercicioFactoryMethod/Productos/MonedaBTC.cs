using System;
using System.Collections.Generic;
using System.Text;
using EjercicioFactoryMethod.Interfaces;

namespace EjercicioFactoryMethod.Productos
{
	public class MonedaBTC : IMoneda
	{
		public string ObtenerSimbolo() => "BTC (₿)";

		public void MostrarDetalles()
		{
			Console.WriteLine($"[{ObtenerSimbolo()}] => Bitcoin: La primera criptomoneda descentralizada, creada en 2009 por una persona o grupo bajo el seudónimo de Satoshi Nakamoto.");
		}
	}
}
