using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class BiterofSouls : ModProjectile
{
	public override string Texture => "ThoriumRework/Items/BiterofSouls";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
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
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.timeLeft = 30;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		((ModProjectile)this).Projectile.tileCollide = ((ModProjectile)this).Projectile.timeLeft > 15;
		if (((ModProjectile)this).Projectile.timeLeft == 15)
		{
			for (int i = 0; i < 4; i++)
			{
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
					MovementVector = Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI / 2f * (float)i), default(Vector2)) * 0.01f,
					UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Lime).X * 255f)
				}, (int?)null);
			}
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.timeLeft > 15)
		{
			((ModProjectile)this).Projectile.Kill();
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (timeLeft > 15)
		{
			for (int i = 0; i < 10; i++)
			{
				Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 184, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f)].noGravity = true;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		SpriteEffects s = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0);
		float r = ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f;
		Vector2 o = default(Vector2);
		((Vector2)(ref o))._002Ector((((ModProjectile)this).Projectile.spriteDirection < 0) ? ((float)texture.Width - 9f) : 9f, 16f);
		Vector2 p = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		float fade = (float)(60 - ((ModProjectile)this).Projectile.timeLeft) / 15f;
		fade -= 3f;
		Color val2;
		if (fade > 0f)
		{
			for (int i = 0; i < 4; i++)
			{
				Vector2 val = p + Utils.RotatedBy(Vector2.UnitY, (double)(fade * (float)Math.PI + (float)Math.PI / 2f * (float)i), default(Vector2)) * (float)(Math.Sin(fade * (float)Math.PI) + (double)fade) * 2f;
				val2 = Color.Lime;
				((Color)(ref val2)).A = 0;
				Main.EntitySpriteDraw(texture, val, (Rectangle?)null, val2 * (float)Math.Sin(fade * (float)Math.PI) * ((ModProjectile)this).Projectile.Opacity * MathHelper.Min(5f, (float)((ModProjectile)this).Projectile.timeLeft) * 0.2f, r, o, ((ModProjectile)this).Projectile.scale * 1.2f, s, 0f);
			}
		}
		if (fade > 0f)
		{
			lightColor = Color.Lerp(lightColor, Color.Lime, fade) * (1f - fade);
		}
		Main.EntitySpriteDraw(texture, p, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, r, o, ((ModProjectile)this).Projectile.scale * 1.2f, s, 0f);
		if (fade > 0f)
		{
			val2 = lightColor;
			((Color)(ref val2)).A = 0;
			Main.EntitySpriteDraw(texture, p, (Rectangle?)null, val2 * fade * ((ModProjectile)this).Projectile.Opacity, r, o, ((ModProjectile)this).Projectile.scale * 1.2f, s, 0f);
		}
		return false;
	}
}
