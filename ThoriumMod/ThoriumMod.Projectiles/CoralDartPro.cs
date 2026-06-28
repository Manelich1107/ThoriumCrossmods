using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class CoralDartPro : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		forwardRotation = true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 147, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 150, default(Color), 1.35f).noGravity = true;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			float numberProjectiles = 4f;
			float rotation = MathHelper.ToRadians(8f);
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
			int type = ModContent.ProjectileType<CoralDartPro2>();
			for (int i = 0; (float)i < numberProjectiles; i++)
			{
				Vector2 perturbedSpeed = Utils.RotatedBy(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y), (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 0.2f;
				Projectile.NewProjectile(source, position, perturbedSpeed * 1.5f, type, (int)((float)((ModProjectile)this).Projectile.damage * 0.33f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)((Entity)target).whoAmI, (float)Main.rand.Next(0, 3), 0f);
			}
		}
	}

	public override void AI()
	{
		if (((ModProjectile)this).Projectile.timeLeft < 570)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.1f;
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
