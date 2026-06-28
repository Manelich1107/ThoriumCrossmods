using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class BloodGlory : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 135;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(10);
		((ModItem)this).Item.UseSound = SoundID.Item71;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BloodGloryPro1>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<BloodGloryPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			int dmg = (int)((float)damage * (1f + 0.2f * (float)thoriumPlayer.bloodGloryDonate));
			int slam = Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 22f, (float)((Entity)player).direction * 8f, 0f, ModContent.ProjectileType<BloodGloryPro4>(), dmg, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Main.projectile[slam].timeLeft = 10 + 8 * thoriumPlayer.bloodGloryDonate;
			thoriumPlayer.bloodGloryDonate = 0;
			return false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBloodGlory, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3467, 15);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
