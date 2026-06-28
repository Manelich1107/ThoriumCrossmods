using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class ElementalSyzygy : ModProjectile
{
	public override string Texture => "CalamityBardHealer/Projectiles/Sparkle";

	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 50;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 3;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.ArmorPenetration = 25;
	}

	public override void AI()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 85)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 3;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 3;
		}
		if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((ModProjectile)this).Projectile.localAI[1] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = ((Entity)((ModProjectile)this).Projectile).Center.X;
			((ModProjectile)this).Projectile.localAI[1] = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		}
		((Entity)((ModProjectile)this).Projectile).Center = new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.ai[1], default(Vector2)) * (((ModProjectile)this).Projectile.ai[2] += 1f);
		((ModProjectile)this).Projectile.ai[1] += ((ModProjectile)this).Projectile.ai[0] / ((ModProjectile)this).Projectile.ai[2];
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("ElementalMix").Type, 60, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Texture2D glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			float rotation = Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]));
			if (rotation < 0f)
			{
				rotation += (float)Math.PI * 2f;
			}
			lightColor = Main.hslToRgb(Math.Abs(rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
			((Color)(ref lightColor)).A = 0;
			if (i == 0)
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor * 2.5f, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 0.75f, (SpriteEffects)0, 0f);
			}
			else
			{
				Main.EntitySpriteDraw(glowTexture, ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor, Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]) + (float)Math.PI / 2f, Utils.Size(glowTexture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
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

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
