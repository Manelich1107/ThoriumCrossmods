using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class EctambourinePro : TambourinePro
{
	public override string Texture => "RagnarokMod/Items/BardItems/Percussion/Ectambourine";

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).AIType = 52;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 10;
	}

	public override void AI()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[0] += 1f;
		float returnTime = 30f;
		float maxDistance = 800f;
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		float distToOwner = Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)owner).Center);
		for (int i = 0; i < 3; i++)
		{
			Dust dust = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 200, Color.White, 2f);
			dust.velocity *= 0.2f;
			dust.noGravity = true;
		}
		if (((ModProjectile)this).Projectile.ai[0] > returnTime || distToOwner > maxDistance)
		{
			Vector2 direction = ((Entity)owner).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			((Vector2)(ref direction)).Normalize();
			Vector2 targetVelocity = direction * 32f;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).velocity, targetVelocity, 0.1f);
			if (distToOwner < 50f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.4f;
	}
}
