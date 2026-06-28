using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SOTSBardHealer.Projectiles;

public class AbsoLute : BardProjectile
{
	public override string Texture => "SOTSBardHealer/Projectiles/VibrantResonator";

	public override string GlowTexture => "SOTSBardHealer/Projectiles/SlashThin";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 13;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				4,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 25;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((ModProjectile)this).Projectile.ai[1] < 5f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
		}
		if (((ModProjectile)this).Projectile.ai[2] == -1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.94f;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && !(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 1f) && !(((ModProjectile)this).Projectile.ai[2] >= 0f))
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * ((ModProjectile)this).Projectile.ai[0];
			((ModProjectile)this).Projectile.ai[0] = 0f;
			((ModProjectile)this).Projectile.ai[1] = 0f;
			((ModProjectile)this).Projectile.ai[2] = 0f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[2] >= 0f)
		{
			((ModProjectile)this).Projectile.ai[2] += 1f;
		}
		if (((ModProjectile)this).Projectile.ai[2] < (float)(4 + Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().bardBounceBonus))
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
			return false;
		}
		return true;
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

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		float fadeOut = MathHelper.Min(1f, (float)((ModProjectile)this).Projectile.timeLeft / 20f);
		Color[] blue = (Color[])(object)new Color[2]
		{
			new Color(198, 249, 251, 255),
			new Color(134, 109, 231, 255)
		};
		Color[] pink = (Color[])(object)new Color[2]
		{
			new Color(255, 221, 233, 255),
			new Color(227, 81, 171, 255)
		};
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			double helixness = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + i) * (float)Math.PI / 5f);
			if (!(helixness >= 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[i], default(Vector2)) * (float)(helixness * 12.0) * ((float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (Rectangle?)null, Color.Lerp(blue[0], blue[1], (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
			}
		}
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				double helixness2 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + j) * (float)Math.PI / 5f);
				if (!(helixness2 >= 0.0))
				{
					Vector2 offset2 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[j], default(Vector2)) * (float)(helixness2 * 12.0) * ((float)j / (float)((ModProjectile)this).Projectile.oldPos.Length);
					Vector2 offset3 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[j - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + j - 1) * (float)Math.PI / 5f) * 12.0) * ((float)(j - 1) / (float)((ModProjectile)this).Projectile.oldPos.Length);
					Vector2 trueLength = ((ModProjectile)this).Projectile.oldPos[j - 1] + offset3 - (((ModProjectile)this).Projectile.oldPos[j] + offset2);
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[j] + offset + offset2, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), Color.Lerp(blue[0], blue[1], ((float)j - 0.5f) / (float)((ModProjectile)this).Projectile.oldPos.Length), Utils.ToRotation(trueLength) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, ((float)j - 0.5f) / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + offset + Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[k], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + k) * (float)Math.PI / 5f) * 12.0) * ((float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (Rectangle?)null, Color.Lerp(pink[0], pink[1], (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		for (int l = 1; l < ((ModProjectile)this).Projectile.oldPos.Length; l++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[l]) && ((ModProjectile)this).Projectile.oldPos[l] != Vector2.Zero)
			{
				Vector2 offset4 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + l) * (float)Math.PI / 5f) * 12.0) * ((float)l / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Vector2 offset5 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + l - 1) * (float)Math.PI / 5f) * 12.0) * ((float)(l - 1) / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Vector2 trueLength2 = ((ModProjectile)this).Projectile.oldPos[l - 1] + offset5 - (((ModProjectile)this).Projectile.oldPos[l] + offset4);
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[l] + offset + offset4, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), Color.Lerp(pink[0], pink[1], ((float)l - 0.5f) / (float)((ModProjectile)this).Projectile.oldPos.Length), Utils.ToRotation(trueLength2) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength2)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, ((float)l - 0.5f) / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		for (int m = 0; m < ((ModProjectile)this).Projectile.oldPos.Length; m++)
		{
			double helixness3 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + m) * (float)Math.PI / 5f);
			if (!(helixness3 < 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[m] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[m], default(Vector2)) * (float)(helixness3 * 12.0) * ((float)m / (float)((ModProjectile)this).Projectile.oldPos.Length), (Rectangle?)null, Color.Lerp(blue[0], blue[1], (float)m / (float)((ModProjectile)this).Projectile.oldPos.Length), 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)m / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
			}
		}
		for (int n = 1; n < ((ModProjectile)this).Projectile.oldPos.Length; n++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[n]) && ((ModProjectile)this).Projectile.oldPos[n] != Vector2.Zero)
			{
				double helixness4 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + n) * (float)Math.PI / 5f);
				if (!(helixness4 < 0.0))
				{
					Vector2 offset6 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[n], default(Vector2)) * (float)(helixness4 * 12.0) * ((float)n / (float)((ModProjectile)this).Projectile.oldPos.Length);
					Vector2 offset7 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[n - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + n - 1) * (float)Math.PI / 5f) * 12.0) * ((float)(n - 1) / (float)((ModProjectile)this).Projectile.oldPos.Length);
					Vector2 trueLength3 = ((ModProjectile)this).Projectile.oldPos[n - 1] + offset7 - (((ModProjectile)this).Projectile.oldPos[n] + offset6);
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[n] + offset + offset6, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), Color.Lerp(blue[0], blue[1], ((float)n - 0.5f) / (float)((ModProjectile)this).Projectile.oldPos.Length), Utils.ToRotation(trueLength3) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength3)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, ((float)n - 0.5f) / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[2] == -1f)
		{
			return false;
		}
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (float)texture.Width / 2f - Main.screenPosition;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		float velocity = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		Texture2D obj = texture;
		Color val = pink[1];
		((Color)(ref val)).A = 0;
		Main.EntitySpriteDraw(obj, position, (Rectangle?)null, val * 0.2f * ((ModProjectile)this).Projectile.ai[1] * fadeOut, Utils.ToRotation(-((Entity)((ModProjectile)this).Projectile).velocity), new Vector2(0f, (float)(texture.Height / 2)), ((ModProjectile)this).Projectile.scale * new Vector2(velocity * 0.09f, 0.2f), (SpriteEffects)0, 0f);
		Texture2D obj2 = texture;
		val = blue[1];
		((Color)(ref val)).A = 0;
		Main.EntitySpriteDraw(obj2, position, (Rectangle?)null, val * 0.2f * ((ModProjectile)this).Projectile.ai[1] * fadeOut, Utils.ToRotation(-((Entity)((ModProjectile)this).Projectile).velocity), new Vector2(0f, (float)(texture.Height / 2)), ((ModProjectile)this).Projectile.scale * new Vector2(velocity * 0.06f, 0.1f), (SpriteEffects)0, 0f);
		return false;
	}
}
