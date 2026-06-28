using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritMod.Buffs;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SpiritBardHealer.Projectiles;

public class EtherealHum : BardProjectile
{
	public override string Texture => "SpiritMod/Items/Sets/SpiritSet/SoulShred";

	public override string GlowTexture => "Terraria/Images/Extra_89";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 6;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 6;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.light = 0.5f;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.06f, 0.16f, 0.22f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 24)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = (int)((float)((ModProjectile)this).Projectile.frameCounter / 4f);
		if (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height) && ((ModProjectile)this).Projectile.timeLeft > 17)
		{
			((ModProjectile)this).Projectile.timeLeft = 17;
		}
		else if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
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
		}
		if (Utils.NextBool(Main.rand, 4))
		{
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 68, (Vector2?)(Utils.NextVector2Circular(Main.rand, 1f, 1f) - ((Entity)((ModProjectile)this).Projectile).velocity), 0, default(Color), ((ModProjectile)this).Projectile.scale);
			obj.noGravity = true;
			obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 17)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha -= 15;
		}
		if (!((BardProjectile)this).WindHomingCommon((NPC)null, 128f, (float?)null, (float?)null, true))
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1]), default(Vector2));
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		Color[] trailColor = (Color[])(object)new Color[5]
		{
			new Color(193, 85, 255, 0),
			new Color(51, 255, 255, 0),
			new Color(0, 186, 242, 0),
			new Color(23, 173, 123, 0),
			new Color(0, 255, 102, 0)
		};
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, trailColor[i - 1] * fade, ((ModProjectile)this).Projectile.oldRot[i] + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * (float)(((ModProjectile)this).Projectile.oldPos.Length - i) * 0.2f * fade, (SpriteEffects)0, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), Color.White * fade, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f, new Vector2((float)(texture.Width / 2), 20f), ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 40; i++)
		{
			int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 68, 0f, -2f, 0, default(Color), 2f);
			Main.dust[d].noGravity = true;
			Main.dust[d].position.X += (float)Main.rand.Next(-50, 51) * 0.05f - 1.5f;
			Main.dust[d].position.Y += (float)Main.rand.Next(-50, 51) * 0.05f - 1.5f;
			if (Main.dust[d].position != ((Entity)((ModProjectile)this).Projectile).Center)
			{
				Main.dust[d].velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(Main.dust[d].position) * 6f;
			}
		}
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand))
		{
			target.AddBuff(ModContent.BuffType<SoulBurn>(), 180, false);
		}
	}
}
