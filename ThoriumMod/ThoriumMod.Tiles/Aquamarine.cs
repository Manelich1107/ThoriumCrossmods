using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "Onyx" })]
public class Aquamarine : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileStone[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 600;
		ThoriumCacheHandler.GemStoneTiles.Add(((ModBlockType)this).Type);
		((ModBlockType)this).DustType = 1;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(50, 200, 200), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Misc.Aquamarine>()).DisplayName);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>(), Array.Empty<int>());
	}
}
