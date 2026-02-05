namespace SakkGombas
{
	public struct PointInt
	{
		public int X;
		public int Y;

		public PointInt(int x, int y)
		{
			X = x;
			Y = y;
		}

		public static bool operator ==(PointInt a, PointInt b) => a.X == b.X && a.Y == b.Y;
		public static bool operator !=(PointInt a, PointInt b) => !(a == b);

		public override bool Equals(object obj)
		{
			if (obj is PointInt p) return this == p;
			return false;
		}

		public override int GetHashCode() => X * 31 + Y;
	}
}
