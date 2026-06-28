using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class Bellerose : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 25;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(1);
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BelleroseBlast>();
		((ModItem)this).Item.shootSpeed = 4f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return player.GetThoriumPlayer().bellaCharge >= 3;
	}

	public override void UseAnimation(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 5;
			((ModItem)this).Item.noMelee = true;
			((ModItem)this).Item.noUseGraphic = true;
		}
		else
		{
			((ModItem)this).Item.useStyle = 1;
			((ModItem)this).Item.noMelee = false;
			((ModItem)this).Item.noUseGraphic = false;
		}
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.bellaCharge < 3)
		{
			thoriumPlayer.bellaCharge++;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			return false;
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<BellerosePro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.bellaCharge >= 3)
		{
			SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 1.85f, velocity.Y * 1.85f, type, (int)((double)damage * 1.5), 10f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			thoriumPlayer.bellaCharge = 0;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBellerose, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 16);
		donatorRecipe.AddIngredient(173, 20);
		donatorRecipe.AddIngredient(946, 1);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
