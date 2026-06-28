using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class LifeCrystal : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 1000;
		((ModBlockType)this).HitSound = SoundID.Item27;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AnimationFrameHeight = 36;
		((ModTile)this).AddMapEntry(new Color(174, 24, 69), Lang.GetItemName(29));
		((ModTile)this).RegisterItemDrop(29, Array.Empty<int>());
		((ModBlockType)this).DustType = 12;
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		frame = Main.tileFrame[12];
		frameCounter = Main.tileFrameCounter[12];
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 10 : 3);
	}
}
