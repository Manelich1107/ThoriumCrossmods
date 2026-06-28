using CalamityMod.CalPlayer;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HydrothermicGasMask : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.defense = 17;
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
		damage += 0.39f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.27f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 6f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 4;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		player.GetModPlayer<CalamityPlayer>().ataxiaBlaze = true;
		player.GetModPlayer<ThorlamityPlayer>().ataxiaHealer = true;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.28f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.09f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += 0.09f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 2;
		player.setBonus = Language.GetText("Mods.CalamityBardHealer.Items.HydrothermicGasMask.SetBonus").Format(new object[1] { ModLoader.GetMod("ThoriumMod").Call(new object[2] { "GetHealerHealBonus", player }) }).ToString() + "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.Hardmode.HydrothermicArmor.CommonSetBonus", (object)50);
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
		player.GetModPlayer<CalamityPlayer>().hydrothermalSmoke = true;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("ScoriaBar").Type, 7).AddIngredient(calamity.Find<ModItem>("EssenceofHavoc").Type, 1)
				.AddTile(134)
				.Register();
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return false;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("HydrothermicArmor").Type)
		{
			return legs.type == calamity.Find<ModItem>("HydrothermicSubligar").Type;
		}
		return false;
	}
}
