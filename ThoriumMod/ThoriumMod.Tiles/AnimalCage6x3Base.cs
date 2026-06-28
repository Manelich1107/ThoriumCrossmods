using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public abstract class AnimalCage6x3Base : ModTile
{
	public static readonly Color MapColor = new Color(122, 217, 232);

	public sealed override void SetStaticDefaults()
	{
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileSolidTop[((ModBlockType)this).Type] = true;
		Main.tileTable[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style6x3);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AnimationFrameHeight = 54;
		((ModBlockType)this).DustType = 13;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 6 : 3);
	}
}
