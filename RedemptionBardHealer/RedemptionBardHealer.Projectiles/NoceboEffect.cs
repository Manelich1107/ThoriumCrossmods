using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class NoceboEffect : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
	}

	public override void AI()
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] >= 20f)
		{
			if (((ModProjectile)this).Projectile.ai[2] > 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.ai[2] = 0f;
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 12f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			((ModProjectile)this).Projectile.frame = 3;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X / 15f;
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		if (((ModProjectile)this).Projectile.ai[2] == 0f)
		{
			if ((((ModProjectile)this).Projectile.ai[0] += 1f) > 30f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.32f;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.98f;
			}
			return;
		}
		((ModProjectile)this).Projectile.extraUpdates = 0;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center);
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1]).Center;
		((ModProjectile)this).Projectile.timeLeft = 300;
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		((ModProjectile)this).Projectile.frame = (int)((((ModProjectile)this).Projectile.ai[1] += 1f) / 5f);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(20, 240, false);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && !(((ModProjectile)this).Projectile.ai[2] > 0f) && !(((ModProjectile)this).Projectile.ai[1] >= 20f))
		{
			((ModProjectile)this).Projectile.ai[2] = ((Entity)target).whoAmI + 1;
			((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)target).Center;
			if (Utils.HasNaNs(((Entity)((ModProjectile)this).Projectile).velocity))
			{
				((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)((ModProjectile)this).Projectile).oldVelocity;
			}
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)target).Center;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.rand.Next(7, 11); i++)
		{
			Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 13, (Vector2?)Utils.NextVector2Circular(Main.rand, 8f, 8f), 0, Color.Black, ((ModProjectile)this).Projectile.scale);
			dust.position += Vector2.Normalize(dust.velocity) * Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f;
			dust.noGravity = true;
			dust.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
		}
		SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), new Color(250, 250, 250, 0), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[1] >= 20f))
		{
			return null;
		}
		return false;
	}
}
