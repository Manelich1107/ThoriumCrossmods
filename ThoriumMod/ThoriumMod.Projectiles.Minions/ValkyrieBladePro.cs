using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class ValkyrieBladePro : ModProjectile
{
	public int counterSpinTimer;

	public bool counterSpin;

	public bool aggro;

	public float rotation;

	public float rotationAmount;

	public bool pulseShift;

	public float pulseAmount;

	public override void SetStaticDefaults()
	{
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
		Sets.SummonTagDamageMultiplier[((ModProjectile)this).Projectile.type] = 0.5f;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 76;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18000;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 2f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150);
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		Color color = new Color(255, 255, 255, 100) * 0.2f * ((ModProjectile)this).Projectile.Opacity;
		float scaleOffset = 0.1f + pulseAmount;
		ProjectileExtras.DrawLikeVanilla(projectile, color, null, default(Vector2), null, default(Vector2), 0f, scaleOffset);
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * (4f * pulseAmount) * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		Vector2 drawOrigin = Utils.Size(value) / 2f;
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 50) * 0.75f, rotation, drawOrigin, 1f, (SpriteEffects)0, 0f);
		return true;
	}

	public override void AI()
	{
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.minionValkyrieBlade = false;
		}
		if (modPlayer.minionValkyrieBlade)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		((ModProjectile)this).Projectile.spriteDirection = 1;
		((ModProjectile)this).Projectile.rotation = 0f;
		if (!aggro)
		{
			counterSpinTimer++;
			if (counterSpinTimer > 600)
			{
				counterSpin = !counterSpin;
				counterSpinTimer = 0;
			}
		}
		else
		{
			counterSpinTimer = 0;
		}
		if (counterSpin)
		{
			if (rotationAmount < 0.1228f)
			{
				rotationAmount += 0.01228f;
			}
			else
			{
				rotationAmount = 0.1228f;
			}
			rotation += rotationAmount * 0.25f;
			((ModProjectile)this).Projectile.friendly = false;
			if (aggro)
			{
				((ModProjectile)this).Projectile.friendly = true;
				rotation += rotationAmount;
			}
		}
		else
		{
			if (rotationAmount > -0.1228f)
			{
				rotationAmount -= 0.01228f;
			}
			else
			{
				rotationAmount = -0.1228f;
			}
			rotation += rotationAmount * 0.25f;
			((ModProjectile)this).Projectile.friendly = false;
			if (aggro)
			{
				((ModProjectile)this).Projectile.friendly = true;
				rotation += rotationAmount;
			}
		}
		if (!pulseShift)
		{
			pulseAmount += 0.0025f;
			if (pulseAmount >= 0.15f)
			{
				pulseShift = true;
			}
		}
		else if (pulseShift)
		{
			pulseAmount -= 0.0025f;
			if (pulseAmount <= 0f)
			{
				pulseShift = false;
			}
		}
		((ModProjectile)this).Projectile.FixProjectileOverlap(1f, 0.05f);
		float num533 = ((Entity)((ModProjectile)this).Projectile).position.X;
		float num534 = ((Entity)((ModProjectile)this).Projectile).position.Y;
		float num535 = 1000f;
		int num536 = 1000;
		bool lookForTarget = true;
		bool flag19 = false;
		int bufferX = 0;
		int bufferY = 0;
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
				bufferY = ((((Entity)ownerMinionAttackTargetNPC2).position.Y > ((Entity)((ModProjectile)this).Projectile).position.Y) ? 60 : (-60));
				bufferX = ((((Entity)ownerMinionAttackTargetNPC2).position.X > ((Entity)((ModProjectile)this).Projectile).position.X) ? 60 : (-60));
				if (num539 < num535 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)ownerMinionAttackTargetNPC2).Center, 1, 1))
				{
					num535 = num539 + (float)bufferX;
					num533 = num537 + (float)bufferY;
					num534 = num538;
					flag19 = true;
				}
				num536 = 1500;
			}
			else
			{
				num536 = 1000;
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
						bufferY = ((((Entity)Main.npc[i]).position.Y > ((Entity)((ModProjectile)this).Projectile).position.Y) ? 60 : (-60));
						bufferX = ((((Entity)Main.npc[i]).position.X > ((Entity)((ModProjectile)this).Projectile).position.X) ? 60 : (-60));
						if (num543 < num535 && Collision.CanHit(((Entity)player).Center, 1, 1, ((Entity)Main.npc[i]).Center, 1, 1))
						{
							num535 = num543 + (float)bufferX;
							num533 = num541 + (float)bufferY;
							num534 = num542;
							flag19 = true;
						}
					}
				}
			}
		}
		if (!flag19)
		{
			aggro = false;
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
			aggro = true;
			float num548 = 11f;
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
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		if (aggro)
		{
			((Rectangle)(ref hitbox)).Inflate(80, 80);
		}
		else
		{
			((Rectangle)(ref hitbox)).Inflate(1, 1);
		}
	}

	public override bool MinionContactDamage()
	{
		return true;
	}
}
