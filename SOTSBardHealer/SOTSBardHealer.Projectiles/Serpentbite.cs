using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class Serpentbite : ModProjectile
{
	public override string Texture => "SOTSBardHealer/Items/Serpentbite";

	public override void SetStaticDefaults()
	{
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
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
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
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidThrowing>();
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
	}

	public override void AI()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1];
			if (((Entity)npc).active)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).position = ((Entity)projectile).position + (((Entity)npc).position - ((Entity)npc).oldPosition) / (float)((ModProjectile)this).Projectile.MaxUpdates;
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
				player.compositeFrontArm.rotation = MathHelper.SmoothStep(0f, -3.926991f * (float)((Entity)player).direction, ((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0]) * player.gravDir;
				((ModProjectile)this).Projectile.rotation = MathHelper.SmoothStep((((Entity)player).direction > 0) ? 0f : ((((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f) ? ((float)Math.PI) : (-(float)Math.PI)), Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), ((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0]);
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				Vector2 frontHandPosition = player.GetFrontHandPosition(player.compositeFrontArm.stretch, (player.gravDir - 1f) * ((float)Math.PI / 2f) + player.compositeFrontArm.rotation);
				Vector2 val = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation);
				Vector2 size = ((Entity)((ModProjectile)this).Projectile).Size;
				((Entity)projectile2).Center = frontHandPosition + val * ((Vector2)(ref size)).Length() * 3f;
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
		if (((ModProjectile)this).Projectile.timeLeft % 9 == 0)
		{
			Vector2 dustVelocity = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height);
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + dustVelocity, 278, (Vector2?)(((ModProjectile)this).ShouldUpdatePosition() ? (Utils.NextVector2Circular(Main.rand, 1f, 1f) + ((Entity)((ModProjectile)this).Projectile).velocity * 0.6f) : (dustVelocity * 0.4f)), 278, Color.Lime, ((ModProjectile)this).Projectile.scale * 0.5f).noGravity = true;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Vector2 shootDir = Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f));
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			for (int i = 0; i < 3; i++)
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)target).Center, Utils.RotatedBy(shootDir, (double)(MathHelper.ToRadians(120f) * (float)i), default(Vector2)) * 4f, ModContent.ProjectileType<SerpentLightning>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)(Main.rand.Next(3) + 1), 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (((ModProjectile)this).Projectile.ai[2] == 0f && ((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			((ModProjectile)this).Projectile.ai[2] = ((Entity)target).whoAmI + 1;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		Vector2 shootDir = Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f));
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			for (int i = 0; i < 3; i++)
			{
				int p = Projectile.NewProjectile((((ModProjectile)this).Projectile.ai[2] == 0f) ? ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null) : ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1], (string)null), (((ModProjectile)this).Projectile.ai[2] == 0f) ? ((Entity)((ModProjectile)this).Projectile).Center : ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1]).Center, Utils.RotatedBy(shootDir, (double)(MathHelper.ToRadians(120f) * (float)i), default(Vector2)) * 4f, ModContent.ProjectileType<SerpentLightning>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)(Main.rand.Next(3) + 1), 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		for (int j = 0; j < 10; j++)
		{
			Vector2 dustVelocity = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height);
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + dustVelocity, 278, (Vector2?)dustVelocity, 128, Color.Lime, ((ModProjectile)this).Projectile.scale * 1.1f).noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
			{
				for (int frame = ((ModProjectile)this).Projectile.frame - i; frame < 0; frame += Main.projFrames[((ModProjectile)this).Type])
				{
				}
				Texture2D obj = texture;
				Vector2 val = ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
				Color lime = Color.Lime;
				((Color)(ref lime)).A = 0;
				Main.EntitySpriteDraw(obj, val, (Rectangle?)null, lime * MathHelper.Lerp(0.6f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), ((ModProjectile)this).Projectile.oldRot[i] + (float)Math.PI / 4f, new Vector2((float)texture.Width - 16f, 16f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, new Vector2((float)texture.Width - 16f, 16f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, new Vector2((float)texture.Width - 16f, 16f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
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
