using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Terrarium;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TerrariumBreastPlate : ThoriumItem
{
	private static readonly float LifeRegen = 1f;

	public static readonly int MaxLife = 25;

	private static readonly int Damage = 15;

	private static readonly int CritChance = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { MaxLife, LifeRegen, Damage, CritChance });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.lifeRegen = (int)(LifeRegen * 2f);
		((ModItem)this).Item.defense = 22;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		player.GetThoriumPlayer().armorTerrariumBreastPlate = true;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)Damage / 100f;
		player.GetCritChance(DamageClass.Generic) += CritChance;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 16);
		obj.AddTile(412);
		obj.Register();
	}
}
