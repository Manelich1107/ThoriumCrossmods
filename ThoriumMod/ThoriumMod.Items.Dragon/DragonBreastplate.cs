using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Vanity;

namespace ThoriumMod.Items.Dragon;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DragonBreastplate : ModItem
{
	public static readonly int Damage = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Damage });

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AncientDragonBreastplate>();
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 40, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 12;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)Damage / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GreenDragonScale>(), 20);
		obj.AddTile(134);
		obj.Register();
	}
}
