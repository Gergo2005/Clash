using System;
using System.Collections.Generic;

namespace Clash
{
	internal class Haboru
	{
		public string Nev { get; set; }
		public List<Jatekos> Resztvevok { get; set; }

		public Haboru(string nev, List<Jatekos> resztvevok)
		{
			Nev = nev;
			Resztvevok = resztvevok;
		}

		
		public int OsszEro()
		{
			int osszeg = 0;
			foreach (var j in Resztvevok)
			{
				osszeg += j.Erosseg;
			}
			return osszeg;
		}

	
		public Jatekos Legerosebb()
		{
			if (Resztvevok.Count == 0) return null;

			Jatekos max = Resztvevok[0];
			foreach (var j in Resztvevok)
			{
				if (j.Erosseg > max.Erosseg)
				{
					max = j;
				}
			}
			return max;
		}


		public void AdatokKiirasa()
		{
			Console.WriteLine($"Háború neve: {Nev}");
			Console.WriteLine("Résztvevők:");
			foreach (var j in Resztvevok)
			{
				j.AdatokKiirasa();
			}

			Console.WriteLine($"\nÖsszerősség: {OsszEro()}");
			Console.WriteLine($"Legerősebb játékos: {Legerosebb()?.Nev} ({Legerosebb()?.Erosseg})");
		}
	}
}
