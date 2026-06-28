using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class RendingJolt : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Projectiles/Lightning_Small";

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
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f || ((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center;
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color val = new Color(0, 160, 170);
		Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
		((ModProjectile)this).Projectile.Damage();
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center;
		Vector2 center2 = ((Entity)((ModProjectile)this).Projectile).Center;
		val = new Color(0, 160, 170);
		Lighting.AddLight(center2, ((Color)(ref val)).ToVector3());
		((ModProjectile)this).Projectile.Damage();
		((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center, ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center, 0.5f);
		Vector2 center3 = ((Entity)((ModProjectile)this).Projectile).Center;
		val = new Color(0, 160, 170);
		Lighting.AddLight(center3, ((Color)(ref val)).ToVector3());
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] <= 0f)
		{
			return false;
		}
		Vector2 startPos = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center;
		Vector2 endPos = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float scale = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 20f), default(Vector2)).Y * ((ModProjectile)this).Projectile.scale * 0.5f;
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
		Main.EntitySpriteDraw(texture, endPos - Main.screenPosition, (Rectangle?)null, lightColor, 0f, Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		for (int k = 0; k < arcPoints.Count; k++)
		{
			if (k > 0)
			{
				startPos = arcPoints[k - 1];
			}
			endPos = ((k >= arcPoints.Count - 1) ? ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center : arcPoints[k]);
			Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
		}
		return false;
	}
}
