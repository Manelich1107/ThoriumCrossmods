using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class IllumiteMissile : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 150;
		((ModProjectile)this).AIType = 14;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<IlluminatedNPC>(), 60, false);
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		if (((ModProjectile)this).Projectile.localAI[0] >= 3f)
		{
			int num234 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + new Vector2(3f) - ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, ((Entity)((ModProjectile)this).Projectile).width - 8, ((Entity)((ModProjectile)this).Projectile).height - 8, 205, 0f, 0f, 100, default(Color), 1f);
			Dust obj = Main.dust[num234];
			obj.scale *= 1.4f + (float)Main.rand.Next(10) * 0.1f;
			Dust obj2 = Main.dust[num234];
			obj2.velocity *= 0.2f;
			Main.dust[num234].noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<IllumiteBoom>(), (int)((double)((ModProjectile)this).Projectile.damage * 0.75), 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 2)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
