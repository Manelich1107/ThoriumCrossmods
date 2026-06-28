using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "TerrariansKnife" })]
public class TerrariansLastKnife : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 250;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 8;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.knockBack = 7f;
		((ModItem)this).Item.value = Item.sellPrice(0, 25, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(ModContent.RarityType<BloodOrangeRarity>());
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TerrariansLastKnifePro>();
		((ModItem)this).Item.shootSpeed = 12f;
		isCheat = true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return player.statLife > (int)((float)player.statLifeMax2 * 0.05f);
		}
		return true;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2 && target.IsHostile() && player.statLife < player.statLifeMax2)
		{
			player.HealLife(damageDone / 25);
			for (int i = 0; i < 15; i++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 235, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-55, 56);
				int num8 = Main.rand.Next(-55, 56);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
			}
		}
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f;
		}
		return 0.2f;
	}

	public override void UseAnimation(Player player)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse != 2)
		{
			thoriumPlayer.lastKnifeGlow = true;
			((ModItem)this).Item.UseSound = SoundID.Item1;
		}
		else
		{
			thoriumPlayer.lastKnifeGlow = false;
			((ModItem)this).Item.UseSound = SoundID.Item74;
		}
	}

	public override bool CanShoot(Player player)
	{
		return player.altFunctionUse == 2;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			return false;
		}
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		CombatText.NewText(player.getRect(), CombatTextHelper.DamagedFriendlyReduced, (int)((float)player.statLifeMax2 * 0.05f), false, false);
		player.statLife -= (int)((float)player.statLifeMax2 * 0.05f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, type, (int)((float)damage * 3f), knockback * 0.25f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleTerrariansLastKnife, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3106, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<InfernoEssence>(), 3);
		donatorRecipe.AddIngredient(ModContent.ItemType<DeathEssence>(), 3);
		donatorRecipe.AddIngredient(ModContent.ItemType<OceanEssence>(), 3);
		donatorRecipe.AddIngredient(3467, 20);
		donatorRecipe.AddIngredient(3459, 26);
		donatorRecipe.AddIngredient(3456, 26);
		donatorRecipe.AddIngredient(3457, 26);
		donatorRecipe.AddIngredient(3458, 26);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
