using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Terrarium;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TerrariumGreaves : ThoriumItem
{
	private static readonly float LifeRegen = 1f;

	public static readonly int MaxLife = 15;

	private static readonly int Damage = 5;

	private static readonly int MovementSpeed = 20;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { MaxLife, LifeRegen, Damage, MovementSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.lifeRegen = (int)(LifeRegen * 2f);
		((ModItem)this).Item.defense = 20;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		player.statLifeMax2 += MaxLife;
		player.moveSpeed += (float)MovementSpeed / 100f;
		player.GetThoriumPlayer().armorTerrariumGreaves = true;
		player.noFallDmg = true;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)Damage / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 12);
		obj.AddTile(412);
		obj.Register();
	}
}
