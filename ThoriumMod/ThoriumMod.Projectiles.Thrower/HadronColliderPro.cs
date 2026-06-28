using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Thrower;

public class HadronColliderPro : ThoriumProjectile
{
	private readonly HashSet<int> atomProjectiles = new HashSet<int>();

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		forwardRotation = true;
		rotationOffset = (float)Math.PI / 4f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color * 0.35f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		int type2 = ModContent.ProjectileType<HadronColliderPro2>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile2 = Main.projectile[i];
			if (((Entity)projectile2).active && projectile2.owner == Main.myPlayer && projectile2.type == type2 && atomProjectiles.Contains(((Entity)projectile2).whoAmI))
			{
				projectile2.ai[0] = ((Entity)target).whoAmI;
				projectile2.timeLeft = 300;
				projectile2.NetSync();
			}
		}
	}

	public override void AI()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] > 8f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				int projSister = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<HadronColliderPro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				atomProjectiles.Add(projSister);
			}
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int type2 = ModContent.ProjectileType<HadronColliderPro2>();
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile2 = Main.projectile[i];
				if (((Entity)projectile2).active && projectile2.owner == Main.myPlayer && projectile2.ai[0] == -1f && projectile2.type == type2 && atomProjectiles.Contains(((Entity)projectile2).whoAmI))
				{
					projectile2.timeLeft = 10;
				}
			}
		}
		for (int j = 0; j < 10; j++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, (int)((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f), (int)((float)((Entity)((ModProjectile)this).Projectile).height * 0.5f), 90, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.5f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.5f, 0, default(Color), 1f);
			obj.fadeIn = 1f + Utils.NextFloat(Main.rand) * 0.25f;
			obj.noGravity = true;
		}
	}
}
