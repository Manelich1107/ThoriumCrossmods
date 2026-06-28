using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class RosySlimeStaffPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(266);
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = 26;
		((ModProjectile)this).Projectile.light = 0.1f;
		((ModProjectile)this).Projectile.scale = 1.1f;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).AIType = 266;
		((ModProjectile)this).DrawOffsetX = -22 + ((Entity)((ModProjectile)this).Projectile).width / 2;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 205, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 0.6f);
		}
	}

	public override void AI()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.minionRosySlimeStaff = false;
		}
		if (modPlayer.minionRosySlimeStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool MinionContactDamage()
	{
		return true;
	}
}
