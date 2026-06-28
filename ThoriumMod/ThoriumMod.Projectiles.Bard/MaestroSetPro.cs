using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class MaestroSetPro : BardProjectile
{
	public int AttackPeriod = 60;

	public int ShootProj;

	public float ShootSpeed = 1f;

	public float KnockBack = 1f;

	public bool hoverDown = true;

	public int hoverAmount;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 84;
		((Entity)((ModProjectile)this).Projectile).height = 42;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 1200;
		fadeOutTime = 30;
		fadeOutSpeed = 5;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * 0.75f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.frame = 0;
			AttackPeriod = 45;
			ShootProj = ModContent.ProjectileType<MaestroSetPro1>();
			ShootSpeed = 5f;
			KnockBack = 6f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.frame = 1;
			AttackPeriod = 30;
			ShootProj = ModContent.ProjectileType<MaestroSetPro2>();
			ShootSpeed = 10f;
			KnockBack = 4f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			((ModProjectile)this).Projectile.frame = 2;
			AttackPeriod = 60;
			ShootProj = ModContent.ProjectileType<MaestroSetPro3>();
			ShootSpeed = 10f;
			KnockBack = 8f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			((ModProjectile)this).Projectile.frame = 3;
			AttackPeriod = 10;
			ShootProj = ModContent.ProjectileType<MaestroSetPro4>();
			ShootSpeed = 12f;
			KnockBack = 2f;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			if (Main.netMode != 2)
			{
				Gore.NewGore(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(5f, 0f), new Vector2((float)Main.rand.Next(-3, 4), -3f), ((ModType)this).Mod.Find<ModGore>("NoteEffect").Type, 1f);
			}
			((ModProjectile)this).Projectile.ai[1] = -60f;
		}
		((ModProjectile)this).Projectile.ai[2] += 1f;
		if (((ModProjectile)this).Projectile.ai[2] >= (float)AttackPeriod)
		{
			((ModProjectile)this).Projectile.ai[2] = 0f;
			if (Main.netMode != 2)
			{
				Gore.NewGore(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(5f, 0f), new Vector2((float)Main.rand.Next(-3, 4), -3f), ((ModType)this).Mod.Find<ModGore>("NoteEffect").Type, 1f);
			}
			float maxDistSQ = 250000f;
			int index = -1;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.CanBeChasedBy((object)null, false))
				{
					float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
					if (distSQ < maxDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
					{
						maxDistSQ = distSQ;
						index = i;
					}
				}
			}
			if (index != -1)
			{
				NPC npc2 = Main.npc[index];
				((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)npc2).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X);
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ShootProj > 0)
				{
					IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
					Vector2 vector = ((Entity)npc2).Center - ((Entity)((ModProjectile)this).Projectile).Center;
					float speed = ShootSpeed;
					float mag = ((Vector2)(ref vector)).Length();
					if (mag > speed)
					{
						mag = speed / mag;
						vector *= mag;
					}
					Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector, ShootProj, ((ModProjectile)this).Projectile.damage, KnockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
			}
		}
		if (hoverDown)
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y += 1f;
			}
			if ((float)hoverAmount > 90f + ((ModProjectile)this).Projectile.ai[2] * 15f)
			{
				hoverDown = false;
				hoverAmount = 0;
			}
		}
		else
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y -= 1f;
			}
			if ((float)hoverAmount > 90f + ((ModProjectile)this).Projectile.ai[2] * 15f)
			{
				hoverDown = true;
				hoverAmount = 0;
			}
		}
	}
}
