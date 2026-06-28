using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "Grass1x2TileBase" })]
public abstract class Grass1x1TileBase : ModTile
{
	public abstract int[] FloorTileTypes { get; }

	public virtual bool NoSeedDrops => false;

	public virtual int RandomStyleCount => 6;

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetStaticDefaults()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileCut[((ModBlockType)this).Type] = true;
		Main.tileNoFail[((ModBlockType)this).Type] = true;
		Main.tileWaterDeath[((ModBlockType)this).Type] = false;
		Sets.IgnoredByGrowingSaplings[((ModBlockType)this).Type] = true;
		Sets.SwaysInWindBasic[((ModBlockType)this).Type] = true;
		((ModBlockType)this).HitSound = SoundID.Grass;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
		TileObjectData.newTile.Width = 1;
		TileObjectData.newTile.Height = 1;
		TileObjectData.newTile.StyleWrapLimit = 111;
		TileObjectData.newTile.Origin = new Point16(0, 0);
		TileObjectData.newTile.CoordinateHeights = new int[1] { 20 };
		TileObjectData.newTile.DrawYOffset = 0;
		TileObjectData.newTile.RandomStyleRange = RandomStyleCount;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.AnchorValidTiles = FloorTileTypes;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		SafeSetStaticDefaults();
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
	{
		if (i % 2 == 1)
		{
			spriteEffects = (SpriteEffects)1;
		}
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		if (!NoSeedDrops && WorldGen.KillTile_ShouldDropSeeds(i, j))
		{
			yield return new Item(283, 1, 0);
		}
	}
}
