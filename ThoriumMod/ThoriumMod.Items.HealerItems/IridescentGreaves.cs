using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class IridescentGreaves : ThoriumItem
{
	public static readonly int Damage = 10;

	public static readonly int MovementSpeed = 8;

	public static readonly int BonusHealing = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, MovementSpeed, BonusHealing });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 80, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 6;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += (float)Damage / 100f;
		player.moveSpeed += (float)MovementSpeed / 100f;
		player.GetThoriumPlayer().healBonus += BonusHealing;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 12);
		obj.AddIngredient(4412, 1);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 6);
		obj.AddTile(ModContent.TileType<ArcaneArmorFabricator>());
		obj.Register();
	}
}
