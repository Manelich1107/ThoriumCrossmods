using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class TabooWandPro2 : ModProjectile
{
	private int deathTimer = 600;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 15;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionShot[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(394);
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = 67;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.minionSlots = 0f;
		((ModProjectile)this).AIType = 394;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		((ModProjectile)this).DrawOriginOffsetY = -6;
	}

	public override void AI()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		deathTimer--;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && deathTimer <= 0)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.localAI[0] >= 800f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 360000f)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).position.X;
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).position.Y;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			Gore.NewGore(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).velocity, ((ModType)this).Mod.Find<ModGore>("SkullGoreDD").Type, 1f);
			for (int k = 0; k < 10; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 1, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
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
