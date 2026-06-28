using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class ButterflyStaffPro : ModProjectile
{
	public const int Count = 11;

	public int butterflyType;

	public bool decide;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 33;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
		Sets.SummonTagDamageMultiplier[((ModProjectile)this).Projectile.type] = 0.25f;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.scale = 1.1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18000;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.minionSlots = 0.33f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
	}

	public override void AI()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!decide)
		{
			butterflyType = (int)((ModProjectile)this).Projectile.ai[0];
			((ModProjectile)this).Projectile.frame = 3 + 3 * butterflyType;
			decide = true;
		}
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.minionButterflyStaff = false;
		}
		if (modPlayer.minionButterflyStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		((ModProjectile)this).Projectile.FixProjectileOverlap(1f, 0.05f);
		float num533 = ((Entity)((ModProjectile)this).Projectile).position.X;
		float num534 = ((Entity)((ModProjectile)this).Projectile).position.Y;
		float num535 = 700f;
		int num536 = 700;
		bool lookForTarget = true;
		bool flag19 = false;
		if (Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.Y) > (float)num536)
		{
			lookForTarget = false;
		}
		if (lookForTarget)
		{
			NPC ownerMinionAttackTargetNPC2 = ((ModProjectile)this).Projectile.OwnerMinionAttackTargetNPC;
			if (ownerMinionAttackTargetNPC2 != null && ownerMinionAttackTargetNPC2.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
			{
				float num537 = ((Entity)ownerMinionAttackTargetNPC2).position.X + (float)(((Entity)ownerMinionAttackTargetNPC2).width / 2);
				float num538 = ((Entity)ownerMinionAttackTargetNPC2).position.Y + (float)(((Entity)ownerMinionAttackTargetNPC2).height / 2);
				float num539 = Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - num537) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - num538);
				if (num539 < num535 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)ownerMinionAttackTargetNPC2).Center, 1, 1))
				{
					num535 = num539;
					num533 = num537;
					num534 = num538;
					flag19 = true;
				}
				num536 = 1500;
			}
			else
			{
				num536 = 700;
			}
			if (!flag19)
			{
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					if (Main.npc[i].CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
					{
						float num541 = ((Entity)Main.npc[i]).position.X + (float)(((Entity)Main.npc[i]).width / 2);
						float num542 = ((Entity)Main.npc[i]).position.Y + (float)(((Entity)Main.npc[i]).height / 2);
						float num543 = Math.Abs(((Entity)player).Center.X - num541) + Math.Abs(((Entity)player).Center.Y - num542);
						if (num543 < num535 && Collision.CanHit(((Entity)player).Center, 1, 1, ((Entity)Main.npc[i]).Center, 1, 1))
						{
							num535 = num543;
							num533 = num541;
							num534 = num542;
							flag19 = true;
						}
					}
				}
			}
		}
		if (!flag19)
		{
			float num544 = ((!lookForTarget) ? 12f : 8f);
			float num545 = ((Entity)player).Center.X - ((Entity)((ModProjectile)this).Projectile).Center.X;
			float num546 = ((Entity)player).Center.Y - ((Entity)((ModProjectile)this).Projectile).Center.Y - 60f;
			float num547 = (float)Math.Sqrt(num545 * num545 + num546 * num546);
			if (Collision.CanHit(((Entity)player).Center, 1, 1, new Vector2(num533, num534), 1, 1) || ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > (float)(num536 * num536))
			{
				lookForTarget = true;
			}
			if (num547 > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
				((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			}
			if (num547 > 70f)
			{
				num547 = num544 / num547;
				num545 *= num547;
				num546 *= num547;
				((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num545) / 21f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num546) / 21f;
			}
			else
			{
				if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = -0.15f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -0.05f;
				}
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.01f;
			}
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
			if ((double)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2)
			{
				((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
			}
		}
		else
		{
			float num548 = 8f;
			Vector2 vector42 = default(Vector2);
			((Vector2)(ref vector42))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num549 = num533 - vector42.X;
			float num550 = num534 - vector42.Y;
			float num551 = (float)Math.Sqrt(num549 * num549 + num550 * num550);
			if (num551 < 100f)
			{
				num548 = 10f;
			}
			num551 = num548 / num551;
			num549 *= num551;
			num550 *= num551;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 14f + num549) / 15f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 14f + num550) / 15f;
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
			if ((double)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2)
			{
				((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
			}
		}
		((ModProjectile)this).Projectile.friendly = flag19;
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 3 + 3 * butterflyType)
		{
			((ModProjectile)this).Projectile.frame = 3 * butterflyType;
		}
	}

	public override bool MinionContactDamage()
	{
		return true;
	}
}
