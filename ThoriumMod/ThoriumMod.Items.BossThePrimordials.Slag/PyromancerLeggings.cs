using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossThePrimordials.Slag;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PyromancerLeggings : ThoriumItem
{
	public static readonly int MagicDamage = 14;

	public static readonly int SummonDamage = 14;

	public static readonly int DamageCombined = 14;

	public static readonly int MaxMana = 20;

	public static readonly int MovementSpeed = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { DamageCombined, MaxMana, MovementSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 16;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)MagicDamage / 100f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Summon);
		damage2 += (float)SummonDamage / 100f;
		player.statManaMax2 += MaxMana;
		player.moveSpeed += (float)MovementSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<InfernoEssence>(), 3);
		obj.AddTile(412);
		obj.Register();
	}
}
