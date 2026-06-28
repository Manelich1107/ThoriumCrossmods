using System;
using System.Collections.Generic;
using CalamityBardHealer.Projectiles;
using CalamityMod.CustomRecipes;
using CalamityMod.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;

namespace CalamityBardHealer.Items;

public class ElectricQuarterstaff : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.crit = 12;
		((ModItem)this).Item.damage = 46;
		base.scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 94;
		((Entity)((ModItem)this).Item).height = 94;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 80, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.ElectricQuarterstaff>();
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			Func<bool> condition = default(Func<bool>);
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("MysteriousCircuitry").Type, 15).AddIngredient(calamity.Find<ModItem>("DubiousPlating").Type, 5)
				.AddRecipeGroup("AnyMythrilBar", 10)
				.AddIngredient(549, 20)
				.AddCondition(ArsenalTierGatedRecipe.ConstructRecipeCondition(2, ref condition), condition)
				.AddTile(134)
				.Register();
		}
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		((ThoriumItem)this).ModifyTooltips(tooltips);
		CalamityGlobalItem.InsertKnowledgeTooltip(tooltips, 2, false);
	}
}
