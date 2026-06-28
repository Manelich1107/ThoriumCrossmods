using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Dread;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DreadChestPlate : ModItem
{
	public static readonly int Damage = 20;

	public static readonly int AttackSpeed = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Damage, AttackSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 24, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 19;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Melee);
		damage += (float)Damage / 100f;
		player.GetAttackSpeed(DamageClass.Melee) += (float)AttackSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DreadSoul>(), 18);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
