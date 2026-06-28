using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.DevSetHandler;

namespace ThoriumMod.Items.Dev;

public abstract class DevItemBase : ThoriumItem
{
	public override LocalizedText Tooltip => DevSetSystem.DevItemText;

	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 9;
		((ModItem)this).Item.vanity = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}
}
