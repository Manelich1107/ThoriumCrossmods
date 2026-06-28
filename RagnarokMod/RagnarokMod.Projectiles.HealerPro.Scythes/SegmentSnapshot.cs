using Microsoft.Xna.Framework;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public struct SegmentSnapshot(Vector2 center, float rotation, int segmentType, float opacity)
{
	public Vector2 Center = center;

	public float Rotation = rotation;

	public int SegmentType = segmentType;

	public float Opacity = opacity;
}
