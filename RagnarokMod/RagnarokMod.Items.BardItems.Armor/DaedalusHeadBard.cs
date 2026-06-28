using CalamityMod.Items;
using CalamityMod.Items.Armor.Daedalus;
using CalamityMod.Items.Materials;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DaedalusHeadBard : BardItem
{
	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPinkBuyPrice;
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 6;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		return body.type == ModContent.ItemType<DaedalusBreastplate>() && legs.type == ModContent.ItemType<DaedalusLeggings>();
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadowSubtle = true;
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonus");
		player.GetRagnarokModPlayer().daedalusBard = true;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.08f;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.12f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 5f;
		thoriumPlayer.bardResourceMax2 += 2;
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		empPool.Add<AttackSpeed>((byte)1);
		empPool.Add<Damage>((byte)1);
	}

	public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
		duration += 600;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<CryonicBar>(7).AddIngredient<EssenceofEleum>(1)
			.AddTile(134)
			.Register();
	}
}
