using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles;

public class CoralCrossbowPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.arrow = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		forwardRotation = true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		Color[] dustColor = (Color[])(object)new Color[3]
		{
			new Color(255, 183, 220),
			new Color(105, 255, 164),
			new Color(111, 251, 255)
		};
		for (int i = 0; i < 5; i++)
		{
			Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<CoralDust>(), ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.75f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.75f, 0, Utils.Next<Color>(Main.rand, dustColor), 1f);
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			float numberProjectiles = 3f;
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
			int type = ModContent.ProjectileType<CoralCrossbowPro2>();
			float centerAngle = (float)Math.PI / 4f;
			float sweepAngle = (0f - centerAngle) * 2f / (numberProjectiles - 1f);
			for (int j = 0; (float)j < numberProjectiles; j++)
			{
				Vector2 velocity = Utils.RotatedBy(new Vector2(0f, 6f), (double)(sweepAngle + centerAngle * (float)j), default(Vector2));
				Projectile.NewProjectile(source, position, velocity, type, (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)((Entity)target).whoAmI, (float)Main.rand.Next(0, 3), 0f);
			}
		}
	}

	public override void AI()
	{
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.075f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		Color[] dustColor = (Color[])(object)new Color[3]
		{
			new Color(255, 183, 220),
			new Color(105, 255, 164),
			new Color(111, 251, 255)
		};
		for (int i = 0; i < 5; i++)
		{
			Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<CoralDust>(), ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.75f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.75f, 0, Utils.Next<Color>(Main.rand, dustColor), 1f);
		}
		return true;
	}
}
