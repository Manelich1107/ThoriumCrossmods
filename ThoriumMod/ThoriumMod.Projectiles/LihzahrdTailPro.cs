using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class LihzahrdTailPro : ModProjectile
{
	public int failsafeTimer;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.5f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage += Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X * 0.02f);
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(20, 180, false);
	}

	public override void AI()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.dead || ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 250000f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if (thoriumPlayer.accLihzahrdTail.Active)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) > ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width / 2))
		{
			((Entity)((ModProjectile)this).Projectile).direction = 1;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).direction = -1;
		}
		Vector2 offSet = default(Vector2);
		((Vector2)(ref offSet))._002Ector(0f, 6f);
		Vector2 val = Main.player[((ModProjectile)this).Projectile.owner].MountedCenter + offSet;
		Vector2 vector20 = default(Vector2);
		((Vector2)(ref vector20))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		float num205 = val.X - vector20.X;
		float num206 = val.Y - vector20.Y;
		float num207 = (float)Math.Sqrt(num205 * num205 + num206 * num206);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			float num208 = 160f;
			((ModProjectile)this).Projectile.tileCollide = true;
			if (num207 > num208)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			else
			{
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.9f;
				}
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 1f;
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.9f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			float inverseMeleeSpeed = 1f / Main.player[((ModProjectile)this).Projectile.owner].GetTotalAttackSpeed(DamageClass.Melee);
			float num209 = 14f / inverseMeleeSpeed;
			float num210 = 0.9f / inverseMeleeSpeed;
			float num211 = 300f / inverseMeleeSpeed;
			Math.Abs(num205);
			Math.Abs(num206);
			if (((ModProjectile)this).Projectile.ai[1] == 1f)
			{
				((ModProjectile)this).Projectile.tileCollide = false;
			}
			if (num207 > num211 || !((ModProjectile)this).Projectile.tileCollide)
			{
				((ModProjectile)this).Projectile.ai[1] = 1f;
				if (((ModProjectile)this).Projectile.tileCollide)
				{
					((ModProjectile)this).Projectile.netUpdate = true;
				}
				((ModProjectile)this).Projectile.tileCollide = false;
			}
			if (!((ModProjectile)this).Projectile.tileCollide)
			{
				num210 *= 2f;
			}
			int num212 = 60;
			if (num207 > (float)num212 || !((ModProjectile)this).Projectile.tileCollide)
			{
				num207 = num209 / num207;
				num205 *= num207;
				num206 *= num207;
				new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y);
				float num213 = num205 - ((Entity)((ModProjectile)this).Projectile).velocity.X;
				float num214 = num206 - ((Entity)((ModProjectile)this).Projectile).velocity.Y;
				float num215 = (float)Math.Sqrt(num213 * num213 + num214 * num214);
				num215 = num210 / num215;
				num213 *= num215;
				num214 *= num215;
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.98f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.98f;
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num213;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num214;
			}
			else
			{
				if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.Y) < 6f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.96f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.2f;
				}
				if (((Entity)Main.player[((ModProjectile)this).Projectile.owner]).velocity.X == 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.96f;
				}
			}
		}
		if (((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 256f)
		{
			failsafeTimer++;
			if (failsafeTimer > 60)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		else
		{
			failsafeTimer = 0;
		}
		((ModProjectile)this).Projectile.rotation = (float)Math.Atan2(num206, num205) - ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain");
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
