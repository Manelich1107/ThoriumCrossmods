using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ReactionCorrosive : ThoriumProjectile
{
	public int choice;

	public int randomTick;

	public bool decide;

	public bool scaleUp = true;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 52;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeOutTime = 30;
		fadeOutSpeed = 6;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Corrosion>(), 180, false);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().setPlague)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 0.2f;
		}
	}

	public override void AI()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (!decide)
		{
			choice = Main.rand.Next(110, 120);
			decide = true;
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 52, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 100, default(Color), 1.5f);
			Main.dust[DustID].noGravity = true;
		}
		if (((ModProjectile)this).Projectile.timeLeft >= choice)
		{
			return;
		}
		if (scaleUp)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale += 0.01f;
			if (((ModProjectile)this).Projectile.scale >= 1.4f)
			{
				scaleUp = false;
			}
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 5)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		else
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.scale -= 0.03f;
			if (((ModProjectile)this).Projectile.scale <= 1f && !scaleUp)
			{
				scaleUp = true;
			}
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 10)
			{
				Projectile projectile6 = ((ModProjectile)this).Projectile;
				projectile6.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
