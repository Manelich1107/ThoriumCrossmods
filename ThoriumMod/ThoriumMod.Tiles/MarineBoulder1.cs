using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Tiles;

public class MarineBoulder1 : MarineBoulder1Base
{
	public override void RandomUpdate(int i, int j)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (!WorldGen.gen && Main.netMode != 1)
		{
			Projectile.NewProjectile((IEntitySource)new EntitySource_TileUpdate(i, j, (string)null), (float)i * 16f, (float)j * 16f, 0f, -1f, ModContent.ProjectileType<DepthBubble>(), 0, 0f, Main.myPlayer, 1f, 0f, 0f);
		}
	}

	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		if (!WorldGen.gen && Main.netMode != 1)
		{
			IEntitySource itemSource_FromTileBreak = WorldGen.GetItemSource_FromTileBreak(i, j);
			int bubble = ModContent.ProjectileType<DepthBubble>();
			Projectile.NewProjectile(itemSource_FromTileBreak, ((float)i + 1.5f) * 16f, ((float)j + 1f) * 16f, 0f, -0.5f, bubble, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(itemSource_FromTileBreak, ((float)i + 1.5f) * 16f, ((float)j + 1f) * 16f, 0.65f, -0.5f, bubble, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(itemSource_FromTileBreak, ((float)i + 1.5f) * 16f, ((float)j + 1f) * 16f, -0.65f, -0.5f, bubble, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}
}
