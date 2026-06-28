using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class LingeringWill : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((ModItem)this).Item.damage = 204;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 38;
		((ModItem)this).Item.useAnimation = 38;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LingeringWillPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override void UseAnimation(Player player)
	{
		if (player.GetThoriumPlayer().itemLingeringWillStage < 2)
		{
			((ModItem)this).Item.reuseDelay = 0;
		}
		else
		{
			((ModItem)this).Item.reuseDelay = 30;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.itemLingeringWillStageTimer = 60;
		if (thoriumPlayer.itemLingeringWillStage < 2)
		{
			float startRotation = 0f;
			int swingDirection = thoriumPlayer.itemLingeringWillStage;
			if (player.TryGetMousePosition(out var mousePosition))
			{
				startRotation = Utils.ToRotation(((Entity)player).Center - mousePosition);
			}
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, (float)swingDirection, startRotation, 0f);
			thoriumPlayer.itemLingeringWillStage++;
		}
		else
		{
			type = ModContent.ProjectileType<LingeringWillPro2>();
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, velocity, type, (int)((float)damage * 1.5f), knockback, ((Entity)player).whoAmI, (float)Main.rand.Next(4), 0f, 0f);
			thoriumPlayer.itemLingeringWillStage = 0;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleLingeringWill, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(671, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<HolyKnightsAlloy>(), 8);
		donatorRecipe.AddIngredient(527, 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
