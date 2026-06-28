using System;
using CalamityBardHealer.Items;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class CosmicSong : BardProjectile
{
	public override string Texture => "CalamityBardHealer/Projectiles/Sparkle";

	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 30;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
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

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 50;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.ArmorPenetration = 75;
	}

	public override void AI()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		float colorProgress = MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1] * 4f);
		if (colorProgress < 0f)
		{
			colorProgress += (float)Math.PI * 2f;
		}
		else if (colorProgress > (float)Math.PI * 2f)
		{
			colorProgress -= (float)Math.PI * 2f;
		}
		Color glowColor = Main.hslToRgb(Math.Abs(colorProgress / ((float)Math.PI * 2f)) % 1f, 1f, 0.7f, byte.MaxValue);
		((Color)(ref glowColor)).G = (byte)(0.5f * (float)(int)((Color)(ref glowColor)).G);
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, ((Color)(ref glowColor)).ToVector3());
		if ((((ModProjectile)this).Projectile.localAI[2] += 1f) > (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type])
		{
			GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, glowColor * 0.9f, 15, Utils.NextFloat(Main.rand, 0.4f, 0.7f) * ((ModProjectile)this).Projectile.scale * 0.8f, 0.8f, Utils.NextFloat(Main.rand, -0.03f, 0.03f), true, 0.01f, true, false), false, (GeneralDrawLayer?)null);
			((ModProjectile)this).Projectile.localAI[2] -= ((ModProjectile)this).Projectile.MaxUpdates;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 51)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 5;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 15;
		}
		if (!((BardProjectile)this).WindHomingCommon((NPC)null, 640f, (float?)null, (float?)null, true) || ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < ((ModProjectile)this).Projectile.ai[0])
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * ((ModProjectile)this).Projectile.ai[0];
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		((Entity)projectile3).position = ((Entity)projectile3).position + Utils.ToRotationVector2(Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + Utils.RotatedBy(Vector2.UnitY, (double)MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1] * 4f), default(Vector2)).X * ((float)Math.PI / 4f) * ((ModProjectile)this).Projectile.ai[2]) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		if ((((ModProjectile)this).Projectile.ai[1] += 1f) >= 90f)
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Item heldItem = Main.player[((ModProjectile)this).Projectile.owner].HeldItem;
		if (((heldItem != null) ? heldItem.ModItem : null) is SongoftheCosmos modItem)
		{
			modItem.charge += damageDone / 50;
		}
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("ElementalMix").Type, 240, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Texture2D glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			float rotation = MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1] * 4f + (float)i * 12f);
			if (rotation < 0f)
			{
				rotation += (float)Math.PI * 2f;
			}
			else if (rotation > (float)Math.PI * 2f)
			{
				rotation -= (float)Math.PI * 2f;
			}
			lightColor = Main.hslToRgb(Math.Abs(rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
			((Color)(ref lightColor)).G = (byte)(0.5f * (float)(int)((Color)(ref lightColor)).G);
			((Color)(ref lightColor)).A = 0;
			if (i == 0)
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor * 2.5f, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0), Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 0.6f, (SpriteEffects)0, 0f);
			}
			else
			{
				Main.EntitySpriteDraw(glowTexture, ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor, Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]) + (float)Math.PI / 2f, Utils.Size(glowTexture) / 2f, new Vector2(0.8f, ((ModProjectile)this).Projectile.scale), (SpriteEffects)0, 0f);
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
