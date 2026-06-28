using MacroBardHealer.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace MacroBardHealer.Tiles;

public class AsclepiteBar : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Main.tileShine[((ModBlockType)this).Type] = 1100;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileSolidTop[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		LocalizedText name = ((ModBlockType)this).CreateMapEntryName();
		((ModTile)this).AddMapEntry(new Color(69, 195, 214), name);
	}

	public override bool CreateDust(int i, int j, ref int type)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		type = Dust.NewDust(Utils.ToWorldCoordinates(new Vector2((float)i, (float)j), 8f, 8f), 16, 16, ModContent.DustType<AsclepiteDust>(), 0f, 0f, 0, default(Color), 1f);
		return false;
	}
}
