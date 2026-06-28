using CalamityMod.CalPlayer;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SilvaGuardianHelmet : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 24;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("CosmicPurple").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 28, 0, 0);
		((ModItem)this).Item.defense = 28;
		((ModItem)this).Item.maxStack = 1;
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
		damage += 0.42f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.3f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 12f;
		player.lifeRegen += 5;
		player.statLifeMax2 += 100;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 15;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("PlantyMush").Type, 6).AddIngredient(calamity.Find<ModItem>("EffulgentFeather").Type, 9)
				.AddIngredient(calamity.Find<ModItem>("AscendantSpiritEssence").Type, 2)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.32f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += 0.11f;
		player.GetModPlayer<ThorlamityPlayer>().silvaHealer = true;
		player.GetModPlayer<CalamityPlayer>().silvaSet = true;
		player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.Items.SilvaGuardianHelmet.SetBonus") + "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PostMoonLord.SilvaArmor.CommonSetBonus", new object[4] { 5, 5, 5, 5 });
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return true;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("SilvaArmor").Type)
		{
			return legs.type == calamity.Find<ModItem>("SilvaLeggings").Type;
		}
		return false;
	}
}
