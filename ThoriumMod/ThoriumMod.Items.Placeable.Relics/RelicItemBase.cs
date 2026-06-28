using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable.Relics;

public abstract class RelicItemBase : ModItem
{
	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<RelicTile>(), 0);
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.master = true;
		((ModItem)this).Item.rare = -13;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}
}
