using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class CloudSlab : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileLargeFrames[((ModBlockType)this).Type] = 1;
		Sets.ForcedDirtMerging[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 16;
		((ModTile)this).AddMapEntry(new Color(223, 255, 255), (LocalizedText)null);
	}

	public override bool HasWalkDust()
	{
		return true;
	}

	public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
	{
		dustType = 16;
		makeDust = true;
	}

	public override void FloorVisuals(Player player)
	{
		player.noFallDmg = true;
	}
}
