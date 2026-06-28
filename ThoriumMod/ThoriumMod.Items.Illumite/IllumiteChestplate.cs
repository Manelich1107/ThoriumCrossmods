using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Illumite;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class IllumiteChestplate : ModItem
{
	public static readonly int Damage = 10;

	public static readonly int AttackSpeed = 15;

	public static readonly int SaveAmmoChance = 20;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { SaveAmmoChance, Damage, AttackSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.defense = 18;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Ranged);
		damage += (float)Damage / 100f;
		player.GetAttackSpeed(DamageClass.Ranged) += (float)AttackSpeed / 100f;
		player.ammoCost80 = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IllumiteIngot>(), 20);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
