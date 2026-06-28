using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SpookyBardHealer.Projectiles;

public class SubclavianTrumpet : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 20;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * ((Vector2)(ref oldVelocity)).Length();
		return false;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Item[] inventory = Main.player[((ModProjectile)this).Projectile.owner].inventory;
		for (int i = 0; i < inventory.Length; i++)
		{
			if (inventory[i].ModItem is global::SpookyBardHealer.Items.Sclerinet modItem)
			{
				modItem.empowered = true;
				break;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_0917: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_095d: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		Color blue = default(Color);
		((Color)(ref blue))._002Ector(141, 128, 249, 255);
		Color red = default(Color);
		((Color)(ref red))._002Ector(225, 49, 24, 255);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			double helixness = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + i) * (float)Math.PI / 10f);
			if (!(helixness >= 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[i], default(Vector2)) * (float)(12.0 - Math.Abs(helixness) * 24.0), (Rectangle?)null, blue, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.4f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
			}
		}
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				double helixness2 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + j) * (float)Math.PI / 10f);
				if (!(helixness2 >= 0.0))
				{
					Vector2 offset2 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[j], default(Vector2)) * (float)(12.0 - Math.Abs(helixness2) * 24.0);
					Vector2 offset3 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[j - 1], default(Vector2)) * (float)(12.0 - Math.Abs(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + j - 1) * (float)Math.PI / 10f)) * 24.0);
					Vector2 trueLength = ((ModProjectile)this).Projectile.oldPos[j - 1] + offset3 - (((ModProjectile)this).Projectile.oldPos[j] + offset2);
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[j] + offset + offset2, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), blue, Utils.ToRotation(trueLength) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength)).Length(), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.4f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + offset + Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[k], default(Vector2)) * (float)(12.0 - Math.Abs(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + k) * (float)Math.PI / 10f)) * 24.0), (Rectangle?)null, red, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.4f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		for (int l = 1; l < ((ModProjectile)this).Projectile.oldPos.Length; l++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[l]) && ((ModProjectile)this).Projectile.oldPos[l] != Vector2.Zero)
			{
				Vector2 offset4 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l], default(Vector2)) * (float)(12.0 - Math.Abs(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + l) * (float)Math.PI / 10f)) * 24.0);
				Vector2 offset5 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l - 1], default(Vector2)) * (float)(12.0 - Math.Abs(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + l - 1) * (float)Math.PI / 10f)) * 24.0);
				Vector2 trueLength2 = ((ModProjectile)this).Projectile.oldPos[l - 1] + offset5 - (((ModProjectile)this).Projectile.oldPos[l] + offset4);
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[l] + offset + offset4, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), red, Utils.ToRotation(trueLength2) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength2)).Length(), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.4f, 0.1f, (float)l / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		for (int m = 0; m < ((ModProjectile)this).Projectile.oldPos.Length; m++)
		{
			double helixness3 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + m) * (float)Math.PI / 10f);
			if (!(helixness3 < 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[m] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[m], default(Vector2)) * (float)(12.0 - Math.Abs(helixness3) * 24.0), (Rectangle?)null, blue, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.4f, 0.1f, (float)m / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
			}
		}
		for (int n = 1; n < ((ModProjectile)this).Projectile.oldPos.Length; n++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[n]) && ((ModProjectile)this).Projectile.oldPos[n] != Vector2.Zero)
			{
				double helixness4 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + n) * (float)Math.PI / 10f);
				if (!(helixness4 < 0.0))
				{
					Vector2 offset6 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[n], default(Vector2)) * (float)(12.0 - Math.Abs(helixness4) * 24.0);
					Vector2 offset7 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[n - 1], default(Vector2)) * (float)(12.0 - Math.Abs(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + n - 1) * (float)Math.PI / 10f)) * 24.0);
					Vector2 trueLength3 = ((ModProjectile)this).Projectile.oldPos[n - 1] + offset7 - (((ModProjectile)this).Projectile.oldPos[n] + offset6);
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[n] + offset + offset6, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), blue, Utils.ToRotation(trueLength3) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength3)).Length(), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.4f, 0.1f, (float)n / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		return false;
	}
}
