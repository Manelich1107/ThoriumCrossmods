using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class Bonesaw : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 14;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 6.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 50);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BonesawPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override void UseAnimation(Player player)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = SoundID.Item19;
			((ModItem)this).Item.noUseGraphic = true;
			((ModItem)this).Item.noMelee = true;
		}
		else
		{
			((ModItem)this).Item.UseSound = SoundID.Item1;
			((ModItem)this).Item.noUseGraphic = false;
			((ModItem)this).Item.noMelee = false;
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		if (player.GetThoriumPlayer().itemBonesawCharge > 0)
		{
			return true;
		}
		return false;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)target).active)
		{
			int amountIncrease = 2;
			int amountMax = 10;
			int amount = 0;
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (thoriumPlayer.itemBonesawCharge >= amountMax - amountIncrease && thoriumPlayer.itemBonesawCharge <= amountMax)
			{
				amount = amountMax - thoriumPlayer.itemBonesawCharge;
			}
			else if (thoriumPlayer.itemBonesawCharge < amountMax)
			{
				amount = amountIncrease;
			}
			if (amount > 0)
			{
				SoundEngine.PlaySound(ref SoundID.NPCHit11, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				thoriumPlayer.itemBonesawCharge += amount;
				CombatText.NewText(((Entity)player).Hitbox, new Color(255, 100, 50), "+" + amount, false, true);
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (thoriumPlayer.itemBonesawCharge > 0)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Center.Y, velocity.X, velocity.Y, type, (int)((float)damage * 1.5f), knockback, ((Entity)player).whoAmI, (float)Main.rand.Next(3), 0f, 0f);
				thoriumPlayer.itemBonesawCharge--;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Blood>(), 2);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 8);
		obj.AddTile(16);
		obj.Register();
	}
}
