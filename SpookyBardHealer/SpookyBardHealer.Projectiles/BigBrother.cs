using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Spooky.Content.NPCs.Boss.Orroboro;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class BigBrother : ModProjectile
{
	private float scaleMultiplier;

	private float startPoint;

	public override string GlowTexture => "Terraria/Images/Extra_89";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 3;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 94;
		((Entity)((ModProjectile)this).Projectile).height = 94;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.ArmorPenetration = 20;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c5: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[2] == -1f)
		{
			((ModProjectile)this).Projectile.frame = 0;
			((ModProjectile)this).Projectile.ai[2] = 1f;
		}
		if (((ModProjectile)this).Projectile.ai[2] == 1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			if (++projectile.frameCounter > 3)
			{
				if (((ModProjectile)this).Projectile.frame < Main.projFrames[((ModProjectile)this).Type] - 1)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					projectile2.frame++;
				}
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
		}
		if (startPoint == 0f)
		{
			startPoint = ((ModProjectile)this).Projectile.ai[1];
			if (((ModProjectile)this).Projectile.ai[0] != 3f)
			{
				SoundStyle val = ((((ModProjectile)this).Projectile.ai[0] == 2f) ? SoundID.Item4 : SoundID.DD2_MonkStaffSwing);
				SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			}
		}
		float swingTime = 0f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		scaleMultiplier = ((ModProjectile)this).Projectile.scale * player.GetAdjustedItemScale(player.HeldItem);
		if (((ModProjectile)this).Projectile.ai[0] == 4f)
		{
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[1];
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				Vector2 whereToGo = Main.MouseWorld;
				float maxRange = 800f;
				Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
				while (enumerator.MoveNext())
				{
					NPC npc = enumerator.Current;
					if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npc).Distance(player.MountedCenter) < 720f && ((Entity)npc).Distance(Main.MouseWorld) < maxRange)
					{
						maxRange = ((Entity)npc).Distance(Main.MouseWorld);
						whereToGo = ((Entity)npc).position - ((Entity)npc).oldPosition + ((Entity)npc).Center;
					}
				}
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				((Entity)projectile3).velocity = ((Entity)projectile3).velocity + Vector2.Normalize(whereToGo - player.MountedCenter) * 0.54f;
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.96f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
			if (swingTime > 0.5f)
			{
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				projectile5.rotation -= swingTime * ((float)Math.PI * 2f) * 2f * (float)((ModProjectile)this).Projectile.spriteDirection;
				if (((ModProjectile)this).Projectile.ai[1] % 4f == 0f)
				{
					SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
				}
			}
			swingTime = (float)Math.Sin(swingTime * (float)Math.PI);
			((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (54f * scaleMultiplier + 720f * swingTime);
			((ModProjectile)this).Projectile.spriteDirection = Math.Sign(((Entity)((ModProjectile)this).Projectile).Center.X - ((Entity)player).Center.X);
			if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				if ((((ModProjectile)this).Projectile.ai[1] -= 1f) == 0f && player.HeldItem.ModItem is global::SpookyBardHealer.Items.BigBrother modItem)
				{
					modItem.oldVelocity = ((Entity)((ModProjectile)this).Projectile).velocity;
					player.itemAnimation = player.itemAnimationMax;
				}
			}
			else if (player.dead)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] <= 0f || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[1];
			player.itemTime = (int)((ModProjectile)this).Projectile.ai[1];
			player.itemAnimation = (int)((ModProjectile)this).Projectile.ai[1];
			swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
			if (((ModProjectile)this).Projectile.ai[0] != 3f)
			{
				for (int e = 0; e < ((((ModProjectile)this).Projectile.ai[0] == 2f) ? 6 : ((((ModProjectile)this).Projectile.ai[0] == 1f) ? 3 : 4)); e++)
				{
					swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
				}
			}
			if (((Entity)player).whoAmI == Main.myPlayer)
			{
				Projectile projectile6 = ((ModProjectile)this).Projectile;
				((Entity)projectile6).velocity = ((Entity)projectile6).velocity + Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * 0.54f;
				Projectile projectile7 = ((ModProjectile)this).Projectile;
				((Entity)projectile7).velocity = ((Entity)projectile7).velocity * 0.96f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			if (((ModProjectile)this).Projectile.ai[0] != 2f)
			{
				player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			}
			player.compositeFrontArm.enabled = true;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
			}
		}
		float num = ((ModProjectile)this).Projectile.ai[0];
		if (num != 0f)
		{
			if (num != 1f)
			{
				if (num != 2f)
				{
					if (num == 3f)
					{
						float swing = MathHelper.Lerp(MathHelper.ToRadians(135f) * (float)(-((Entity)player).direction), 0f, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
						float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)(-((Entity)player).direction), 0f, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
						((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 54f * scaleMultiplier;
						((ModProjectile)this).Projectile.rotation = swing;
						player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
					}
				}
				else
				{
					float swing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, MathHelper.ToRadians(225f) * (float)(-((Entity)player).direction), swingTime);
					if (swing * (float)((Entity)player).direction < 0f)
					{
						player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
					}
					else if (((ModProjectile)this).Projectile.ai[2] < 2f)
					{
						((ModProjectile)this).Projectile.ai[2] = 2f;
						if (((Entity)player).whoAmI == Main.myPlayer)
						{
							int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center), ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 4f, ((ModProjectile)this).Projectile.ai[1], 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
						}
						SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					}
					swing += Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					float armSwing = MathHelper.Lerp((float)Math.PI / 2f * ((((ModProjectile)this).Projectile.ai[1] / startPoint < 0.1f) ? (((ModProjectile)this).Projectile.ai[1] / startPoint * 10f) : 1f) * (float)((Entity)player).direction, (float)Math.PI * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 54f * scaleMultiplier;
					((ModProjectile)this).Projectile.rotation = swing;
					player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
				}
			}
			else
			{
				float swing = MathHelper.Lerp(MathHelper.ToRadians(225f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(135f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				float armSwing = MathHelper.Lerp((float)Math.PI * (float)(-((Entity)player).direction), (float)Math.PI / 2f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 54f * scaleMultiplier;
				((ModProjectile)this).Projectile.rotation = swing;
				player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
			}
		}
		else
		{
			float swing = MathHelper.Lerp(MathHelper.ToRadians(135f) * (float)((Entity)player).direction, MathHelper.ToRadians(135f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI / 2f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 54f * scaleMultiplier;
			((ModProjectile)this).Projectile.rotation = swing;
			player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
		}
		player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) + ((Entity)((ModProjectile)this).Projectile).Center;
		if (((ModProjectile)this).Projectile.ai[1] > 0f && (((ModProjectile)this).Projectile.ai[1] -= 1f) == 0f && player.HeldItem.ModItem is global::SpookyBardHealer.Items.BigBrother modItem2)
		{
			modItem2.oldVelocity = ((Entity)((ModProjectile)this).Projectile).velocity;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(startPoint);
		writer.Write(scaleMultiplier);
		writer.Write(((Entity)((ModProjectile)this).Projectile).direction);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		startPoint = reader.ReadSingle();
		scaleMultiplier = reader.ReadSingle();
		((Entity)((ModProjectile)this).Projectile).direction = reader.ReadInt32();
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		if (Main.player[((ModProjectile)this).Projectile.owner].HeldItem.ModItem is global::SpookyBardHealer.Items.BigBrother modItem)
		{
			if (!hit.Crit)
			{
				modItem.damageMultiplier = 0;
			}
			else if (--modItem.damageMultiplier < 1)
			{
				modItem.damageMultiplier = 1;
			}
		}
		if (((ModProjectile)this).Projectile.ai[2] > 1f || ((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			return;
		}
		SoundEngine.PlaySound(ref OrroHead.CrunchSound, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		if (((ModProjectile)this).Projectile.ai[2] < 1f)
		{
			float maxRange = 320f;
			int who = ((ModProjectile)this).Projectile.owner;
			Player player = Main.player[who];
			if (Main.netMode > 0)
			{
				Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Player healable = enumerator.Current;
					if (((Entity)player).whoAmI != ((Entity)healable).whoAmI && healable.team == player.team && healable.statLife < healable.statLifeMax2 && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)healable).Center) < maxRange)
					{
						maxRange = ((Entity)healable).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						who = ((Entity)healable).whoAmI;
					}
				}
			}
			player = Main.player[who];
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * -24f, ModContent.ProjectileType<LeechHealing>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)who, (float)player.GetModPlayer<ThoriumPlayer>().healBonus, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		((ModProjectile)this).Projectile.ai[2] = -1f;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 4f)
		{
			hitbox = new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity).X * 4f - (float)(((Entity)((ModProjectile)this).Projectile).width / 2) * scaleMultiplier), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity).Y * 4f - (float)(((Entity)((ModProjectile)this).Projectile).height / 2) * scaleMultiplier), (int)((float)((Entity)((ModProjectile)this).Projectile).width * scaleMultiplier), (int)((float)((Entity)((ModProjectile)this).Projectile).height * scaleMultiplier));
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Lighting.GetColor((int)(((Entity)((ModProjectile)this).Projectile).Center.X / 16f), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y / 16f));
		float rotation = (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = ((ModProjectile)this).Projectile.oldPos.Length - 1; i >= 0; i--)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f + ((((ModProjectile)this).Projectile.ai[0] != 4f) ? (Vector2.UnitY * ((ModProjectile)this).Projectile.gfxOffY + (((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).oldPosition) * (float)i) : Vector2.Zero) - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), (i > 0) ? (new Color(255, 0, 0, 0) * MathHelper.Lerp(0.9f, 0f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length)) : lightColor, ((ModProjectile)this).Projectile.oldRot[i] + rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) / 2f, scaleMultiplier, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
		}
		if (((ModProjectile)this).Projectile.ai[0] != 2f)
		{
			return false;
		}
		rotation = ((ModProjectile)this).Projectile.rotation + rotation;
		float swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
		if (swingTime < 0.625f)
		{
			return false;
		}
		swingTime -= 0.625f;
		swingTime *= 3f;
		swingTime = (float)Math.Sin((float)Math.PI * swingTime);
		Vector2 eyePos = Utils.RotatedBy(new Vector2(21f, (float)(-((ModProjectile)this).Projectile.spriteDirection * 19)), (double)rotation, default(Vector2)) * scaleMultiplier;
		eyePos.Y += ((ModProjectile)this).Projectile.gfxOffY;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		for (int j = 0; j < 2; j++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + eyePos - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 0, 0) * swingTime, (float)j * ((float)Math.PI / 2f), Utils.Size(texture) / 2f, scaleMultiplier * new Vector2(0.8f, 2.4f) * swingTime, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override bool? CanDamage()
	{
		if ((((ModProjectile)this).Projectile.ai[0] != 2f || ((ModProjectile)this).Projectile.ai[2] != 2f) && ((ModProjectile)this).Projectile.ai[0] != 3f)
		{
			return null;
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
