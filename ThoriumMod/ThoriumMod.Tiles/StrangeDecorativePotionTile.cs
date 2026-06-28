using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class StrangeDecorativePotionTile : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 1500;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.StyleOnTable1x1);
		TileObjectData.newTile.StyleWrapLimit = 111;
		TileObjectData.newTile.DrawYOffset = 0;
		TileObjectData.newTile.RandomStyleRange = 16;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(122, 217, 232), (LocalizedText)null);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<StrangeDecorativePotion>(), Array.Empty<int>());
		((ModBlockType)this).DustType = 13;
		((ModTile)this).AdjTiles = new int[1] { 13 };
	}

	public override bool KillSound(int i, int j, bool fail)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!fail)
		{
			SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)(new Vector2((float)i, (float)j) * 16f), (SoundUpdateCallback)null);
			return false;
		}
		return ((ModBlockType)this).KillSound(i, j, fail);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
