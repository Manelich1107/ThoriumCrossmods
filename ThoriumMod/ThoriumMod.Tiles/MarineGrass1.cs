using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class MarineGrass1 : ModTile
{
	public virtual int[] AnchorAlternateTiles => new int[5]
	{
		ModContent.TileType<MarineRockBare>(),
		ModContent.TileType<LeakyMarineBlock>(),
		ModContent.TileType<MossyMarineBlock>(),
		ModContent.TileType<LeakyMossyMarineBlock>(),
		380
	};

	public override void SetStaticDefaults()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileCut[((ModBlockType)this).Type] = true;
		Main.tileNoFail[((ModBlockType)this).Type] = true;
		Main.tileWaterDeath[((ModBlockType)this).Type] = false;
		((ModBlockType)this).DustType = 83;
		((ModBlockType)this).HitSound = SoundID.Grass;
		((ModTile)this).AddMapEntry(new Color(125, 180, 185), (LocalizedText)null);
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
		TileObjectData.newTile.AnchorValidTiles = new int[1] { ModContent.TileType<LeakyMossyMarineBlock>() };
		TileObjectData.newTile.AnchorAlternateTiles = (int[])AnchorAlternateTiles.Clone();
		TileObjectData.addTile((int)((ModBlockType)this).Type);
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
	{
		if (i % 2 == 1)
		{
			spriteEffects = (SpriteEffects)1;
		}
	}
}
