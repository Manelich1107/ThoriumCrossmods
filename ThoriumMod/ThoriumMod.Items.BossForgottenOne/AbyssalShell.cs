using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossForgottenOne;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AbyssalShell : ThoriumItem
{
	public static readonly int Cooldown = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Cooldown });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 4;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.expert = true;
		accessoryType = AccessoryType.HibernationCharm;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accAbyssalShell = true;
	}
}
