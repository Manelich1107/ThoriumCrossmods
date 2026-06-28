using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class CelestialSetPro : ThoriumProjectile
{
	public int shift;

	public int buffTimer;

	public float ShiftTimer
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = (value ? 1f : 0f);
		}
	}

	public bool InRange(Vector2 position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Entity)((ModProjectile)this).Projectile).DistanceSQ(position) < (float)(((Entity)((ModProjectile)this).Projectile).width / 2 * (((Entity)((ModProjectile)this).Projectile).width / 2));
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 408;
		((Entity)((ModProjectile)this).Projectile).height = 408;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3600;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<HolyGlare>(), 300, false);
		for (int i = 0; i < 15; i++)
		{
			int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 57, 0f, 0f, 255, default(Color), 1.5f);
			Main.dust[num6].noGravity = true;
			Dust obj = Main.dust[num6];
			obj.velocity *= 0.75f;
			int num7 = Main.rand.Next(-50, 51);
			int num8 = Main.rand.Next(-50, 51);
			Main.dust[num6].position.X += num7;
			Main.dust[num6].position.Y += num8;
			Main.dust[num6].velocity.X = (0f - (float)num7) * 0.08f;
			Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.08f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, ((ModProjectile)this).Projectile.GetAlpha(lightColor) * 0.4f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f + ShiftTimer, (SpriteEffects)0, 0f);
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0.75f;
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (!Spawned)
		{
			Spawned = true;
			SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!((Entity)player).active || player.dead || !player.GetThoriumPlayer().setCelestial)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (player.TryGetMousePosition(out var mousePosition))
		{
			((Entity)((ModProjectile)this).Projectile).Center = mousePosition;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.025f;
		if (shift == 0)
		{
			ShiftTimer += 0.0025f;
			if ((double)ShiftTimer >= 0.1)
			{
				shift = 1;
			}
		}
		else if (shift == 1)
		{
			ShiftTimer -= 0.0025f;
			if (ShiftTimer <= 0f)
			{
				shift = 0;
			}
		}
		int buffTime = 90;
		buffTimer++;
		if (buffTimer <= buffTime / 3)
		{
			return;
		}
		buffTimer = 0;
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && target != player && InRange(((Entity)target).Center))
			{
				target.AddBuff(ModContent.BuffType<CelestialSetAllyBuff>(), buffTime, true, false);
			}
		}
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (!InRange(((Entity)target).Center))
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 20; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
