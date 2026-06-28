using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class PrehistoricAmberStaffPterosProShoot : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.MinionShot[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.scale = 0.8f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item171, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.localAI[0] = 1f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 2f), ((Entity)((ModProjectile)this).Projectile).width + 2, ((Entity)((ModProjectile)this).Projectile).height + 2, 7, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 0.8f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
