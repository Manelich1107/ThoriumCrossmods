using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class PopcornPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = 14;
		((ModProjectile)this).Projectile.scale = 0.75f;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 900;
		((ModProjectile)this).Projectile.netImportant = true;
		fadeInSpeed = 15;
		fadeOutTime = 20;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[1];
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			return;
		}
		((ModProjectile)this).Projectile.ThoriumHeal(1, 30f, onHealEffects: false, bonusHealing: false, delegate(Player player, Player target, ref int healAmount, ref int selfHealAmount)
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			target.GetThoriumPlayer().SetLifeRecoveryEffect(LifeRecoveryEffectType.Generic, 300, request: true);
			for (int i = 0; i < 8; i++)
			{
				int num = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 79, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 175, default(Color), 1.25f);
				Main.dust[num].noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item2, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}, null, -1, ignoreHealer: false);
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width -= 8;
		height -= 8;
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
