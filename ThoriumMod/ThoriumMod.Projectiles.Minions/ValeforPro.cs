using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class ValeforPro : ThoriumProjectile
{
	public bool followCursor = true;

	public float imageFloat;

	public float imageFade = 0.75f;

	public const int AttackSpeed = 90;

	public const int SpawnInSequenceDuration = 20;

	public int PlayerDir => Utils.ToDirectionInt((int)((ModProjectile)this).Projectile.ai[0] > 0);

	public int AttackTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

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

	public int SpawnTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	public bool SpawningIn => SpawnTimer < 20;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 102;
		((Entity)((ModProjectile)this).Projectile).height = 108;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		fadeOutTime = 30;
		fadeOutSpeed = 8;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (SpawningIn)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * imageFade;
			float scaleOffset = imageFloat;
			ProjectileExtras.DrawLikeVanilla(projectile, color, null, default(Vector2), null, default(Vector2), 0f, scaleOffset);
		}
	}

	public override void AI()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -PlayerDir);
		SpawnTimer++;
		if (!Spawned)
		{
			Spawned = true;
			for (int k = 0; k < 25; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 16, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 175, default(Color), 1.75f);
				Main.dust[dust].noGravity = true;
			}
			for (int i = 0; i < 15; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 205, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1.5f);
				Main.dust[dust2].noGravity = true;
			}
		}
		if (SpawningIn)
		{
			imageFloat += 0.035f;
			imageFade -= 0.025f;
		}
		if (SpawningIn)
		{
			return;
		}
		for (int j = 0; j < 2; j++)
		{
			int num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 8f) - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 16, (float)(-((ModProjectile)this).Projectile.spriteDirection) * 27.5f, 0f, 175, default(Color), 2.25f);
			Dust obj = Main.dust[num234];
			obj.velocity *= 0.999f;
			Main.dust[num234].noGravity = true;
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (target.CanBeChasedBy((object)null, false) && target.CanBeMoved() && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 90000f && ((Entity)target).position.Y - 100f < ((Entity)((ModProjectile)this).Projectile).position.Y && ((Entity)target).position.Y + 100f > ((Entity)((ModProjectile)this).Projectile).position.Y)
			{
				if (((Entity)target).position.X > ((Entity)((ModProjectile)this).Projectile).position.X && ((ModProjectile)this).Projectile.spriteDirection == -1)
				{
					((Entity)target).velocity.X += 0.075f;
				}
				if (((Entity)target).position.X < ((Entity)((ModProjectile)this).Projectile).position.X && ((ModProjectile)this).Projectile.spriteDirection == 1)
				{
					((Entity)target).velocity.X -= 0.075f;
				}
			}
		}
		AttackTimer++;
		if (AttackTimer < 90)
		{
			return;
		}
		AttackTimer = 0;
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		int index = -1;
		for (int l = 0; l < Main.maxNPCs; l++)
		{
			NPC npc = Main.npc[l];
			if (((Entity)npc).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X && ((ModProjectile)this).Projectile.spriteDirection == -1)
			{
				if (npc.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < 202500f)
				{
					index = l;
				}
			}
			else if (((Entity)npc).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X && ((ModProjectile)this).Projectile.spriteDirection == 1 && npc.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < 202500f)
			{
				index = l;
			}
		}
		if (index == -1)
		{
			return;
		}
		NPC npc2 = Main.npc[index];
		if (Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc2).position, ((Entity)npc2).width, ((Entity)npc2).height))
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			if (((ModProjectile)this).Projectile.spriteDirection == -1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + 40f, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, 0f, ModContent.ProjectileType<ValeforPro2>(), ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, 1f, 0f, 0f);
			}
			else
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X - 44f, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, 0f, ModContent.ProjectileType<ValeforPro2>(), ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		return false;
	}

	public override void PostAI()
	{
		if (!SpawningIn)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			int slow = ((((ModProjectile)this).Projectile.timeLeft <= 30) ? 3 : 0);
			if (((ModProjectile)this).Projectile.frameCounter > 4 + slow)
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
}
