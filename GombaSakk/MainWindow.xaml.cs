using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SakkGombas
{
	public partial class MainWindow : Window
	{
		const int MERET = 8;
		Button[,] tabla = new Button[MERET, MERET];

		PointInt babu;
		List<PointInt> gombak = new List<PointInt>();
		int lepesSzam = 0;
		int szint = 1;               // 1: Bástya, 2: Huszár, 3: Vezér

		Random rnd = new Random();

		public MainWindow()
		{
			InitializeComponent();
			TablaLetrehoz();
			UjJatek();
		}

		void TablaLetrehoz()
		{
			Tabla.Children.Clear();
			for (int y = 0; y < MERET; y++)
			{
				for (int x = 0; x < MERET; x++)
				{
					Button b = new Button();
					b.Tag = new PointInt(x, y);
					b.Click += Mezo_Click;
					b.Background = (x + y) % 2 == 0 ? Brushes.White : Brushes.Gray;
					tabla[x, y] = b;
					Tabla.Children.Add(b);
				}
			}
		}

		void UjJatek()
		{
			babu = new PointInt(rnd.Next(MERET), rnd.Next(MERET));
			gombak.Clear();

			PointInt aktualis = babu;
			for (int i = 0; i < 5; i++)
			{
				PointInt kovetkezo;
				int tries = 0;
				do
				{
					tries++;
					if (szint == 1) // Bástya
					{
						int x = aktualis.X;
						int y = aktualis.Y;
						if (rnd.Next(2) == 0) y = rnd.Next(MERET);
						else x = rnd.Next(MERET);
						kovetkezo = new PointInt(x, y);
					}
					else if (szint == 2) // Huszár
					{
						int[] dx = { 2, 1, -1, -2, -2, -1, 1, 2 };
						int[] dy = { 1, 2, 2, 1, -1, -2, -2, -1 };
						int idx = rnd.Next(8);
						kovetkezo = new PointInt(aktualis.X + dx[idx], aktualis.Y + dy[idx]);
					}
					else // Vezer
					{
						int x = aktualis.X;
						int y = aktualis.Y;
						int irany = rnd.Next(3); // 0: sor, 1: oszlop, 2: atlo
						if (irany == 0) y = rnd.Next(MERET);
						else if (irany == 1) x = rnd.Next(MERET);
						else
						{
							int d = rnd.Next(1, MERET);
							if (rnd.Next(2) == 0)
							{
								x = (aktualis.X + d) % MERET;
								y = (aktualis.Y + d) % MERET;
							}
							else
							{
								x = (aktualis.X + d) % MERET;
								y = (aktualis.Y - d + MERET) % MERET;
							}
						}
						kovetkezo = new PointInt(x, y);
					}
				} while (gombak.Contains(kovetkezo) || !BenneVanTabla(kovetkezo));

				gombak.Add(kovetkezo);
				aktualis = kovetkezo;
			}

			lepesSzam = 0;
			Frissit();
		}

		bool BenneVanTabla(PointInt p)
		{
			return p.X >= 0 && p.X < MERET && p.Y >= 0 && p.Y < MERET;
		}

		void Mezo_Click(object sender, RoutedEventArgs e)
		{
			Button b = sender as Button;
			PointInt cel = (PointInt)b.Tag;

			if (SzabalyosLepes(cel))
			{
				babu = cel;
				lepesSzam++;

				for (int i = gombak.Count - 1; i >= 0; i--)
				{
					if (gombak[i] == babu)
					{
						gombak.RemoveAt(i);
						break;
					}
				}

				if (gombak.Count == 0)
				{
					MessageBox.Show($"Szint {szint} vege! Lepesek: {lepesSzam}");
					szint++;
					if (szint > 3) szint = 1;
					UjJatek();
				}
				else Frissit();
			}
		}

		bool SzabalyosLepes(PointInt cel)
		{
			int dx = Math.Abs(cel.X - babu.X);
			int dy = Math.Abs(cel.Y - babu.Y);

			switch (szint)
			{
				case 1: return cel.X == babu.X || cel.Y == babu.Y;                 // Bástya
				case 2: return (dx == 2 && dy == 1) || (dx == 1 && dy == 2);     // Huszár
				case 3: return (cel.X == babu.X || cel.Y == babu.Y || dx == dy); // Vezer
				default: return false;
			}
		}

		void Frissit()
		{
			for (int y = 0; y < MERET; y++)
			{
				for (int x = 0; x < MERET; x++)
				{
					tabla[x, y].Content = null;
					tabla[x, y].IsEnabled = true;
				}
			}

			string kepnev = szint == 1 ? "feher.png" :
							szint == 2 ? "lovacska.png" :
										 "vezer.png";

			tabla[babu.X, babu.Y].Content = Kep("Images/" + kepnev);

			foreach (PointInt g in gombak)
				tabla[g.X, g.Y].Content = Kep("Images/gomba.png");

			InfoSzoveg.Text = $"Szint: {szint} | Lepesek: {lepesSzam} | Megmaradt gombak: {gombak.Count}/5";
		}

		Image Kep(string ut)
		{
			return new Image
			{
				Source = new BitmapImage(new Uri(ut, UriKind.Relative)),
				Stretch = Stretch.Uniform
			};
		}

		private void UjJatek_Click(object sender, RoutedEventArgs e)
		{
			UjJatek();
		}
	}
}
