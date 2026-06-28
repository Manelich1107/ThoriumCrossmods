using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class Mjolnir : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			return ModContent.GetInstance<ItemReworksConfig>().Mjolnir;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = -1;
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
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 15;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("TrueDamage");
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft % 10 == 0 && ((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			for (int i = ((ModProjectile)this).Projectile.oldPos.Length - 1; i > 0; i--)
			{
				((ModProjectile)this).Projectile.oldPos[i] = ((ModProjectile)this).Projectile.oldPos[i - 1];
			}
			((ModProjectile)this).Projectile.oldPos[0] = ((Entity)((ModProjectile)this).Projectile).Center;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				if ((((ModProjectile)this).Projectile.ai[0] -= 1f) % 10f == 0f)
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
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		float size = ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[0] - Main.screenPosition, (Rectangle?)new Rectangle(31, texture.Height / 2, 10, texture.Height / 2), new Color(89, 255, 232, 0), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[0] - ((ModProjectile)this).Projectile.oldPos[1]) - (float)Math.PI / 2f, new Vector2(5f, 0f), new Vector2(size * 0.6f, 1f), (SpriteEffects)0, 0f);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			if (i > 0 && ((ModProjectile)this).Projectile.oldPos[i] != ((ModProjectile)this).Projectile.oldPos[i - 1] && ((ModProjectile)this).Projectile.oldPos[i] != Vector2.Zero)
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i - 1] - Main.screenPosition, (Rectangle?)new Rectangle(31, texture.Height / 2 - 1, 10, 1), new Color(89, 255, 232, 0), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]) - (float)Math.PI / 2f, new Vector2(5f, 0f), new Vector2(size * 0.6f, Vector2.Distance(((ModProjectile)this).Projectile.oldPos[i], ((ModProjectile)this).Projectile.oldPos[i - 1])), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overWiresUI.Add(index);
	}
}
