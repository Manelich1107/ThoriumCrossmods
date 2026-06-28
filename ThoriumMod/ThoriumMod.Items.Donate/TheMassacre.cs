using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class TheMassacre : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 110;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.reuseDelay = 10;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = 134;
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.useAmmo = AmmoID.Rocket;
	}

	public override bool CanUseItem(Player player)
	{
		return player.statLife > 2;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		int massacre = ModContent.ProjectileType<TheMassacrePro>();
		Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, massacre, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleTheMassacre, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(759, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<DarkMatter>(), 8);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangeAlienTech>(), 2);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
