using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Illumite;

[LegacyName(new string[] { "IllumiteBow" })]
public class IllumiteShotbow : ModItem
{
	public override void SetDefaults()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 42;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 75, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.shoot = 1;
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public override void HoldItem(Player player)
	{
		player.GetThoriumPlayer().itemIllumiteRanged = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IllumiteIngot>(), 8);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
