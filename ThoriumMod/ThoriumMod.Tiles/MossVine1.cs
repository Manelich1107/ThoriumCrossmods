using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class MossVine1 : ModTile
{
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
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
		TileObjectData.newTile.Height = 3;
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.newTile.StyleHorizontal = true;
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
