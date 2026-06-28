using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class NerveEndings : ModProjectile
{
	public override string Texture => "SpookyBardHealer/Items/NerveEndings";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
	}

	public override void AI()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 val2;
		if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1];
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).position = ((Entity)projectile).position + ((((Entity)npc).position - ((Entity)npc).oldPosition) / (float)((ModProjectile)this).Projectile.MaxUpdates - ((Entity)((ModProjectile)this).Projectile).velocity);
		}
		else if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			if (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).position = ((Entity)projectile2).position - ((Entity)((ModProjectile)this).Projectile).velocity;
				((ModProjectile)this).Projectile.ai[2] = -1f;
			}
			else
			{
				if (((ModProjectile)this).Projectile.ai[0] < -3f && ((ModProjectile)this).Projectile.timeLeft % 6 == 0 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2CircularEdge(Main.rand, 4f, 4f), ModContent.ProjectileType<NerveEndingsFang>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)(((Entity)((ModProjectile)this).Projectile).whoAmI + 1), 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				if (((ModProjectile)this).Projectile.ai[0] < -2f)
				{
					ParticleOrchestraSettings val = new ParticleOrchestraSettings
					{
						PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 2f
					};
					Vector2 velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
					double num = ((((ModProjectile)this).Projectile.timeLeft % 2 == 0) ? ((float)Math.PI / 4f) : (-(float)Math.PI / 4f));
					val2 = default(Vector2);
					val.MovementVector = -Utils.RotatedBy(velocity, num, val2) * 0.5f;
					val.UniqueInfoPiece = (byte)(Main.rgbToHsl((((ModProjectile)this).Projectile.timeLeft / 2 % 2 == 0) ? Color.Blue : Color.Red).X * 255f);
					ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, val, (int?)null);
				}
				Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 8f, 8f) * ((ModProjectile)this).Projectile.scale, 5, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale);
				obj.noGravity = true;
				obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		else if ((((ModProjectile)this).Projectile.ai[1] += 1f) > ((ModProjectile)this).Projectile.ai[0])
		{
			player.compositeFrontArm.enabled = true;
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
			player.compositeFrontArm.rotation = -3.926991f * (float)((Entity)player).direction;
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				if (player.channel)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * player.HeldItem.shootSpeed;
				}
				else
				{
					player.compositeFrontArm.enabled = false;
					((ModProjectile)this).Projectile.ai[0] = 0f - ((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0];
					((ModProjectile)this).Projectile.ai[1] = 0f;
				}
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			if (((ModProjectile)this).Projectile.ai[1] == ((ModProjectile)this).Projectile.ai[0] * 3f)
			{
				for (int i = 0; i < 16; i++)
				{
					ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
					{
						PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
						MovementVector = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)i * 0.5f),
						UniqueInfoPiece = (byte)(Main.rgbToHsl((i % 2 == 0) ? Color.Blue : Color.Red).X * 255f)
					}, (int?)null);
				}
			}
			if (((ModProjectile)this).Projectile.ai[0] < 0f)
			{
				player.compositeFrontArm.enabled = false;
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				SoundEngine.PlaySound(ref player.HeldItem.UseSound, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			}
			else
			{
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI * 2f * ((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] * (float)((Entity)player).direction;
				player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
				if (((ModProjectile)this).Projectile.ai[1] % (float)player.HeldItem.useTime == 0f)
				{
					SoundEngine.PlaySound(ref player.HeldItem.UseSound, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				}
			}
			ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
			if ((modPlayer.throwerExhaustion += 1f) > (float)player.GetModPlayer<ThoriumPlayer>().throwerExhaustionMax)
			{
				player.GetModPlayer<ThoriumPlayer>().throwerExhaustion = player.GetModPlayer<ThoriumPlayer>().throwerExhaustionMax;
			}
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			Vector2 val3 = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) - ((Entity)((ModProjectile)this).Projectile).velocity;
			Vector2 val4 = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation);
			val2 = ((Entity)((ModProjectile)this).Projectile).Size;
			((Entity)projectile3).Center = val3 + val4 * ((Vector2)(ref val2)).Length() * 1.5f;
			if (((ModProjectile)this).Projectile.ai[0] < 0f && Main.myPlayer == ((Entity)player).whoAmI)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * player.HeldItem.shootSpeed;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.timeLeft++;
		}
		else
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.timeLeft++;
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * player.HeldItem.shootSpeed;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
			}
			player.compositeFrontArm.enabled = true;
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
			player.compositeFrontArm.rotation = MathHelper.SmoothStep(0f, -3.926991f * (float)((Entity)player).direction, ((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0]);
			((ModProjectile)this).Projectile.rotation = MathHelper.SmoothStep((((Entity)player).direction > 0) ? 0f : ((((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f) ? ((float)Math.PI) : (-(float)Math.PI)), Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), ((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0]);
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			Vector2 val5 = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) - ((Entity)((ModProjectile)this).Projectile).velocity;
			Vector2 val6 = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation);
			val2 = ((Entity)((ModProjectile)this).Projectile).Size;
			((Entity)projectile6).Center = val5 + val6 * ((Vector2)(ref val2)).Length() * 1.5f;
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 11; i++)
		{
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 8f, 8f) * ((ModProjectile)this).Projectile.scale, 5, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale);
			obj.velocity = Utils.NextVector2Circular(Main.rand, 16f, 16f);
			obj.noGravity = true;
			obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale + 1f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.ai[2] == 0f && ((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			((ModProjectile)this).Projectile.ai[2] = ((Entity)target).whoAmI + 1;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color((i % 2 == 0) ? 255 : 0, 0, (i % 2 == 0) ? 255 : 0, 0) * MathHelper.Lerp(0.6f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), ((ModProjectile)this).Projectile.oldRot[i] + (float)Math.PI / 4f, new Vector2((float)texture.Width - 18f, 14f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, new Vector2((float)texture.Width - 18f, 14f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
