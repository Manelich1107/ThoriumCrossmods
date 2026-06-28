using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Tiles;

public class MarineBubbleGeyser : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(124, 158, 185), (LocalizedText)null);
		((ModBlockType)this).DustType = 37;
		((ModBlockType)this).HitSound = SoundID.Dig;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 10 : 3);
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
		((ModTileEntity)ModContent.GetInstance<MarineBubbleGeyserTE>()).Kill(i + 1, j);
	}

	internal static void PlaceGeyser(int i, int j)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int geyser = ModContent.TileType<MarineBubbleGeyser>();
		TileObject data = default(TileObject);
		if (TileObject.CanPlace(i, j, geyser, 0, -1, ref data, false, (int?)null, false) && TileObject.Place(data))
		{
			int id = ((ModTileEntity)ModContent.GetInstance<MarineBubbleGeyserTE>()).Place(i, j - 1);
			if (Main.netMode == 2)
			{
				NetMessage.SendObjectPlacement(-1, i, j, geyser, 0, 0, -1, -1);
				NetMessage.SendData(86, -1, -1, (NetworkText)null, id, (float)i, (float)(j - 1), 0f, 0, 0, 0);
			}
		}
	}
}
