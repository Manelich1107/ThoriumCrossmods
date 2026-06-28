using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public abstract class MusicBoxItemBase : ModItem
{
	public override LocalizedText Tooltip => LocalizedText.Empty;

	public static LocalizedText MusicBoxText { get; private set; }

	public sealed override void SetStaticDefaults()
	{
		Sets.CanGetPrefixes[((ModItem)this).Item.type] = false;
		Sets.ShimmerTransformToItem[((ModItem)this).Item.type] = 576;
		if (MusicBoxText == null)
		{
			MusicBoxText = ((ModType)this).Mod.GetLocalization("Common.MusicBox", (Func<string>)null);
		}
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.consumable = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.createTile = ModContent.TileType<FurnitureMusicBox>();
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}
}
