using CalamityMod;
using CalamityMod.ExtraJumps;
using CalamityMod.Items;
using CalamityMod.Items.Armor.Statigel;
using CalamityMod.Items.Materials;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.HealerItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class StatigelHeadHealer : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLightRedBuyPrice;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 5;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonus");
		CalamityUtils.Calamity(player).statigelSet = true;
		((ExtraJumpState)(ref player.GetJumpState<StatigelJump>())).Enable();
		Player.jumpHeight += 5;
		player.jumpSpeedBoost += 0.6f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		player.statManaMax2 += 20;
		player.manaCost *= 0.95f;
		thoriumPlayer.healBonus += 2;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		return body.type == ModContent.ItemType<StatigelArmor>() && legs.type == ModContent.ItemType<StatigelGreaves>();
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= 0.1f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += 0.2f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 7f;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<PurifiedGel>(5).AddIngredient<BlightedGel>(5)
			.AddTile(220)
			.Register();
	}
}
