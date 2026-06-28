using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class BatPot : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileCut[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.StyleWrapLimit = 108;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModBlockType)this).DustType = -1;
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		yield return new Item(72, Main.rand.Next(2, 11), 0);
		switch (Main.rand.Next(4))
		{
		case 0:
			yield return new Item(278, Main.rand.Next(25, 76), 0);
			yield return new Item(41, Main.rand.Next(25, 76), 0);
			break;
		case 1:
			yield return new Item(188, Main.rand.Next(3, 7), 0);
			yield return new Item(189, Main.rand.Next(3, 7), 0);
			break;
		case 2:
			yield return new Item(296, 1, 0);
			yield return new Item(166, Main.rand.Next(5, 11), 0);
			break;
		case 4:
			yield return new Item(8, Main.rand.Next(10, 16), 0);
			break;
		}
	}

	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldGen.gen && Main.netMode != 2)
		{
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			int num = i - ((Tile)(ref val)).TileFrameX / 18;
			val = ((Tilemap)(ref Main.tile))[i, j];
			int y = j - ((Tile)(ref val)).TileFrameY / 18;
			int spawnX = (num + 1) * 16;
			int spawnY = (y + 1) * 16 - 8;
			IEntitySource itemSource_FromTileBreak = WorldGen.GetItemSource_FromTileBreak(num, y);
			Vector2 gorePos = default(Vector2);
			((Vector2)(ref gorePos))._002Ector((float)spawnX, (float)spawnY);
			SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)gorePos, (SoundUpdateCallback)null);
			Vector2 goreVelocity = default(Vector2);
			Gore.NewGore(itemSource_FromTileBreak, gorePos, goreVelocity, ((ModType)this).Mod.Find<ModGore>("BatPotGore1").Type, 1f);
			Gore.NewGore(itemSource_FromTileBreak, gorePos, goreVelocity, ((ModType)this).Mod.Find<ModGore>("BatPotGore2").Type, 1f);
			Gore.NewGore(itemSource_FromTileBreak, gorePos, goreVelocity, ((ModType)this).Mod.Find<ModGore>("BatPotGore3").Type, 1f);
		}
	}
}
