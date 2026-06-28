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

namespace ThoriumRework.Projectiles;

public class GrandThunder : ModProjectile
{
	private List<Vector2> arcPoints;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().bird;
	}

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
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.MaxUpdates = (((ModProjectile)this).Projectile.timeLeft = 180);
	}

	public override void AI()
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected O, but got Unknown
		if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((ModProjectile)this).Projectile.localAI[1] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = ((Entity)((ModProjectile)this).Projectile).Center.X;
			((ModProjectile)this).Projectile.localAI[1] = ((Entity)((ModProjectile)this).Projectile).Center.Y;
			if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.UnitY;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 8f;
			Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), 6f, 2f, 4, 160f, "Grand Thunder Strike"));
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
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			for (int i = 0; i < 10; i++)
			{
				Vector2 dustVelocity = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height);
				dustVelocity.Y -= ((Entity)((ModProjectile)this).Projectile).height;
				dustVelocity.Y *= 0.5f;
				Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + dustVelocity, 226, (Vector2?)dustVelocity, 128, default(Color), ((ModProjectile)this).Projectile.scale * 1.1f);
			}
		}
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
			Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - ((Entity)((ModProjectile)this).Projectile).Center), 6f, 2f, 4, 160f, "Grand Thunder Strike"));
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
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] <= 0f)
		{
			return false;
		}
		Vector2 startPos = default(Vector2);
		((Vector2)(ref startPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		Vector2 endPos = ((Entity)((ModProjectile)this).Projectile).Center;
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		float scale = Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.ai[0] / (20f * (float)((ModProjectile)this).Projectile.MaxUpdates) * (float)Math.PI), default(Vector2)).Y * ((ModProjectile)this).Projectile.scale * 0.4f;
		int arcCount = (int)(Vector2.Distance(startPos, endPos) / 32f);
		if (((ModProjectile)this).Projectile.ai[0] == 10f * (float)((ModProjectile)this).Projectile.MaxUpdates)
		{
			arcPoints = null;
		}
		if (arcPoints == null)
		{
			arcPoints = new List<Vector2>();
			for (int i = 1; i < arcCount; i++)
			{
				arcPoints.Add(Vector2.SmoothStep(startPos, endPos, (float)i / (float)arcCount) + ((i > 1) ? 10f : 0f) * Utils.NextVector2Circular(Main.rand, (float)texture.Width, (float)texture.Height / 2f) / 5f);
			}
		}
		lightColor = Color.White;
		float progress = ((ModProjectile)this).Projectile.ai[0] / (float)((ModProjectile)this).Projectile.MaxUpdates * 3f;
		for (int j = 0; j < arcPoints.Count; j++)
		{
			if ((float)(arcPoints.Count - j) + progress >= 20f)
			{
				if (j > 0)
				{
					startPos = arcPoints[j - 1];
				}
				Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
			}
		}
		if (progress >= 20f)
		{
			Main.EntitySpriteDraw(texture, endPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		}
		((Vector2)(ref startPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		for (int k = 0; k < arcPoints.Count; k++)
		{
			if ((float)(arcPoints.Count - k) + progress - 1f >= 20f)
			{
				if (k > 0)
				{
					startPos = arcPoints[k - 1];
				}
				endPos = ((k >= arcPoints.Count - 1) ? ((Entity)((ModProjectile)this).Projectile).Center : arcPoints[k]);
				Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
			}
		}
		((Vector2)(ref startPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		texture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/GrandThunderBirdCloud", (AssetRequestMode)2).Value;
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 15)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 3;
		Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 6 * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / 6), lightColor * ((((ModProjectile)this).Projectile.ai[0] >= 10f * (float)((ModProjectile)this).Projectile.MaxUpdates) ? MathHelper.Min(scale * 3f, 1f) : 1f), 0f, new Vector2((float)texture.Width, (float)(texture.Height / 6)) / 2f, ((ModProjectile)this).Projectile.scale * 1.25f, (SpriteEffects)0, 0f);
		texture = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Flash", (AssetRequestMode)2).Value;
		lightColor = new Color(15, 15, 15, 0) * Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.ai[0] / (20f * (float)((ModProjectile)this).Projectile.MaxUpdates) * ((ModProjectile)this).Projectile.ai[0] / (20f * (float)((ModProjectile)this).Projectile.MaxUpdates) * (float)Math.PI), default(Vector2)).Y * ModContent.GetInstance<ReworkConfig>().flash;
		Main.EntitySpriteDraw(texture, Vector2.Zero, (Rectangle?)null, lightColor, 0f, Vector2.Zero, Utils.ToVector2(Main.ScreenSize), (SpriteEffects)0, 0f);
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
