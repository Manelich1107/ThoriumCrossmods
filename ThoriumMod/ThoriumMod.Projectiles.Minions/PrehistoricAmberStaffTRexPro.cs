using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class PrehistoricAmberStaffTRexPro : ModProjectile
{
	public const int stuckTimerMax = 180;

	public int stuckTimer;

	public bool justSummoned = true;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 15;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(394);
		((Entity)((ModProjectile)this).Projectile).width = 58;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = 67;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).AIType = 394;
	}

	public override void AI()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.localAI[0] >= 800f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1440000f)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).position.X;
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).position.Y;
		}
		if (player.dead)
		{
			modPlayer.minionPrehistoricAmberStaff = false;
		}
		if (modPlayer.minionPrehistoricAmberStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		else if (!justSummoned && ((ModProjectile)this).Projectile.timeLeft <= 2)
		{
			((ModProjectile)this).AIType = -1;
		}
		justSummoned = false;
		Vector2 idleLocation = ((Entity)player).Center;
		idleLocation.X -= (30 + ((Entity)player).width / 2) * ((Entity)player).direction;
		idleLocation.X -= ((ModProjectile)this).Projectile.minionPos * 40 * ((Entity)player).direction;
		if (((ModProjectile)this).Projectile.HandleStuck(idleLocation.X, ref stuckTimer, 180))
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override bool MinionContactDamage()
	{
		return true;
	}
}
