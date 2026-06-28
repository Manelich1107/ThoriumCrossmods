using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

public class GuidetoOvercomingGrief : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateInventory(Player player)
	{
		player.GetThoriumPlayer().accOvercomingGrief = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accOvercomingGrief = true;
	}

	public override bool CanRightClick()
	{
		return true;
	}

	public override void RightClick(Player player)
	{
		((ModItem)this).Item.ChangeItemType(ModContent.ItemType<GuidetoOvercomingGriefInactive>());
	}

	public override bool ConsumeItem(Player player)
	{
		return false;
	}
}
