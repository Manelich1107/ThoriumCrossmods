using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumRework.Projectiles;

public class ConcussiveInstrument : BardProjectile
{
	public override string Texture => "ThoriumRework/Items/ConcussiveInstrument";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha == 255)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X += float.Epsilon * (float)((Entity)Main.player[((ModProjectile)this).Projectile.owner]).direction;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.34f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.96f;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.3f;
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha -= 17;
		}
		if (((ModProjectile)this).Projectile.ai[0] >= 0f)
		{
			Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
			if (!((Rectangle)(ref hitbox)).Intersects(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0]]).Hitbox))
			{
				((ModProjectile)this).Projectile.ai[0] = -1f;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		ParticleOrchestrator.RequestParticleSpawn(false, (ParticleOrchestraType)0, new ParticleOrchestraSettings
		{
			PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center
		}, (int?)((ModProjectile)this).Projectile.owner);
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 36, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, Color.White, 1.2f);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		SpriteEffects spriteEffects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor * MathHelper.Lerp(0.2f, 0f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), ((ModProjectile)this).Projectile.oldRot[i] - (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, new Vector2((float)texture.Width) / 2f, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, new Vector2((float)texture.Width) / 2f, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		return false;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (!(((ModProjectile)this).Projectile.ai[0] < 0f) && (float)((Entity)target).whoAmI == ((ModProjectile)this).Projectile.ai[0])
		{
			return false;
		}
		return null;
	}
}
