using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MacroBardHealer.Projectiles;

public class AsclepiteOrb : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
			((ModProjectile)this).Projectile.timeLeft = 30;
		}
		return false;
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		float maxRange = 180f;
		int playerToHeal = -1;
		if (((ModProjectile)this).Projectile.timeLeft >= 30)
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player player = enumerator.Current;
				if (player.team != Main.player[((ModProjectile)this).Projectile.owner].team)
				{
					continue;
				}
				Rectangle hitbox = ((Entity)player).Hitbox;
				if (!((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox))
				{
					if (((Entity)player).whoAmI != ((ModProjectile)this).Projectile.owner && ((Entity)player).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)player).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						playerToHeal = ((Entity)player).whoAmI;
					}
				}
				else if (((ModProjectile)this).Projectile.timeLeft >= 30 && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], player, 5, 180))
				{
					((ModProjectile)this).Projectile.timeLeft = 30;
				}
			}
		}
		if ((((ModProjectile)this).Projectile.timeLeft < 30 || ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < 4f) && playerToHeal < 0)
		{
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				((ModProjectile)this).Projectile.ai[0] = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
			}
			if (playerToHeal >= 0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)Main.player[playerToHeal]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 16f;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.Sign(((ModProjectile)this).Projectile.ai[0]) * ((float)Math.PI / 4f) * 0.6f), default(Vector2)) * 0.01f;
			}
		}
		else
		{
			if (playerToHeal >= 0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)Main.player[playerToHeal]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 5f;
			}
			else
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
			}
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.09470589f, 0.26764706f, 0.2937255f);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		float fadeOut = MathHelper.Min(1f, (float)((ModProjectile)this).Projectile.timeLeft / 30f);
		Color val = Color.Cyan;
		((Color)(ref val)).A = 0;
		Color blue = val;
		val = Color.Aquamarine;
		((Color)(ref val)).A = 0;
		Color green = val;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			double helixness = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + i) * (float)Math.PI / 5f);
			if (!(helixness >= 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[i], default(Vector2)) * (float)(helixness * 12.0), (Rectangle?)null, blue, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
			}
		}
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				double helixness2 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + j) * (float)Math.PI / 5f);
				if (!(helixness2 >= 0.0))
				{
					Vector2 offset2 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[j], default(Vector2)) * (float)(helixness2 * 12.0);
					Vector2 offset3 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[j - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + j - 1) * (float)Math.PI / 5f) * 12.0);
					Vector2 trueLength = ((ModProjectile)this).Projectile.oldPos[j - 1] + offset3 - (((ModProjectile)this).Projectile.oldPos[j] + offset2);
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[j] + offset + offset2, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), blue, Utils.ToRotation(trueLength) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + offset + Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[k], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + k) * (float)Math.PI / 5f) * 12.0), (Rectangle?)null, green, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		for (int l = 1; l < ((ModProjectile)this).Projectile.oldPos.Length; l++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[l]) && ((ModProjectile)this).Projectile.oldPos[l] != Vector2.Zero)
			{
				Vector2 offset4 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + l) * (float)Math.PI / 5f) * 12.0);
				Vector2 offset5 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + l - 1) * (float)Math.PI / 5f) * 12.0);
				Vector2 trueLength2 = ((ModProjectile)this).Projectile.oldPos[l - 1] + offset5 - (((ModProjectile)this).Projectile.oldPos[l] + offset4);
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[l] + offset + offset4, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), green, Utils.ToRotation(trueLength2) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength2)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)l / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		for (int m = 0; m < ((ModProjectile)this).Projectile.oldPos.Length; m++)
		{
			double helixness3 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + m) * (float)Math.PI / 5f);
			if (!(helixness3 < 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[m] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[m], default(Vector2)) * (float)(helixness3 * 12.0), (Rectangle?)null, blue, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)m / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
			}
		}
		for (int n = 1; n < ((ModProjectile)this).Projectile.oldPos.Length; n++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[n]) && ((ModProjectile)this).Projectile.oldPos[n] != Vector2.Zero)
			{
				double helixness4 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + n) * (float)Math.PI / 5f);
				if (!(helixness4 < 0.0))
				{
					Vector2 offset6 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[n], default(Vector2)) * (float)(helixness4 * 12.0);
					Vector2 offset7 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[n - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + n - 1) * (float)Math.PI / 5f) * 12.0);
					Vector2 trueLength3 = ((ModProjectile)this).Projectile.oldPos[n - 1] + offset7 - (((ModProjectile)this).Projectile.oldPos[n] + offset6);
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[n] + offset + offset6, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), blue, Utils.ToRotation(trueLength3) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength3)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)n / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		return false;
	}
}
