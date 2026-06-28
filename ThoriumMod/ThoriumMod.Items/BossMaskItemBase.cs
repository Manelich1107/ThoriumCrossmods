using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items;

public abstract class BossMaskItemBase : ModItem
{
	public sealed override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		Sets.DrawHead[((ModItem)this).Item.headSlot] = false;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 75, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.vanity = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}
}
