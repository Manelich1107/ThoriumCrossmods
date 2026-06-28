using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Tiles;

public class MarineBubbleGeyserTE : ModTileEntity
{
	private short timer = -1;

	public override bool IsTileValidForEntity(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == ModContent.TileType<MarineBubbleGeyser>() && ((Tile)(ref tile)).TileFrameX == 18)
		{
			return ((Tile)(ref tile)).TileFrameY == 0;
		}
		return false;
	}

	public override void Update()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		if (timer == -1)
		{
			timer = (short)Main.rand.Next(480, 1020);
		}
		if (--timer <= 0)
		{
			Projectile.NewProjectile((IEntitySource)new EntitySource_TileUpdate((int)((TileEntity)this).Position.X, (int)((TileEntity)this).Position.Y, (string)null), Utils.ToWorldCoordinates(((TileEntity)this).Position, 8f, -3f), -Vector2.UnitY, ModContent.ProjectileType<DepthBubble>(), 0, 0f, Main.myPlayer, 1f, 0f, 0f);
			timer = (short)Main.rand.Next(480, 1020);
		}
	}
}
