using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class HiredDemon : HiredShooter
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.netImportant = true;
		((Entity)((ModProjectile)this).Projectile).width = 86;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 0f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18000;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		inertia = 25f;
		shoot = ModContent.ProjectileType<HiredDemonBurst>();
		shootSpeed = 10f;
	}

	public override void CheckActive()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.hiredPet = false;
		}
		if (modPlayer.hiredPet)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void SelectFrame()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter >= 8)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = (((ModProjectile)this).Projectile.frame + 1) % 5;
		}
	}

	public override void CreateDust()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (Utils.NextBool(Main.rand, 5))
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height / 2, 65, 0f, 0f, 0, default(Color), 0.4f);
				Main.dust[dust].velocity.Y -= 1.2f;
			}
		}
		else if (Utils.NextBool(Main.rand, 3))
		{
			Vector2 dustVel = ((Entity)((ModProjectile)this).Projectile).velocity;
			if (dustVel != Vector2.Zero)
			{
				((Vector2)(ref dustVel)).Normalize();
			}
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 65, 0f, 0f, 0, default(Color), 0.4f);
			Dust obj = Main.dust[dust2];
			obj.velocity -= 1.2f * dustVel;
		}
	}
}
