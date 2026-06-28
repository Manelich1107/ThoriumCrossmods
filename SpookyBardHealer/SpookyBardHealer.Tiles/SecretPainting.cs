using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace SpookyBardHealer.Tiles;

public class SecretPainting : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Main.tileWaterDeath[((ModBlockType)this).Type] = false;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.FramesOnKillWall[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
		TileObjectData.newTile.Width = 4;
		TileObjectData.newTile.Height = 4;
		TileObjectData.newTile.Origin = new Point16(2, 2);
		TileObjectData.newTile.CoordinateHeights = new int[4] { 16, 16, 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(90, 50, 30), Language.GetText("MapObject.Painting"));
		((ModBlockType)this).HitSound = SoundID.Dig;
		((ModBlockType)this).DustType = -1;
	}

	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		CombatText.NewText(new Rectangle(i, j, frameX, frameY), Color.Red, "HEY! HEY! HEY!", false, false);
	}
}
