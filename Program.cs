using System;
using System.Collections.Generic;

namespace Clash
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// Fegyverek
			Fegyver kard = new Fegyver("Kard", 15);
			Fegyver nyil = new Fegyver("Íj", 10);
			Fegyver palca = new Fegyver("Varázspálca", 20);

			// Játékosok
			Jatekos j1 = new Jatekos("Arthas", 5, 100, kard);
			Jatekos j2 = new Jatekos("Legolas", 7, 120, nyil);
			Jatekos j3 = new Jatekos("Merlin", 10, 80, palca);

			List<Jatekos> jatekosok = new List<Jatekos>() { j1, j2, j3 };

			// Háború létrehozása
			Haboru haboru = new Haboru("Végső csata", jatekosok);

			// Adatok kiírása
			haboru.AdatokKiirasa();
		}
	}
}
