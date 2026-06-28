using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossThePrimordials.Slag;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PyromancerTabard : ThoriumItem
{
	public static readonly int MagicDamage = 18;

	public static readonly int SummonDamage = 18;

	public static readonly int DamageCombined = 18;

	public static readonly int MaxMana = 20;

	public static readonly int CritChance = 16;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { DamageCombined, MaxMana, CritChance });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 18;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		player.statManaMax2 += MaxMana;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)MagicDamage / 100f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Summon);
		damage2 += (float)SummonDamage / 100f;
		player.GetCritChance(DamageClass.Magic) += CritChance;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<InfernoEssence>(), 4);
		obj.AddTile(412);
		obj.Register();
	}
}
