using Microsoft.Xna.Framework;

namespace ThoriumMod.WorldGeneration.Graveyard;

/// <summary>
/// Holds information about a generated platform. Currently just a glorified Rectangle
/// </summary>
public record struct PlatformData(Point TopLeft, int Width, int Height)
{
	public int X => TopLeft.X;

	public int Y => TopLeft.Y;

	public Rectangle Bounds => new Rectangle(X, Y, Width, Height);
}
