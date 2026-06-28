using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.BasicAccessories;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TurnUndead : ThoriumItem
{
	public static readonly int DamageReduction = ProtectiveEnergy.DamageReduction;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DamageReduction });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		player.aggro -= 400;
		int aegisBuff = ModContent.BuffType<ProtectiveEnergy>();
		player.AddBuff(aegisBuff, 30, true, false);
		if (Main.netMode == 1 && Main.myPlayer != ((Entity)player).whoAmI)
		{
			Player localPlayer = Main.LocalPlayer;
			if (((Entity)localPlayer).DistanceSQ(((Entity)player).Center) < 160000f)
			{
				localPlayer.AddBuff(aegisBuff, 30, true, false);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<FearMonger>(), 1);
		obj.AddIngredient(ModContent.ItemType<AncientAegis>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
