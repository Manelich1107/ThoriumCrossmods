using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SOTSBardHealer.Projectiles;

public class DualStylophonePro : BardProjectile
{
	public override string Texture => "SOTSBardHealer/Projectiles/DualStylophone";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 7;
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

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidSymphonic>();
	}

	public override void AI()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 20)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
		}
		else if (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height) && ((ModProjectile)this).Projectile.timeLeft % 20 == 0)
		{
			((ModProjectile)this).Projectile.timeLeft = 20;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_093f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("SOTSBardHealer/Projectiles/VibrantResonator", (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		float fadeOut = MathHelper.Min(1f, (float)((ModProjectile)this).Projectile.timeLeft / 20f);
		Color blue = default(Color);
		((Color)(ref blue))._002Ector(79, 174, 236, 255);
		Color green = default(Color);
		((Color)(ref green))._002Ector(181, 220, 97, 255);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			double helixness = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + i) * (float)Math.PI / 5f);
			if (!(helixness >= 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[i], default(Vector2)) * (float)(helixness * 12.0) * ((float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (Rectangle?)null, blue, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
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
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[j] + offset + offset2, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), blue, Utils.ToRotation(trueLength) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + offset + Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[k], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + k) * (float)Math.PI / 5f) * 12.0) * ((float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (Rectangle?)null, green, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		for (int l = 1; l < ((ModProjectile)this).Projectile.oldPos.Length; l++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[l]) && ((ModProjectile)this).Projectile.oldPos[l] != Vector2.Zero)
			{
				Vector2 offset4 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + l) * (float)Math.PI / 5f) * 12.0) * ((float)l / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Vector2 offset5 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + l - 1) * (float)Math.PI / 5f) * 12.0) * ((float)(l - 1) / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Vector2 trueLength2 = ((ModProjectile)this).Projectile.oldPos[l - 1] + offset5 - (((ModProjectile)this).Projectile.oldPos[l] + offset4);
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[l] + offset + offset4, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), green, Utils.ToRotation(trueLength2) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength2)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)l / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		for (int m = 0; m < ((ModProjectile)this).Projectile.oldPos.Length; m++)
		{
			double helixness3 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + ((Entity)((ModProjectile)this).Projectile).whoAmI + m) * (float)Math.PI / 5f);
			if (!(helixness3 < 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[m] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[m], default(Vector2)) * (float)(helixness3 * 12.0) * ((float)m / (float)((ModProjectile)this).Projectile.oldPos.Length), (Rectangle?)null, blue, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)m / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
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
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[n] + offset + offset6, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), blue, Utils.ToRotation(trueLength3) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength3)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)n / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		SpriteEffects spriteEffects = (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection <= 0) ? 2 : 0);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity * fadeOut, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width - (float)texture.Height * 0.5f, (float)texture.Height * 0.5f), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity * fadeOut, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width - (float)texture.Height * 0.5f, (float)texture.Height * 0.5f), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		return false;
	}
}
