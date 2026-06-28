using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.String;

public class UnbreakableCombatUkulelePro2 : BardProjectile, ILocalizedModType, IModType
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 60;
		((Entity)((ModProjectile)this).Projectile).height = 60;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 200;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void AI()
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X / Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) * 0.3f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if ((double)((ModProjectile)this).Projectile.ai[0] == 0.0)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (!((double)((ModProjectile)this).Projectile.ai[1] < 40.0))
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			return;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		float num1 = 8f;
		float num2 = 4f;
		Vector2 vector2 = default(Vector2);
		((Vector2)(ref vector2))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.75f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.75f);
		float num3 = ((Entity)player).position.X + (float)(((Entity)player).width / 5) - vector2.X;
		float num4 = ((Entity)player).position.Y + (float)(((Entity)player).height / 5) - vector2.Y;
		float num5 = (float)Math.Sqrt((double)num3 * (double)num3 + (double)num4 * (double)num4);
		if ((double)num5 > 3000.0)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if ((double)num5 > 0.0)
		{
			num5 = num1 / num5;
		}
		float num6 = num3 * num5;
		float num7 = num4 * num5;
		if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X < (double)num6)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num2;
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X < 0.0 && (double)num6 > 0.0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num2;
			}
		}
		else if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X > (double)num6)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num2;
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X > 0.0 && (double)num6 < 0.0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num2;
			}
		}
		if ((double)((Entity)((ModProjectile)this).Projectile).velocity.Y < (double)num7)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num2;
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.Y < 0.0 && (double)num7 > 0.0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num2;
			}
		}
		else if ((double)((Entity)((ModProjectile)this).Projectile).velocity.Y > (double)num7)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num2;
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.Y > 0.0 && (double)num7 < 0.0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num2;
			}
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Rectangle rect = ((ModProjectile)this).Projectile.getRect();
			if (((Rectangle)(ref rect)).Intersects(player.getRect()))
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<UnbreakableCombatUkulelePro3>(), ((ModProjectile)this).Projectile.damage, 0f, -1, 0f, 0f, 0f);
		((ModProjectile)this).Projectile.Kill();
	}
}
