using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class BuffaloLauncherPro3 : ModProjectile
{
	public bool shift;

	public float rotation;

	public float rotation2;

	public int pulse1Frame;

	public int pulse1;

	public int pulse2Frame;

	public int pulse2;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 7;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 98;
		((Entity)((ModProjectile)this).Projectile).height = 98;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 14;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, pulse1Frame, 0, 0);
		Rectangle frame2 = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, pulse2Frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, lightColor * 0.75f, rotation, drawOrigin, 1f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame2, lightColor * 0.6f, rotation2, drawOrigin, 1f, (SpriteEffects)0, 0f);
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(323, 300, false);
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.1f;
		rotation += 0.01f;
		rotation2 -= 0.05f;
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame += ((!shift) ? 1 : (-1));
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 4 && !shift)
		{
			shift = true;
		}
		if (((ModProjectile)this).Projectile.frame <= 1 && shift)
		{
			shift = false;
		}
		pulse1++;
		if (pulse1 > 6)
		{
			pulse1Frame += ((!shift) ? 1 : (-1));
			pulse1 = 0;
		}
		if (pulse1Frame >= 4 && !shift)
		{
			shift = true;
		}
		if (pulse1Frame <= 1 && shift)
		{
			shift = false;
		}
		pulse2++;
		if (pulse2 > 3)
		{
			pulse2Frame += ((!shift) ? 1 : (-1));
			pulse2 = 0;
		}
		if (pulse2Frame >= 4 && !shift)
		{
			shift = true;
		}
		if (pulse2Frame <= 1 && shift)
		{
			shift = false;
		}
	}
}
