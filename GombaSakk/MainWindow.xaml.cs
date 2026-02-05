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

		Point babu;                 // figura pozicioja
		List<Point> gombak = new List<Point>();
		int lepesSzam = 0;
		int szint = 1;              // 1: Bastya, 2: Huszar, 3: Vezer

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
					b.Tag = new Point(x, y);
					b.Click += Mezo_Click;
					b.Background = (x + y) % 2 == 0 ? Brushes.White : Brushes.Black;
					tabla[x, y] = b;
					Tabla.Children.Add(b); 
				}
			}
		}

		void UjJatek()
		{
			// figura
			babu = new Point(rnd.Next(MERET), rnd.Next(MERET));

			// 5 gomba, nem lehet egy mezőn se a figura
			gombak.Clear();
			while (gombak.Count < 5)
			{
				Point g = new Point(rnd.Next(MERET), rnd.Next(MERET));
				if (!gombak.Contains(g) && g != babu)
					gombak.Add(g);
			}

			lepesSzam = 0;
			Frissit();
		}

		void Mezo_Click(object sender, RoutedEventArgs e)
		{
			Button b = sender as Button;
			Point cel = (Point)b.Tag;

			if (SzabalyosLepes(cel))
			{
				babu = cel;
				lepesSzam++;

				// Ha a babu a gombára lép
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
					if (szint > 3) szint = 1; // vissza az 1. szintre
					UjJatek();
				}
				else
				{
					Frissit();
				}
			}
		}

		bool SzabalyosLepes(Point cel)
		{
			int dx = (int)Math.Abs(cel.X - babu.X);
			int dy = (int)Math.Abs(cel.Y - babu.Y);

			switch (szint)
			{
				case 1: // Bastya
					return cel.X == babu.X || cel.Y == babu.Y;
				case 2: // Huszar
					return (dx == 2 && dy == 1) || (dx == 1 && dy == 2);
				case 3: // Vezer
					return (cel.X == babu.X || cel.Y == babu.Y || dx == dy);
				default:
					return false;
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

			// figura kep szint szerint
			string kepnev = szint == 1 ? "feher.png" :
							szint == 2 ? "lovacska.png" :
										 "vezer.png";

			Button babuGomb = tabla[(int)babu.X, (int)babu.Y];
			babuGomb.Content = Kep("Images/" + kepnev);

			// gombak
			foreach (Point g in gombak)
			{
				tabla[(int)g.X, (int)g.Y].Content = Kep("Images/gomba.png");
			}

			// info szoveg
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
