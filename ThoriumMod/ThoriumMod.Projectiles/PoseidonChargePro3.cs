using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class PoseidonChargePro3 : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 44;
		((Entity)((ModProjectile)this).Projectile).height = 44;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 80;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 90;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.scale = (float)(0.10000000149011612 + 0.01 * (double)((ModProjectile)this).Projectile.timeLeft);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item54, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 8; k++)
		{
			int DustID = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center - new Vector2(5f, 5f), 10, 10, 176, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
