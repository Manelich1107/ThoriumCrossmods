using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class LightStrike : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Projectiles/HolyBall";

	public override string GlowTexture => "ThoriumMod/Projectiles/Boss/GrandThunderBirdCloud";

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 1200;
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
				8,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("TrueDamage");
		((ModProjectile)this).Projectile.MaxUpdates = (((ModProjectile)this).Projectile.timeLeft = 180);
	}

	public override void AI()
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((ModProjectile)this).Projectile.localAI[1] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = ((Entity)((ModProjectile)this).Projectile).Center.X;
			((ModProjectile)this).Projectile.localAI[1] = ((Entity)((ModProjectile)this).Projectile).Center.Y;
			if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.UnitY;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 8f;
			Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), 6f, 8f, 20, 1200f, "Light Strike"));
			SoundStyle val = default(SoundStyle);
			((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/GrandZapNoise", (SoundType)0);
			((SoundStyle)(ref val)).Pitch = -0.3f;
			((SoundStyle)(ref val)).MaxInstances = 5;
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (!(((ModProjectile)this).Projectile.ai[0] > 0f) && (((ModProjectile)this).Projectile.timeLeft > 2 || ((ModProjectile)this).Projectile.ai[0] != 0f))
		{
			return;
		}
		((ModProjectile)this).Projectile.extraUpdates = 0;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		if (((ModProjectile)this).Projectile.ai[0] < 20f * (float)((ModProjectile)this).Projectile.MaxUpdates)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).active = false;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - ((Entity)((ModProjectile)this).Projectile).Center), 6f, 8f, 20, 1200f, "Grand Thunder Strike"));
		}
		if (((ModProjectile)this).Projectile.ai[0] >= 6f * (float)((ModProjectile)this).Projectile.MaxUpdates && ((ModProjectile)this).Projectile.ai[0] <= 10f * (float)((ModProjectile)this).Projectile.MaxUpdates)
		{
			for (int i = 0; i < 10; i++)
			{
				Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 159, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 125, default(Color), 1f)].noGravity = true;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] <= 0f)
		{
			return false;
		}
		Vector2 startPos = default(Vector2);
		((Vector2)(ref startPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		Vector2 endPos = ((Entity)((ModProjectile)this).Projectile).Center;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float scale = Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.ai[0] / (20f * (float)((ModProjectile)this).Projectile.MaxUpdates) * (float)Math.PI), default(Vector2)).Y * ((ModProjectile)this).Projectile.scale * 0.65f;
		List<Vector2> arcPoints = new List<Vector2>();
		int arcCount = (int)(Vector2.Distance(startPos, endPos) / 32f);
		for (int i = 1; i < arcCount; i++)
		{
			arcPoints.Add(Vector2.SmoothStep(startPos, endPos, (float)i / (float)arcCount) + ((i > 1) ? (scale * 5f) : 0f) * Utils.NextVector2Circular(Main.rand, (float)texture.Width, (float)texture.Height) / 2f);
		}
		lightColor = Color.White;
		for (int j = 0; j < arcPoints.Count; j++)
		{
			if (j > 0)
			{
				startPos = arcPoints[j - 1];
			}
			Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, endPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		((Vector2)(ref startPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		for (int k = 0; k < arcPoints.Count; k++)
		{
			if (k > 0)
			{
				startPos = arcPoints[k - 1];
			}
			endPos = ((k >= arcPoints.Count - 1) ? ((Entity)((ModProjectile)this).Projectile).Center : arcPoints[k]);
			Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
		}
		((Vector2)(ref startPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 15)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 3;
		Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 6 * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / 6), lightColor * MathHelper.Min(scale * 3f, 1f), 0f, new Vector2((float)texture.Width, (float)(texture.Height / 6)) / 2f, ((ModProjectile)this).Projectile.scale * 1.25f, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.extraUpdates = 0;
		((ModProjectile)this).Projectile.tileCollide = false;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + oldVelocity;
		return false;
	}
}
