using System;
using System.Collections.Generic;
using CalamityBardHealer.Projectiles;
using CalamityMod.CustomRecipes;
using CalamityMod.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class Exorectionist : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		base.healType = (HealType)1;
		base.healAmount = 14;
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			base.healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)base.healAmount, 1f);
		}
		base.healDisplay = true;
		base.isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 40;
		((Entity)((ModItem)this).Item).width = 72;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 1;
		((ModItem)this).Item.useAnimation = 1;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 24, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("CosmicPurple").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.UseSound = SoundID.Item94;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.Exorectionist>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			Func<bool> condition = default(Func<bool>);
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("MysteriousCircuitry").Type, 15).AddIngredient(calamity.Find<ModItem>("DubiousPlating").Type, 25)
				.AddIngredient(calamity.Find<ModItem>("CosmiliteBar").Type, 8)
				.AddIngredient(calamity.Find<ModItem>("AscendantSpiritEssence").Type, 2)
				.AddCondition(ArsenalTierGatedRecipe.ConstructRecipeCondition(5, ref condition), condition)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		((ThoriumItem)this).ModifyTooltips(tooltips);
		CalamityGlobalItem.InsertKnowledgeTooltip(tooltips, 5, false);
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2(16f, 0f) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
