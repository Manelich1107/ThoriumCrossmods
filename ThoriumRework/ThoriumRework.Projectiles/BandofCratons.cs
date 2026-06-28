using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class BandofCratons : ModProjectile
{
	public override string Texture => "ThoriumRework/Projectiles/EnergySurge";

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 1000;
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
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center;
		for (int i = 0; i < ((ModProjectile)this).Projectile.ai.Length; i++)
		{
			if (((ModProjectile)this).Projectile.ai[i] > 0f)
			{
				Projectile obj = Main.projectile[(int)((ModProjectile)this).Projectile.ai[i] - 1];
				((Entity)obj).velocity = ((Entity)obj).velocity * 0.95f;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		for (int i = 0; i < ((ModProjectile)this).Projectile.ai.Length; i++)
		{
			if (((ModProjectile)this).Projectile.ai[i] > 0f)
			{
				Main.projectile[(int)((ModProjectile)this).Projectile.ai[i] - 1].Kill();
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float scale = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 20f), default(Vector2)).Y * ((ModProjectile)this).Projectile.scale * 0.5f;
		for (int i = 0; i < ((ModProjectile)this).Projectile.ai.Length; i++)
		{
			if (((ModProjectile)this).Projectile.ai[i] > 0f)
			{
				DrawSelf(texture, lightColor, ((Entity)Main.projectile[(int)((ModProjectile)this).Projectile.ai[i] - 1]).Center, scale);
			}
		}
		return false;
	}

	private void DrawSelf(Texture2D texture, Color lightColor, Vector2 endPos, float scale)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Vector2 oldEndPos = endPos;
			Vector2 startPos = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center;
			List<Vector2> arcPoints = new List<Vector2>();
			int arcCount = (int)(Vector2.Distance(startPos, endPos) / 32f);
			for (int i = 1; i < arcCount; i++)
			{
				arcPoints.Add(Vector2.SmoothStep(startPos, endPos, (float)i / (float)arcCount) + Utils.NextVector2Circular(Main.rand, (float)texture.Width, (float)texture.Height) * ((ModProjectile)this).Projectile.scale * 3f);
			}
			lightColor = Color.White;
			for (int j = 0; j < arcPoints.Count; j++)
			{
				Main.EntitySpriteDraw(texture, ((j > 0) ? arcPoints[j - 1] : startPos) - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
			}
			Main.EntitySpriteDraw(texture, oldEndPos - Main.screenPosition, (Rectangle?)null, lightColor, 0f, Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
			for (int k = 0; k < arcPoints.Count; k++)
			{
				if (k > 0)
				{
					startPos = arcPoints[k - 1];
				}
				endPos = ((k >= arcPoints.Count - 1) ? oldEndPos : arcPoints[k]);
				Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
			}
		}
		catch
		{
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
