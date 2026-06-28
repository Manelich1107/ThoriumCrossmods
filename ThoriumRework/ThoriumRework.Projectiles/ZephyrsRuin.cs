using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class ZephyrsRuin : ModProjectile
{
	public override string Texture => "ThoriumRework/Items/ZephyrsRuin";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 9;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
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
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 16)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 4;
		if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1];
			if (((Entity)npc).active)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).position = ((Entity)projectile2).position + (((Entity)npc).position - ((Entity)npc).oldPosition) / (float)((ModProjectile)this).Projectile.MaxUpdates;
				Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)npc).Hitbox))
				{
					((ModProjectile)this).Projectile.localAI[2] = 2f;
				}
				else if ((((ModProjectile)this).Projectile.localAI[2] -= 1f) == 0f)
				{
					((ModProjectile)this).Projectile.ai[2] = 0f;
				}
			}
			else
			{
				((ModProjectile)this).Projectile.ai[2] = 0f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		else
		{
			if (!((((ModProjectile)this).Projectile.ai[1] += 1f) > ((ModProjectile)this).Projectile.ai[0]))
			{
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
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				Vector2 frontHandPosition = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
				Vector2 val = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation);
				Vector2 size = ((Entity)((ModProjectile)this).Projectile).Size;
				((Entity)projectile3).Center = frontHandPosition + val * ((Vector2)(ref size)).Length() * 2f;
				player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
				return;
			}
			((ModProjectile)this).Projectile.ai[0] = -1f;
			((ModProjectile)this).Projectile.ai[1] = 0f;
			SoundEngine.PlaySound(ref player.HeldItem.UseSound, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft % 3 == 0)
		{
			Vector2 dustVelocity = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height);
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + dustVelocity, 226, (Vector2?)(((ModProjectile)this).ShouldUpdatePosition() ? (Utils.NextVector2Circular(Main.rand, 1f, 1f) + ((Entity)((ModProjectile)this).Projectile).velocity * 0.6f) : (dustVelocity * 0.4f)), 128, default(Color), ((ModProjectile)this).Projectile.scale * 0.5f).noGravity = true;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && hit.Crit)
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center - Vector2.UnitY * 160f, Vector2.UnitY * 8f, ModContent.ProjectileType<GrandThunderF>(), damageDone / 3, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.ai[2] == 0f && ((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			((ModProjectile)this).Projectile.ai[2] = ((Entity)target).whoAmI + 1;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int p = Projectile.NewProjectile((((ModProjectile)this).Projectile.ai[2] == 0f) ? ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null) : ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1], (string)null), ((((ModProjectile)this).Projectile.ai[2] == 0f) ? ((Entity)((ModProjectile)this).Projectile).Center : ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1]).Center) - Vector2.UnitY * 160f, Vector2.UnitY * 8f, ModContent.ProjectileType<GrandThunderF>(), ((ModProjectile)this).Projectile.damage / 3, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		for (int i = 0; i < 10; i++)
		{
			Vector2 dustVelocity = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height);
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + dustVelocity, 226, (Vector2?)dustVelocity, 128, default(Color), ((ModProjectile)this).Projectile.scale * 1.1f);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
			{
				int frame;
				for (frame = ((ModProjectile)this).Projectile.frame - i; frame < 0; frame += Main.projFrames[((ModProjectile)this).Type])
				{
				}
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), new Color(147, 255, 255, 0) * MathHelper.Lerp(0.6f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), ((ModProjectile)this).Projectile.oldRot[i] + (float)Math.PI / 4f, new Vector2((float)texture.Width - 10f, 10f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, new Vector2((float)texture.Width - 10f, 10f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[2] > 0f))
		{
			return null;
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[2] <= 0f && ((ModProjectile)this).Projectile.ai[1] > ((ModProjectile)this).Projectile.ai[0])
		{
			return !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).Center, 0, 0);
		}
		return false;
	}
}
