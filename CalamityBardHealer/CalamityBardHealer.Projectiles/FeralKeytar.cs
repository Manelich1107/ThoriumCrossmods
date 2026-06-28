using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class FeralKeytar : BardProjectile
{
	public override string Texture => "CalamityBardHealer/Projectiles/ScuffedKeytar";

	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 22;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				12,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 48;
		((Entity)((ModProjectile)this).Projectile).height = 48;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 7;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.ArmorPenetration = 30;
	}

	public override void AI()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 17)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 15;
		}
		((ModProjectile)this).Projectile.ai[1] += ((ModProjectile)this).Projectile.ai[0];
		if (((ModProjectile)this).Projectile.ai[1] < -9f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f - ((ModProjectile)this).Projectile.ai[0];
			((ModProjectile)this).Projectile.ai[1] = -9f;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 9f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f - ((ModProjectile)this).Projectile.ai[0];
			((ModProjectile)this).Projectile.ai[1] = 9f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1]) * 0.4f), default(Vector2));
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.damage -= 7;
		if (((ModProjectile)this).Projectile.damage < 0)
		{
			((ModProjectile)this).Projectile.damage = 1;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		float fade = MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f) * (MathHelper.Min(15f, (float)((ModProjectile)this).Projectile.timeLeft) / 15f);
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			for (int h = -2; h <= 2; h++)
			{
				for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
				{
					lightColor = Color.Lerp(Color.Pink, Color.Red, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length);
					((Color)(ref lightColor)).A = 0;
					lightColor *= fade;
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f + Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.ai[2], default(Vector2)) * (float)h * 8f - Main.screenPosition, (Rectangle?)new Rectangle(31, 0, 10, texture.Height), lightColor, ((ModProjectile)this).Projectile.oldRot[i] + (float)Math.PI / 2f, new Vector2(10f, (float)texture.Height) * 0.5f, new Vector2(0.4f, 0.6f) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
				}
			}
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		lightColor = Color.Red * fade;
		((Color)(ref lightColor)).A = 0;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.ai[2], Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(125, 125, 125, 0) * fade, ((ModProjectile)this).Projectile.ai[2], Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		bool trailHit = false;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			trailHit |= ((Rectangle)(ref targetHitbox)).Intersects(new Rectangle((int)((ModProjectile)this).Projectile.oldPos[i].X, (int)((ModProjectile)this).Projectile.oldPos[i].Y, projHitbox.Width, projHitbox.Height));
		}
		return ((Rectangle)(ref projHitbox)).Intersects(targetHitbox) || trailHit;
	}
}
