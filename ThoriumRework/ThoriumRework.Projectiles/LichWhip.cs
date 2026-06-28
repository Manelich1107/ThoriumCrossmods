using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumRework.Buffs;

namespace ThoriumRework.Projectiles;

public class LichWhip : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Sets.IsAWhip[((ModProjectile)this).Type] = true;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DefaultToWhip();
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override bool PreAI()
	{
		if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			return true;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f && ((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			((ModProjectile)this).Projectile.ai[0] = (float)(Main.player[((ModProjectile)this).Projectile.owner].itemAnimationMax * ((ModProjectile)this).Projectile.MaxUpdates) - 1f;
			return false;
		}
		float swingTime = ((ModProjectile)this).Projectile.ai[0] / (float)(Main.player[((ModProjectile)this).Projectile.owner].itemAnimationMax * ((ModProjectile)this).Projectile.MaxUpdates);
		swingTime = MathHelper.Lerp(0f, 2f, MathHelper.Lerp(1f, 0f, swingTime * swingTime * swingTime));
		if ((((ModProjectile)this).Projectile.ai[0] -= 1f) <= 0f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((ModProjectile)this).Projectile.ai[0] -= swingTime;
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<global::ThoriumRework.Buffs.SoulBleed>(), damageDone, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		List<Vector2> list = new List<Vector2>();
		Projectile.FillWhipControlPoints(((ModProjectile)this).Projectile, list);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Rectangle rectangle = Utils.Frame(texture, 1, 5, 0, 0, 0, 0);
		Vector2 vector = list[0];
		for (int i = 0; i < list.Count - 1; i++)
		{
			if (i != 19)
			{
				rectangle.Y = rectangle.Height * Main.rand.Next(1, 4);
			}
			else
			{
				rectangle.Y = rectangle.Height * 4;
			}
			Vector2 stretchTo = list[i + 1] - list[i];
			if (i > 0)
			{
				Main.EntitySpriteDraw(texture, vector + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) - Main.screenPosition, (Rectangle?)rectangle, Color.White * 0.95f, Utils.ToRotation(stretchTo) - (float)Math.PI / 2f, new Vector2((float)(rectangle.Width / 2), 2f), new Vector2(((ModProjectile)this).Projectile.scale, (((Vector2)(ref stretchTo)).Length() + 2f) / (float)rectangle.Height), (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 1 : 0), 0f);
				vector += stretchTo;
			}
			else
			{
				vector += Vector2.Normalize(stretchTo) * (float)rectangle.Height;
			}
		}
		rectangle.Y = 0;
		if (Main.player[((ModProjectile)this).Projectile.owner].heldProj == ((Entity)((ModProjectile)this).Projectile).whoAmI)
		{
			Main.EntitySpriteDraw(texture, list[0] - Main.screenPosition, (Rectangle?)rectangle, lightColor, Utils.ToRotation(list[1] - list[0]) - (float)Math.PI / 2f, new Vector2((float)(rectangle.Width / 2), 2f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override bool PreDrawExtras()
	{
		return false;
	}
}
