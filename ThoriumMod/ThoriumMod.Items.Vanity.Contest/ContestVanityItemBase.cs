using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

public abstract class ContestVanityItemBase : ModItem
{
	public virtual int ContestYear => 0;

	public virtual string SetCreator => "";

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { ContestYear, SetCreator });

	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.maxStack = 1;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.vanity = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}
}
