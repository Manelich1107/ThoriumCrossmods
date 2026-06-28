using System;
using CalamityMod.Projectiles.Magic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace Ragnarok.Projectiles;

public class MelterAmpOverride : BardProjectile, ILocalizedModType, IModType
{
	public override string Texture => "CalamityMod/Projectiles/Magic/MelterAmp";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 6000;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		bool isProjectile = ((ModProjectile)this).Projectile.type == ModContent.ProjectileType<MelterAmpOverride>();
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (isProjectile)
		{
			if (player.dead)
			{
				((Entity)((ModProjectile)this).Projectile).active = false;
				return;
			}
			if (player.ownedProjectileCounts[ModContent.ProjectileType<MelterAmpOverride>()] > 1)
			{
				((Entity)((ModProjectile)this).Projectile).active = false;
				return;
			}
			Item activeItem = ((!Main.mouseItem.IsAir) ? Main.mouseItem : player.HeldItem);
			if (!activeItem.CountsAsClass<BardDamage>())
			{
				((Entity)((ModProjectile)this).Projectile).active = false;
				return;
			}
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.75f, 0.75f, 0.75f);
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.ai[0] > 6f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			int Damage = ((ModProjectile)this).Projectile.damage;
			((ModProjectile)this).Projectile.netUpdate = true;
			Vector2 projAimDirection = default(Vector2);
			((Vector2)(ref projAimDirection))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float ampXDirection = (float)Main.mouseX + Main.screenPosition.X - projAimDirection.X;
			float ampYDirection = (float)Main.mouseY + Main.screenPosition.Y - projAimDirection.Y;
			if (player.gravDir == -1f)
			{
				ampYDirection = Main.screenPosition.Y + (float)Main.screenHeight - (float)Main.mouseY - projAimDirection.Y;
			}
			float ampAimDistance = (float)Math.Sqrt(ampXDirection * ampXDirection + ampYDirection * ampYDirection);
			if (ampAimDistance == 0f)
			{
				((Vector2)(ref projAimDirection))._002Ector(((Entity)player).position.X + (float)(((Entity)player).width / 2), ((Entity)player).position.Y + (float)(((Entity)player).height / 2));
				ampXDirection = ((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f - projAimDirection.X;
				ampYDirection = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f - projAimDirection.Y;
				ampAimDistance = (float)Math.Sqrt(ampXDirection * ampXDirection + ampYDirection * ampYDirection);
			}
			ampAimDistance = 20f / ampAimDistance;
			ampXDirection *= ampAimDistance;
			ampYDirection *= ampAimDistance;
			float VelocityX = ampXDirection;
			float VelocityY = ampYDirection;
			int type;
			if (Main.rand.Next(0, 2) == 0)
			{
				Damage = (int)((float)((ModProjectile)this).Projectile.damage * 1.5f);
				type = ModContent.ProjectileType<MelterNote1>();
			}
			else
			{
				VelocityX *= 1.5f;
				VelocityY *= 1.5f;
				type = ModContent.ProjectileType<MelterNote2>();
			}
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, VelocityX, VelocityY, type, Damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 5)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame > 2)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
