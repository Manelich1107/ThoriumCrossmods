using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class ShadowClonePro : ThoriumProjectile
{
	public bool shift;

	public float AttackTimerMax = 10f;

	public const float AnimationTimerMax = 12f;

	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = (value ? 1f : 0f);
		}
	}

	public float AttackTimer
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public float AnimationTimer
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 50;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 75;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		fadeOutTime = 25;
		fadeOutSpeed = 5;
	}

	public override void AI()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		if (!Spawned)
		{
			Spawned = true;
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			((Entity)((ModProjectile)this).Projectile).direction = (((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction);
			SoundEngine.PlaySound(ref SoundID.Item66, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 15; k++)
			{
				int dust = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 36, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 150, default(Color), 1.15f);
				Main.dust[dust].noGravity = true;
			}
			for (int i = 0; i < 25; i++)
			{
				int dust2 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 54, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 125, default(Color), 1.35f);
				Main.dust[dust2].noGravity = true;
			}
		}
		int index = -1;
		float maxDistSQ = 160000f;
		for (int j = 0; j < Main.maxNPCs; j++)
		{
			NPC npc = Main.npc[j];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
				if (distSQ < maxDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
				{
					maxDistSQ = distSQ;
					index = j;
				}
			}
		}
		if (AnimationTimer > 0f)
		{
			AnimationTimer--;
		}
		if (index != -1)
		{
			AttackTimer++;
			if (AttackTimer > AttackTimerMax)
			{
				NPC npc2 = Main.npc[index];
				AnimationTimer = 12f;
				AttackTimer = 0f;
				((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)npc2).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X);
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
					Vector2 vector = ((Entity)npc2).Center - ((Entity)((ModProjectile)this).Projectile).Center;
					float speed = 10f;
					float mag = ((Vector2)(ref vector)).Length();
					if (mag > speed)
					{
						mag = speed / mag;
						vector *= mag;
					}
					vector += ((Entity)npc2).velocity * 0.5f;
					Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector * 1.15f, ModContent.ProjectileType<ShadowClonePro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft >= fadeOutTime)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += ((!shift) ? 2 : (-2));
			if (((ModProjectile)this).Projectile.alpha > 125 && !shift)
			{
				shift = true;
			}
			if (((ModProjectile)this).Projectile.alpha <= 50)
			{
				shift = false;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 54, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 125, default(Color), 1.35f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void PostAI()
	{
		if (AnimationTimer > 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter >= 3)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 4;
		}
	}
}
