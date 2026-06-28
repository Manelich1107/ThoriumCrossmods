using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class PhaseDartPro : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 180;
		forwardRotation = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * (0.25f + ((ModProjectile)this).Projectile.ai[0]);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage += ((ModProjectile)this).Projectile.ai[0];
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] > 0.65f)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 113, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 150, default(Color), 1.35f).noGravity = true;
			}
		}
	}

	public override void AI()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] < 1f)
		{
			((ModProjectile)this).Projectile.ai[0] += 0.02f;
			if (((ModProjectile)this).Projectile.ai[0] >= 0.75f)
			{
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 113, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 150, default(Color), 1f).noGravity = true;
				}
				((ModProjectile)this).Projectile.ai[0] = 0.75f;
				((ModProjectile)this).Projectile.ai[1] = 1f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.ai[0] -= 0.025f;
			if (((ModProjectile)this).Projectile.ai[0] <= -0.25f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		Collision.HitTiles(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height);
		return true;
	}
}
