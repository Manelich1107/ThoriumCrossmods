using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class FungalCanePro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 42;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void AI()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).velocity.Y = 5f;
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPC(300f, absoluteDistance: false);
		if (npc == null)
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 120f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			float shootDirection1 = 0f;
			float shootDirection2 = 0f;
			int shootPosX = (int)((Entity)((ModProjectile)this).Projectile).Center.X;
			int shootPosY = (int)((Entity)((ModProjectile)this).Projectile).Center.Y - 20;
			int direction = ((((Entity)npc).position.X < (float)shootPosX) ? 1 : (-1));
			float increase = ((((Entity)npc).position.Y < (float)shootPosY) ? (-2f) : 0f);
			if (direction > 0)
			{
				shootDirection1 = -3f;
				shootDirection2 = 0.5f;
			}
			else
			{
				shootDirection1 = 0.5f;
				shootDirection2 = 3f;
			}
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			int type = ModContent.ProjectileType<FungalCanePro2>();
			for (int k = 0; k < 5; k++)
			{
				float playSound = ((k == 0) ? 1f : 0f);
				Projectile.NewProjectile(source, (float)shootPosX, (float)shootPosY, Utils.NextFloat(Main.rand, shootDirection1, shootDirection2), Utils.NextFloat(Main.rand, -4f + increase, -2f + increase), type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, playSound, 0f, 0f);
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 41, 0f, 0f, 150, default(Color), 2f);
			Main.dust[DustID].noGravity = true;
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

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 8)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
