using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class ViscountCanePro : ModProjectile
{
	public int circleX = 7;

	public bool circleXShift;

	public int circleY = -7;

	public bool circleYShift;

	public int bloodStorage;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.scale = 1.25f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18000;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 2f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Eyes", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = Color.White * 0.35f * ((ModProjectile)this).Projectile.Opacity;
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0), 0f);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (bloodStorage < 10 && target.IsHostile())
		{
			bloodStorage++;
		}
	}

	public override void AI()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.minionViscountCane = false;
		}
		if (modPlayer.minionViscountCane)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		((ModProjectile)this).DrawOffsetX = -20 + ((Entity)((ModProjectile)this).Projectile).width / 2;
		((ModProjectile)this).DrawOffsetX = ((ModProjectile)this).DrawOffsetX + ((ModProjectile)this).Projectile.spriteDirection * 6;
		((ModProjectile)this).Projectile.FixProjectileOverlap(1f, 0.05f);
		float num533 = ((Entity)((ModProjectile)this).Projectile).position.X;
		float num534 = ((Entity)((ModProjectile)this).Projectile).position.Y;
		float num535 = 900f;
		int num536 = 900;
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
				num536 = 900;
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
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) < 5625f && bloodStorage > 0)
			{
				for (int j = 0; j < 20; j++)
				{
					int num544 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 5, 0f, 0f, 75, default(Color), 1.25f);
					Main.dust[num544].noGravity = true;
					Dust obj = Main.dust[num544];
					obj.velocity *= 0.75f;
					int num545 = Main.rand.Next(-50, 51);
					int num546 = Main.rand.Next(-50, 51);
					Main.dust[num544].position.X += num545;
					Main.dust[num544].position.Y += num546;
					Main.dust[num544].velocity.X = (0f - (float)num545) * 0.075f;
					Main.dust[num544].velocity.Y = (0f - (float)num546) * 0.075f;
				}
				SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					player.HealLife(bloodStorage * 2);
				}
				bloodStorage = 0;
			}
			float num547 = ((!lookForTarget) ? 12f : 8f);
			float num548 = ((Entity)player).Center.X - ((Entity)((ModProjectile)this).Projectile).Center.X;
			float num549 = ((Entity)player).Center.Y - ((Entity)((ModProjectile)this).Projectile).Center.Y - 60f;
			float num550 = (float)Math.Sqrt(num548 * num548 + num549 * num549);
			if (num550 > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
				((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			}
			if (num550 > 70f)
			{
				num550 = num547 / num550;
				num548 *= num550;
				num549 *= num550;
				((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num548) / 21f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num549) / 21f;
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
			float num551 = 7.5f;
			Vector2 vector42 = default(Vector2);
			((Vector2)(ref vector42))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num552 = num533 - vector42.X + (float)circleX;
			float num553 = num534 - vector42.Y + (float)circleY;
			float num554 = (float)Math.Sqrt(num552 * num552 + num553 * num553);
			if (num554 < 100f)
			{
				num551 = 10f;
			}
			num554 = num551 / num554;
			num552 *= num554;
			num553 *= num554;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 14f + num552) / 15f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 14f + num553) / 15f;
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
			circleX += ((!circleXShift) ? 1 : (-1));
			if (circleX >= 14)
			{
				circleXShift = true;
			}
			if (circleX <= -14)
			{
				circleXShift = false;
			}
			circleY += ((!circleYShift) ? 1 : (-1));
			if (circleY >= 14)
			{
				circleYShift = true;
			}
			if (circleY <= -14)
			{
				circleYShift = false;
			}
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
		if (((ModProjectile)this).Projectile.frameCounter > 5)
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

	public override bool MinionContactDamage()
	{
		return true;
	}
}
