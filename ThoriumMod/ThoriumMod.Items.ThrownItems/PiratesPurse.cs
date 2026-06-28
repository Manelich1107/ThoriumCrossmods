using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ThrownItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PiratesPurse : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.IsABelt[((ModItem)this).Item.waistSlot] = true;
	}

	public override void SetDefaults()
	{
		accDamage = "25% basic damage";
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accPiratesPurse = true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		base.ModifyTooltips(list);
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		modPlayer.AddCoinTooltip(list, modPlayer.accPiratesPurseMoney);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ThiefsWallet>(), 1);
		obj.AddIngredient(ModContent.ItemType<DeadEyePatch>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
