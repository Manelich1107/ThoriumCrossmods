using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS.Void;
using SOTSBardHealer.Items;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class PromiseofDemise : ModProjectile
{
	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 2400;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				6,
				((ModProjectile)this).Type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 94;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidRanged>();
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 0;
	}

	public override void AI()
	{
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead || (!player.channel && ((ModProjectile)this).Projectile.ai[0] <= 0f && ((ModProjectile)this).Projectile.ai[2] <= 0f) || !(player.HeldItem.ModItem is global::SOTSBardHealer.Items.PromiseofDemise))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (!player.channel && ((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			player.itemTime = 2;
			player.itemAnimation = 2;
			player.channel = false;
			if ((((ModProjectile)this).Projectile.ai[0] -= 1f) == 0f)
			{
				((ModProjectile)this).Projectile.ai[2] = (float)player.itemTimeMax * 5f;
			}
			if (((ModProjectile)this).Projectile.ai[1] < 10f)
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
			}
			if (((ModProjectile)this).Projectile.ai[1] == 5f)
			{
				SoundStyle val = default(SoundStyle);
				((SoundStyle)(ref val))._002Ector("Terraria/Sounds/NPC_Killed_56", (SoundType)0);
				((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
				((SoundStyle)(ref val)).Pitch = -0.9f;
				((SoundStyle)(ref val)).Volume = 3f;
				SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			}
		}
		if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			player.itemTime = 2;
			player.itemAnimation = 2;
			player.channel = false;
			if ((((ModProjectile)this).Projectile.ai[2] -= 1f) == 0f)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				((ModProjectile)this).Projectile.ai[1] -= 1f;
			}
		}
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			if (((ModProjectile)this).Projectile.ai[0] < 120f && player.channel && (player.itemTimeMax < 2 || player.itemTime == player.itemTimeMax - 1))
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 0f || ((ModProjectile)this).Projectile.ai[2] > 0f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * 0.3f;
				Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).oldVelocity);
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
			}
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f && ((ModProjectile)this).Projectile.ai[1] <= 0f)
		{
			Vector2 spawnPos = Utils.NextVector2Circular(Main.rand, 80f, 80f);
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)(-(float)Math.PI / 50f * (float)((Entity)((ModProjectile)this).Projectile).direction), default(Vector2)) * 36f + spawnPos, 278, (Vector2?)(-spawnPos * 0.1f), 0, new Color(197, 246, 132, 0), ((ModProjectile)this).Projectile.scale * 0.5f).noGravity = true;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)player).direction = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		}
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.itemRotation = (((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)((Entity)((ModProjectile)this).Projectile).direction));
		float recoilTime = ((ModProjectile)this).Projectile.ai[1] * 0.1f;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.SetCompositeArmFront(true, (CompositeArmStretchAmount)((recoilTime > 0.85f) ? 2 : ((recoilTime > 0.5f) ? 3 : 0)), ((ModProjectile)this).Projectile.rotation * player.gravDir - (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI / 2f));
		((Entity)((ModProjectile)this).Projectile).position = new Vector2(((Entity)player).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - (float)(((ModProjectile)this).Projectile.spriteDirection * 2), player.MountedCenter.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) - new Vector2(2f, (float)(((player.bodyFrame.Y >= player.bodyFrame.Height * 7 && player.bodyFrame.Y <= player.bodyFrame.Height * 9) || (player.bodyFrame.Y >= player.bodyFrame.Height * 14 && player.bodyFrame.Y <= player.bodyFrame.Height * 16)) ? 4 : 2)) * player.Directions - Utils.RotatedBy(new Vector2((float)((ModProjectile)this).Projectile.spriteDirection * MathHelper.Lerp(-18f, -12f, recoilTime), player.gravDir * 6f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2));
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] < 5f)
		{
			return false;
		}
		float point = 0f;
		Vector2 rotateDir = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(rotateDir, (double)((float)Math.PI / 20f * (float)((Entity)((ModProjectile)this).Projectile).direction), default(Vector2)) * 32f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), center, center + rotateDir * 2400f, 24f * ((ModProjectile)this).Projectile.scale * (((ModProjectile)this).Projectile.ai[1] - 5f) * 0.2f, ref point);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		lightColor = Color.White;
		SpriteEffects spriteEffects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1);
		float gravDir = Main.player[((ModProjectile)this).Projectile.owner].gravDir;
		if (gravDir < 0f)
		{
			spriteEffects = (SpriteEffects)(spriteEffects ^ 2);
		}
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center + -Main.screenPosition;
		Main.EntitySpriteDraw(texture, center + Utils.RotatedBy(new Vector2(38f * (float)((ModProjectile)this).Projectile.spriteDirection, (12f + ((ModProjectile)this).Projectile.ai[1] * 0.5f) * gravDir), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)), (Rectangle?)new Rectangle(72, 28, 36, 16), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(18f, 8f), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, center, (Rectangle?)new Rectangle(0, 2, 64, 40), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(32f, 20f), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, center + Utils.RotatedBy(new Vector2(38f * (float)((ModProjectile)this).Projectile.spriteDirection, (0f - (5f + ((ModProjectile)this).Projectile.ai[1] * 0.5f)) * gravDir), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)), (Rectangle?)new Rectangle(66, 0, 48, 26), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(24f, 13f), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		if (((ModProjectile)this).Projectile.ai[1] < 5f)
		{
			return false;
		}
		Vector2 rotateDir = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		center += Utils.RotatedBy(rotateDir, (double)((float)Math.PI / 20f * (float)((ModProjectile)this).Projectile.spriteDirection), default(Vector2)) * 32f;
		float fade = (((ModProjectile)this).Projectile.ai[1] - 5f) * 0.2f;
		for (int i = 0; i < 2; i++)
		{
			lightColor = ((i > 0) ? Color.White : Color.Lerp(new Color(149, 237, 79, 0), new Color(197, 246, 132, 0), Math.Abs(Utils.RotatedBy(Vector2.UnitY, (double)(Main.GlobalTimeWrappedHourly * (float)Math.PI), default(Vector2)).X) * 0.5f));
			((Color)(ref lightColor)).A = 0;
			if (i > 0)
			{
				fade /= 2f;
			}
			texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, center, (Rectangle?)new Rectangle(0, texture.Height / 2, texture.Width, texture.Height / 2), lightColor * fade * (float)(i + 1), Utils.ToRotation(rotateDir) + (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, 0f), new Vector2(((ModProjectile)this).Projectile.scale * 1.5f, 0.75f) * fade * (float)(i + 1), (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor * fade * (float)(i + 1), Utils.ToRotation(rotateDir) - (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, 0f), new Vector2(((ModProjectile)this).Projectile.scale * 1.5f * fade * (float)(i + 1), 2400f), (SpriteEffects)0, 0f);
			lightColor *= 0.5f;
			texture = (Texture2D)ModContent.Request<Texture2D>("SOTSBardHealer/Projectiles/Sparkle", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, center, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center + rotateDir * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center + rotateDir * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Projectile_657", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, center, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center + rotateDir * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, center + rotateDir * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(39, 600, false);
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
