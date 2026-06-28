using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Lodestone;

[LegacyName(new string[] { "LodeStoneShinGaurds" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LodeStoneShinGuards : ModItem
{
	public static readonly int CritChance = 3;

	public static readonly int Damage = 6;

	public static readonly int MovementSpeed = 12;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { CritChance, Damage, MovementSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 40, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 16;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		player.GetCritChance(DamageClass.Melee) += CritChance;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Melee);
		damage += (float)Damage / 100f;
		player.moveSpeed += (float)MovementSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LodeStoneIngot>(), 12);
		obj.AddTile(134);
		obj.Register();
	}
}
