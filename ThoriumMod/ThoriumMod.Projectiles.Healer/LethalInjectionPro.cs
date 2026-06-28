using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class LethalInjectionPro : ModProjectile
{
	public int offsetX;

	public int counter;

	public int empower;

	public int empowerTimer;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 54;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
	}

	public override void AI()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vector24 = player.RotatedRelativePoint(player.MountedCenter, true, true);
		if (player.channel && !player.noItems && !player.CCed && player.TryGetMousePosition(out var mousePosition))
		{
			float speed = player.HeldItem.shootSpeed * ((ModProjectile)this).Projectile.scale;
			Vector2 toMouse = mousePosition - vector24;
			if (((Vector2)(ref toMouse)).Length() > speed)
			{
				((Vector2)(ref toMouse)).Normalize();
				toMouse *= speed;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = toMouse;
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).position.X = vector24.X + (float)(((Entity)player).direction * 16) - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction);
		((Entity)((ModProjectile)this).Projectile).position.Y = vector24.Y + 4f - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((ModProjectile)this).Projectile.rotation = (float)(Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X) + 1.5700000524520874);
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction);
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * (1f + (float)Main.rand.Next(-3, 4) * 0.01f);
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			int interval = (int)(8f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance));
			if (((ModProjectile)this).Projectile.ai[1] > (float)interval)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
				Shoot(player);
			}
		}
	}

	private void Shoot(Player player)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		Item item = player.HeldItem;
		int damage = default(int);
		float knockBack = default(float);
		int usedAmmoItemId = default(int);
		int projToShoot = default(int);
		float speed = default(float);
		if (!player.PickAmmo(item, ref projToShoot, ref speed, ref damage, ref knockBack, ref usedAmmoItemId, false))
		{
			SoundEngine.PlaySound(ref SoundID.Item63, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			return;
		}
		projToShoot = ModContent.ProjectileType<LethalInjectionPro2>();
		speed -= ContentSamples.ItemsByType[usedAmmoItemId].shootSpeed;
		IEntitySource source_ItemUse_WithPotentialAmmo = player.GetSource_ItemUse_WithPotentialAmmo(item, usedAmmoItemId, (string)null);
		Vector2 vector = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
		float mag = ((Vector2)(ref vector)).Length();
		if (mag > speed)
		{
			mag = speed / mag;
			vector *= mag;
		}
		vector = Utils.RotatedByRandom(vector, (double)MathHelper.ToRadians(2f));
		Projectile.NewProjectile(source_ItemUse_WithPotentialAmmo, ((Entity)((ModProjectile)this).Projectile).Center, vector, projToShoot, damage, knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 4)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
