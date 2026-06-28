using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Banners;

public abstract class BannerItemBase : ModItem
{
	public abstract LocalizedText NPCNameText { get; }

	public override LocalizedText Tooltip => ThoriumLocalization.ConcatenateNoSpaceText.WithFormatArgs(new object[2]
	{
		Language.GetText("CommonItemTooltip.BannerBonus"),
		NPCNameText
	});

	public sealed override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 10;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}
}
