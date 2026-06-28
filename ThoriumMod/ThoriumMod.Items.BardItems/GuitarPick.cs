using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class GuitarPick : BardItem
{
	public static readonly int AttackSpeed = 5;

	public static readonly int BounceBonus = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { AttackSpeed, BounceBonus });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += (float)AttackSpeed / 100f;
		thoriumPlayer.bardBounceBonus += BounceBonus;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.Darksteel.SmoothCoal>(), 10);
		obj.AddRecipeGroup(ThoriumRecipes.AnySilverBarGroup, 6);
		obj.AddTile(ModContent.TileType<ArcaneArmorFabricator>());
		obj.Register();
	}
}
