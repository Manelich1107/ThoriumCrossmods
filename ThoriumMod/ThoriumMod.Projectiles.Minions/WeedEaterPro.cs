using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class WeedEaterPro : ModProjectile
{
	public bool aggro;

	public bool charging;

	public bool attacking;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 17;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 56;
		((Entity)((ModProjectile)this).Projectile).height = 54;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).DrawOffsetX = -10;
	}

	public override void AI()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 1f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 16f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 16f;
		}
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPC(750f, absoluteDistance: false);
		if (npc != null)
		{
			aggro = true;
			((ModProjectile)this).Projectile.ai[1] += 1f;
			((ModProjectile)this).Projectile.spriteDirection = ((((Entity)npc).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X) ? 1 : (-1));
			if (((ModProjectile)this).Projectile.ai[1] >= 30f)
			{
				charging = true;
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 70f)
			{
				charging = false;
				attacking = true;
				if (((ModProjectile)this).Projectile.ai[1] == 80f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
					Vector2 enemyVec = ((Entity)npc).Center;
					enemyVec.Y += 4f;
					Vector2 vector = enemyVec - ((Entity)((ModProjectile)this).Projectile).Center;
					float speed = 9f;
					float mag = ((Vector2)(ref vector)).Length();
					if (mag > speed)
					{
						mag = speed / mag;
						vector *= mag;
					}
					int offSet = ((((ModProjectile)this).Projectile.spriteDirection == 1) ? 10 : (-10));
					Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X + (float)offSet, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f, vector.X, vector.Y, ModContent.ProjectileType<WeedEaterPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
			}
			if (((ModProjectile)this).Projectile.ai[1] > 90f)
			{
				charging = false;
				attacking = false;
				((ModProjectile)this).Projectile.ai[1] = -30f;
			}
		}
		else
		{
			aggro = false;
			charging = false;
			attacking = false;
			((ModProjectile)this).Projectile.ai[1] = -30f;
		}
		if (attacking)
		{
			if (((ModProjectile)this).Projectile.frame < 13)
			{
				((ModProjectile)this).Projectile.frame = 13;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				if (((ModProjectile)this).Projectile.frame >= 16)
				{
					((ModProjectile)this).Projectile.frame = 16;
				}
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			return;
		}
		if (charging)
		{
			if (((ModProjectile)this).Projectile.frame < 8)
			{
				((ModProjectile)this).Projectile.frame = 8;
			}
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 4)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.frame++;
				if (((ModProjectile)this).Projectile.frame > 12)
				{
					((ModProjectile)this).Projectile.frame = 11;
				}
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			return;
		}
		if (((ModProjectile)this).Projectile.frame >= 8)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		Projectile projectile5 = ((ModProjectile)this).Projectile;
		projectile5.frameCounter++;
		int timer = (aggro ? 6 : 10);
		if (((ModProjectile)this).Projectile.frameCounter > timer)
		{
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			projectile6.frame++;
			if (((ModProjectile)this).Projectile.frame > 7)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			for (int k = 0; k < 5; k++)
			{
				Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 39, 0f, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 5; i++)
			{
				Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, -2.5f, 0, default(Color), 1f);
			}
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int j = 0; j < 5; j++)
			{
				Gore.NewGore(source, ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0f, ((ModType)this).Mod.Find<ModGore>("CorpseBloomGore2").Type, 1f);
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
}
