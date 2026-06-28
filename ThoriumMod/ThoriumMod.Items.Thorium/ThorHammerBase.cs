using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Thorium;

public abstract class ThorHammerBase : ModItem
{
	public abstract int ConvertToItemType { get; }

	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 54, 0);
		((ModItem)this).Item.rare = 3;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override bool CanRightClick()
	{
		return true;
	}

	public override void RightClick(Player player)
	{
		((ModItem)this).Item.ChangeItemType(ConvertToItemType);
	}

	public override bool ConsumeItem(Player player)
	{
		return false;
	}
}
