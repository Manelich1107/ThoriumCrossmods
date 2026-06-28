using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Tiles;

public class MarineGlowGrass1 : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileCut[((ModBlockType)this).Type] = true;
		Main.tileNoFail[((ModBlockType)this).Type] = true;
		Main.tileWaterDeath[((ModBlockType)this).Type] = false;
		((ModBlockType)this).DustType = 83;
		((ModBlockType)this).HitSound = SoundID.Grass;
		((ModTile)this).AddMapEntry(new Color(125, 180, 185), (LocalizedText)null);
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
		TileObjectData.newTile.AnchorValidTiles = new int[1] { ModContent.TileType<LeakyMossyMarineBlock>() };
		TileObjectData.newTile.AnchorAlternateTiles = new int[5]
		{
			ModContent.TileType<MarineRockBare>(),
			ModContent.TileType<LeakyMarineBlock>(),
			ModContent.TileType<MossyMarineBlock>(),
			ModContent.TileType<LeakyMossyMarineBlock>(),
			380
		};
		TileObjectData.addTile((int)((ModBlockType)this).Type);
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		if (Utils.NextBool(Main.rand))
		{
			yield return new Item(ModContent.ItemType<WaterChestnut>(), 1, 0);
		}
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.3f;
		g = 0.6f;
		b = 1.2f;
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
	{
		if (i % 2 == 1)
		{
			spriteEffects = (SpriteEffects)1;
		}
	}
}
