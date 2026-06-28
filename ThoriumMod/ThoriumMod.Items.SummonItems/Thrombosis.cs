using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Minions;

namespace ThoriumMod.Items.SummonItems;

public class Thrombosis : ModItem
{
	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { ThrombosisDebuff.TagDamage });

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToWhip(ModContent.ProjectileType<ThrombosisPro>(), 46, 2f, 4f, 30);
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override bool MeleePrefix()
	{
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BloodCell>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
