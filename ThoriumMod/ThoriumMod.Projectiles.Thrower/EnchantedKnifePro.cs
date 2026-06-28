using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class EnchantedKnifePro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.aiStyle = 27;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 5;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[1] >= 10f)
		{
			return new Color(255, 255, 255, ((ModProjectile)this).Projectile.alpha);
		}
		int num = (int)(((ModProjectile)this).Projectile.localAI[1] / 10f * 255f);
		return new Color(num, num, num, num);
	}

	public override bool PreAI()
	{
		((ModProjectile)this).Projectile.ai[1] = 1f;
		return ((ModProjectile)this).PreAI();
	}

	public override void AI()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[1] > 4f)
		{
			int dustType = Main.rand.Next(3);
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position - ((Entity)((ModProjectile)this).Projectile).velocity * 2f + new Vector2(2f), 8, 8, dustType switch
			{
				0 => 15, 
				1 => 57, 
				_ => 58, 
			}, 0f, 0f, 100, default(Color), 1.25f);
			obj.velocity *= 0.1f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.08f;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity, 0.12f, 0.2f, 0.4f);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int i = 4; i < 19; i++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).oldVelocity * (20f / (float)i);
			int dustType = Main.rand.Next(3);
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position - offset, 8, 8, dustType switch
			{
				0 => 15, 
				1 => 57, 
				_ => 58, 
			}, ((Entity)((ModProjectile)this).Projectile).oldVelocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).oldVelocity.Y * 0.2f, 100, default(Color), 1.8f);
			obj.velocity *= 1.5f;
			obj.noGravity = true;
		}
	}
}
