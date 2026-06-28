using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class SerpentLightning : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = -1;
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = 1000;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 4;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidThrowing>();
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft % 10 == 0 && ((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			for (int i = ((ModProjectile)this).Projectile.oldPos.Length - 1; i > 0; i--)
			{
				((ModProjectile)this).Projectile.oldPos[i] = ((ModProjectile)this).Projectile.oldPos[i - 1];
			}
			((ModProjectile)this).Projectile.oldPos[0] = ((Entity)((ModProjectile)this).Projectile).Center;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				if ((((ModProjectile)this).Projectile.ai[0] -= 1f) % 10f == 0f && ((ModProjectile)this).Projectile.timeLeft > 30)
				{
					int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(Utils.NextBool(Main.rand, 2) ? ((float)Math.PI / 4f) : (-(float)Math.PI / 4f)), default(Vector2)) * 0.5f, ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, ((ModProjectile)this).Projectile.ai[1], 0f);
					Main.projectile[p].timeLeft = ((ModProjectile)this).Projectile.timeLeft;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(Utils.NextFloat(Main.rand, (float)Math.PI / 4f) * (float)((((ModProjectile)this).Projectile.timeLeft % 20 == 0) ? 1 : (-1)) * 0.5f), default(Vector2));
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			if (((ModProjectile)this).Projectile.ai[1] < (float)(((ModProjectile)this).Projectile.oldPos.Length - 1))
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
			}
			else
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 85)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha += 3;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		float size = ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[0] - Main.screenPosition, (Rectangle?)new Rectangle(31, texture.Height / 2, 10, texture.Height / 2), new Color(55, 255, 0, 0), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[0] - ((ModProjectile)this).Projectile.oldPos[1]) - (float)Math.PI / 2f, new Vector2(5f, 0f), new Vector2(size, 1f), (SpriteEffects)0, 0f);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			if (i > 0 && ((ModProjectile)this).Projectile.oldPos[i] != ((ModProjectile)this).Projectile.oldPos[i - 1] && ((ModProjectile)this).Projectile.oldPos[i] != Vector2.Zero)
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i - 1] - Main.screenPosition, (Rectangle?)new Rectangle(31, texture.Height / 2 - 1, 10, 1), new Color((int)MathHelper.Lerp(55f, 0f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), 255, 0, 0), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]) - (float)Math.PI / 2f, new Vector2(5f, 0f), new Vector2(size, Vector2.Distance(((ModProjectile)this).Projectile.oldPos[i], ((ModProjectile)this).Projectile.oldPos[i - 1])), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}
}
