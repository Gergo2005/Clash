using System;

namespace Clash
{
	internal class Fegyver
	{
		public string Nev { get; set; }
		public int Sebzes { get; set; }

		public Fegyver(string nev, int sebzes)
		{
			Nev = nev;
			Sebzes = sebzes;
		}

		public override string ToString()
		{
			return $"{Nev} (Sebzés: {Sebzes})";
		}
	}

	internal class Jatekos
	{
		public string Nev { get; set; }
		public int Szint { get; set; }
		private int eletero;
		public Fegyver Fegyver { get; set; }

	
		public int Erosseg
		{
			get
			{
				return Szint * Fegyver.Sebzes;
			}
		}

		public Jatekos(string nev, int szint, int eletero, Fegyver fegyver)
		{
			Nev = nev;
			Szint = szint;
			this.eletero = eletero;
			Fegyver = fegyver;
		}

		
		public int SebzestKap(int mennyit)
		{
			eletero -= mennyit;
			if (eletero < 0) eletero = 0;
			return eletero;
		}

		public void AdatokKiirasa()
		{
			Console.WriteLine($"Játékos: {Nev}, Szint: {Szint}, Életerő: {eletero}, " +
							  $"Fegyver: {Fegyver}, Erősség: {Erosseg}");
		}
	}
}
