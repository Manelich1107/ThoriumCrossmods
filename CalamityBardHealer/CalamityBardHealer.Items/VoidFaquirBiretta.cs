using System;
using System.Collections.Generic;
using CalamityEntropy;
using CalamityEntropy.Common;
using CalamityEntropy.Content.Items.Armor.VoidFaquir;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[ExtendsFromMod(new string[] { "CalamityEntropy" })]
[JITWhenModsEnabled(new string[] { "CalamityEntropy" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class VoidFaquirBiretta : ModItem
{
	private float HPS;

	private int soulEssence;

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
		((ModItem)this).Item.defense = 44;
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.65f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.35f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.15f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 8;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.GetArmorPenetration(DamageClass.Generic) += 20f;
		CEUtils.Entropy(player).VFSet = true;
		if (CEUtils.Entropy(player).VoidCharge >= 1f)
		{
			return;
		}
		float hps = player.GetModPlayer<ThoriumPlayer>().healsPerSecond;
		if (hps != HPS)
		{
			if (hps > HPS)
			{
				EModPlayer obj = CEUtils.Entropy(player);
				obj.VoidCharge += Math.Abs(hps - HPS) * 0.001f;
			}
			HPS = hps;
		}
		if (player.GetModPlayer<ThoriumPlayer>().soulEssence != soulEssence)
		{
			if (player.GetModPlayer<ThoriumPlayer>().soulEssence == 0 && soulEssence > 0)
			{
				EModPlayer obj2 = CEUtils.Entropy(player);
				obj2.VoidCharge += (float)soulEssence * 0.01f;
			}
			soulEssence = player.GetModPlayer<ThoriumPlayer>().soulEssence;
		}
		if (CEUtils.Entropy(player).VoidCharge > 1f)
		{
			CEUtils.Entropy(player).VoidCharge = 1f;
		}
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		foreach (TooltipLine m in tooltips)
		{
			if (m.Mod == "Terraria" && m.Name.StartsWith("Tooltip") && m.Text.Equals("<armorBonus>"))
			{
				m.Text = (CEUtils.Entropy(Main.LocalPlayer).VFSet ? (Language.GetTextValue("Mods.CalamityEntropy.vfb") + "\n" + Language.GetTextValue("Mods.CalamityBardHealer.Items.VoidFaquirBiretta.SetBonus")) : "");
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
