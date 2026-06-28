using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework.Projectiles;

public class DukeFish : ModProjectile
{
	public override string GlowTexture => "ThoriumMod/Buffs/Bubbled_Texture";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
		Main.projFrames[((ModProjectile)this).Type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.timeLeft = 15;
	}

	public override void AI()
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.channel)
		{
			((ModProjectile)this).Projectile.timeLeft = 15;
			if (((Entity)player).whoAmI == Main.myPlayer)
			{
				if (((ModProjectile)this).Projectile.ai[0] < 60f)
				{
					((ModProjectile)this).Projectile.ai[0] += 1f;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 3)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame >= Main.projFrames[((ModProjectile)this).Type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)player).direction = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		}
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		player.itemRotation = (((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)((Entity)((ModProjectile)this).Projectile).direction));
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.rotation += (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.SetCompositeArmFront(true, (CompositeArmStretchAmount)0, ((ModProjectile)this).Projectile.rotation * player.gravDir - ((player.gravDir < 0f) ? ((float)Math.PI) : ((float)Math.PI / 2f)) * (float)((ModProjectile)this).Projectile.spriteDirection);
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
		((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
		if (player.gravDir < 0f)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.spriteDirection *= -1;
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.rotation += 4.712389f * (float)((ModProjectile)this).Projectile.spriteDirection;
			player.compositeFrontArm.rotation += (float)Math.PI * (float)((ModProjectile)this).Projectile.spriteDirection;
		}
		if (!player.channel && ((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
			Vector2 val = new Vector2(64f);
			Vector2 val2 = center + velocity * (((Vector2)(ref val)).Length() * 0.4f * (((ModProjectile)this).Projectile.ai[0] / 60f) + 24f);
			Vector2 velocity2 = ((Entity)((ModProjectile)this).Projectile).velocity;
			val = default(Vector2);
			Vector2 pos = val2 - Utils.RotatedBy(velocity2, 1.5707963705062866, val) * 8f * (float)((ModProjectile)this).Projectile.spriteDirection * ((ModProjectile)this).Projectile.scale;
			if (((ModProjectile)this).Projectile.ai[0] < 60f)
			{
				for (int i = 0; i < 36; i++)
				{
					Vector2 spawnPos = Utils.ToRotationVector2(MathHelper.ToRadians((float)i * 10f) + ((ModProjectile)this).Projectile.rotation);
					int num104 = Dust.NewDust(pos, 0, 0, 176, 0f, 0f, 200, default(Color), 1.2f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = pos + spawnPos * 32f * (((ModProjectile)this).Projectile.ai[0] / 60f);
					Main.dust[num104].velocity = spawnPos;
				}
			}
			else if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), pos, ((Entity)((ModProjectile)this).Projectile).velocity * player.HeldItem.shootSpeed, ModContent.ProjectileType<DukeFishBubble>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
			SoundStyle val3 = ((((ModProjectile)this).Projectile.ai[0] < 60f) ? SoundID.Item54 : SoundID.Item111);
			SoundEngine.PlaySound(ref val3, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			SoundEngine.PlaySound(ref SoundID.Item63, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		int height = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)texture.Width, (float)height);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, height * ((ModProjectile)this).Projectile.frame, texture.Width, height), lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, origin * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		texture = ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2).Value;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * ((Vector2)(ref origin)).Length() * 0.4f - Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, 1.5707963705062866, default(Vector2)) * 8f * (float)((ModProjectile)this).Projectile.spriteDirection * ((ModProjectile)this).Projectile.scale - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), new Vector2(0f, (float)texture.Height * 0.5f), ((ModProjectile)this).Projectile.scale * ((ModProjectile)this).Projectile.ai[0] / 60f * 1.25f, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
