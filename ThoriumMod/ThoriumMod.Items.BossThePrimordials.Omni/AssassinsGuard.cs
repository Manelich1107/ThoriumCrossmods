using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossThePrimordials.Omni;

[LegacyName(new string[] { "OmniBody" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AssassinsGuard : ThoriumItem
{
	public static readonly int Damage = 16;

	public static readonly int AttackSpeed = 20;

	public static readonly int CritChance = 15;

	public static readonly int NoAmmoConsume = 25;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { Damage, AttackSpeed, CritChance, NoAmmoConsume });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 22;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Ranged);
		damage += (float)Damage / 100f;
		player.GetAttackSpeed(DamageClass.Ranged) += (float)AttackSpeed / 100f;
		player.GetCritChance(DamageClass.Ranged) += CritChance;
		player.ammoCost75 = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DeathEssence>(), 4);
		obj.AddTile(412);
		obj.Register();
	}
}
