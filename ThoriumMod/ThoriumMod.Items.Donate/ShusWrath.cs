using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class ShusWrath : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 68;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 38;
		((ModItem)this).Item.useAnimation = 38;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ShusArrow>();
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		if (type == 1)
		{
			type = ModContent.ProjectileType<ShusArrow>();
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleShusWrath, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3783, 2);
		donatorRecipe.AddIngredient(ModContent.ItemType<PharaohsBreath>(), 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
