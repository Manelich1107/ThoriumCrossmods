using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Lodestone;

[LegacyName(new string[] { "LodeStoneChestGaurd" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LodeStoneChestGuard : ModItem
{
	public static readonly int CritChance = 4;

	public static readonly int Damage = 8;

	public static readonly int AttackSpeed = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { CritChance, Damage, AttackSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 18;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		player.GetCritChance(DamageClass.Melee) += CritChance;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Melee);
		damage += (float)Damage / 100f;
		player.GetAttackSpeed(DamageClass.Melee) += (float)AttackSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LodeStoneIngot>(), 16);
		obj.AddTile(134);
		obj.Register();
	}
}
