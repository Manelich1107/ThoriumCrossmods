using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public abstract class LivingLeafBushBase : ModTile
{
	public static readonly Color MapColor = new Color(140, 205, 115);

	public const int RegularStyles = 6;

	public const int SpecialStyles = 3;

	public const int StyleCount = 9;

	public override string Texture => "ThoriumMod/Tiles/LivingLeafBush";

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetStaticDefaults()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.MultiTileSway[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.AnchorValidTiles = new int[1] { 2 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModBlockType)this).DustType = 3;
		((ModBlockType)this).HitSound = SoundID.Grass;
		SafeSetStaticDefaults();
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameY == 0 && ((Tile)(ref tile)).TileFrameX % 36 == 0)
		{
			Main.instance.TilesRenderer.AddSpecialPoint(i, j, (TileCounterType)4);
		}
		return false;
	}
}
