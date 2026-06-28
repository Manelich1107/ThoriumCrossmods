using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class DraconicMagmaStaffPro : MinionShooter
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = (int)viewDist + 16;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.netImportant = true;
		((Entity)((ModProjectile)this).Projectile).width = 54;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18000;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		shootSpeed = 10f;
		shootCooldown = 40;
		shootProjectile = ModContent.ProjectileType<DraconicMagmaStaffProShot>();
		viewDist = 500f;
	}

	public override void CheckActive()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.minionDraconicMagmaStaff = false;
		}
		if (modPlayer.minionDraconicMagmaStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void SelectFrame()
	{
		if (((ModProjectile)this).Projectile.ai[1] > (float)(shootCooldown - 19) && ((ModProjectile)this).Projectile.ai[1] < (float)shootCooldown && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 6)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 3)
			{
				((ModProjectile)this).Projectile.frame = 3;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override void CreateDust()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (Utils.NextBool(Main.rand, 5))
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height / 2, 6, 0f, 0f, 0, default(Color), 0.8f);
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
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 6, 0f, 0f, 0, default(Color), 0.8f);
			Dust obj = Main.dust[dust2];
			obj.velocity -= 1.2f * dustVel;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain", (Color color) => color * 0.75f);
		return true;
	}
}
