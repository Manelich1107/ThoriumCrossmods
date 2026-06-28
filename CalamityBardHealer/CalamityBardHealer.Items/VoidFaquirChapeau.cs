using System.Collections.Generic;
using CalamityEntropy;
using CalamityEntropy.Common;
using CalamityEntropy.Content.Items.Armor.VoidFaquir;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Utilities;

namespace CalamityBardHealer.Items;

[ExtendsFromMod(new string[] { "CalamityEntropy" })]
[JITWhenModsEnabled(new string[] { "CalamityEntropy" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class VoidFaquirChapeau : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityEntropy");
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.buyPrice(0, 36, 0, 0);
		((ModItem)this).Item.defense = 32;
		Mod entropy = default(Mod);
		if (ModLoader.TryGetMod("CalamityEntropy", ref entropy))
		{
			((ModItem)this).Item.rare = entropy.Find<ModRarity>("VoidPurple").Type;
		}
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.25f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.15f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.inspirationRegenBonus += 0.15f;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.GetArmorPenetration(DamageClass.Generic) += 20f;
		CEUtils.Entropy(player).VFSet = true;
		if (!(CEUtils.Entropy(player).VoidCharge >= 1f))
		{
			EmpowermentTimer e = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<AquaticAbility>();
			if (e.timer > 0)
			{
				EModPlayer obj = CEUtils.Entropy(player);
				obj.VoidCharge += (float)(int)e.level * 0.0001f;
			}
			EmpowermentTimer e2 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<AttackSpeed>();
			if (e2.timer > 0)
			{
				EModPlayer obj2 = CEUtils.Entropy(player);
				obj2.VoidCharge += (float)(int)e2.level * 0.0001f;
			}
			EmpowermentTimer e3 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<CriticalStrikeChance>();
			if (e3.timer > 0)
			{
				EModPlayer obj3 = CEUtils.Entropy(player);
				obj3.VoidCharge += (float)(int)e3.level * 0.0001f;
			}
			EmpowermentTimer e4 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<Damage>();
			if (e4.timer > 0)
			{
				EModPlayer obj4 = CEUtils.Entropy(player);
				obj4.VoidCharge += (float)(int)e4.level * 0.0001f;
			}
			EmpowermentTimer e5 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<DamageReduction>();
			if (e5.timer > 0)
			{
				EModPlayer obj5 = CEUtils.Entropy(player);
				obj5.VoidCharge += (float)(int)e5.level * 0.0001f;
			}
			EmpowermentTimer e6 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<Defense>();
			if (e6.timer > 0)
			{
				EModPlayer obj6 = CEUtils.Entropy(player);
				obj6.VoidCharge += (float)(int)e6.level * 0.0001f;
			}
			EmpowermentTimer e7 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<FlatDamage>();
			if (e7.timer > 0)
			{
				EModPlayer obj7 = CEUtils.Entropy(player);
				obj7.VoidCharge += (float)(int)e7.level * 0.0001f;
			}
			EmpowermentTimer e8 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<FlightTime>();
			if (e8.timer > 0)
			{
				EModPlayer obj8 = CEUtils.Entropy(player);
				obj8.VoidCharge += (float)(int)e8.level * 0.0001f;
			}
			EmpowermentTimer e9 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<InvincibilityFrames>();
			if (e9.timer > 0)
			{
				EModPlayer obj9 = CEUtils.Entropy(player);
				obj9.VoidCharge += (float)(int)e9.level * 0.0001f;
			}
			EmpowermentTimer e10 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<JumpHeight>();
			if (e10.timer > 0)
			{
				EModPlayer obj10 = CEUtils.Entropy(player);
				obj10.VoidCharge += (float)(int)e10.level * 0.0001f;
			}
			EmpowermentTimer e11 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<LifeRegeneration>();
			if (e11.timer > 0)
			{
				EModPlayer obj11 = CEUtils.Entropy(player);
				obj11.VoidCharge += (float)(int)e11.level * 0.0001f;
			}
			EmpowermentTimer e12 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<MovementSpeed>();
			if (e12.timer > 0)
			{
				EModPlayer obj12 = CEUtils.Entropy(player);
				obj12.VoidCharge += (float)(int)e12.level * 0.0001f;
			}
			EmpowermentTimer e13 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<ResourceConsumptionChance>();
			if (e13.timer > 0)
			{
				EModPlayer obj13 = CEUtils.Entropy(player);
				obj13.VoidCharge += (float)(int)e13.level * 0.0001f;
			}
			EmpowermentTimer e14 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<ResourceGrabRange>();
			if (e14.timer > 0)
			{
				EModPlayer obj14 = CEUtils.Entropy(player);
				obj14.VoidCharge += (float)(int)e14.level * 0.0001f;
			}
			EmpowermentTimer e15 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<ResourceMaximum>();
			if (e15.timer > 0)
			{
				EModPlayer obj15 = CEUtils.Entropy(player);
				obj15.VoidCharge += (float)(int)e15.level * 0.0001f;
			}
			EmpowermentTimer e16 = PlayerHelper.GetThoriumPlayer(player).GetEmpTimer<ResourceRegen>();
			if (e16.timer > 0)
			{
				EModPlayer obj16 = CEUtils.Entropy(player);
				obj16.VoidCharge += (float)(int)e16.level * 0.0001f;
			}
			if (CEUtils.Entropy(player).VoidCharge > 1f)
			{
				CEUtils.Entropy(player).VoidCharge = 1f;
			}
		}
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		foreach (TooltipLine m in tooltips)
		{
			if (m.Mod == "Terraria" && m.Name.StartsWith("Tooltip") && m.Text.Equals("<armorBonus>"))
			{
				m.Text = (CEUtils.Entropy(Main.LocalPlayer).VFSet ? (Language.GetTextValue("Mods.CalamityEntropy.vfb") + "\n" + Language.GetTextValue("Mods.CalamityBardHealer.Items.VoidFaquirChapeau.SetBonus")) : "");
				break;
			}
		}
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod entropy = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("CalamityEntropy", ref entropy))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(entropy.Find<ModItem>("VoidBar").Type, 14).AddIngredient(calamity.Find<ModItem>("RuinousSoul").Type, 6)
				.AddIngredient(calamity.Find<ModItem>("TwistingNether").Type, 8)
				.AddTile(412)
				.Register();
		}
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (head.type == ((ModItem)this).Type && body.ModItem is VoidFaquirBodyArmor)
		{
			return legs.ModItem is VoidFaquirCuises;
		}
		return false;
	}
}
