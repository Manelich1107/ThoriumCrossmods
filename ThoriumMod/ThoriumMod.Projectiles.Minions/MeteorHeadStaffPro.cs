using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class MeteorHeadStaffPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 1800;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust2 = Dust.NewDust(((Entity)target).Center, 10, 10, 174, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 100, default(Color), 1.25f);
			Main.dust[dust2].noGravity = true;
		}
	}

	public override void AI()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (Utils.NextBool(Main.rand, 3))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 6, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 200, default(Color), 2f);
			Main.dust[DustID].noGravity = true;
		}
		if (player.dead)
		{
			modPlayer.minionMeteorHeadStaff = false;
		}
		if (modPlayer.minionMeteorHeadStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		((ModProjectile)this).Projectile.FixProjectileOverlap(1f, 0.05f);
		float num533 = ((Entity)((ModProjectile)this).Projectile).position.X;
		float num534 = ((Entity)((ModProjectile)this).Projectile).position.Y;
		float num535 = 800f;
		int num536 = 800;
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
				num536 = 800;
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
			float num548 = 6f;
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

	public override bool MinionContactDamage()
	{
		return true;
	}
}
