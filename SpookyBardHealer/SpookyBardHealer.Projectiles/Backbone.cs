using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class Backbone : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
		if (((ModProjectile)this).Projectile.ai[0] == 0f || ((ModProjectile)this).Projectile.ai[0] == 4f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.1f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.99f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.99f;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction / 15f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			return true;
		}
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

	public override void OnKill(int timeLeft)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 3f && timeLeft > 0)
		{
			Vector2 oldCenter = ((Entity)((ModProjectile)this).Projectile).Center;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).Size = ((Entity)projectile).Size * 5f;
			((Entity)((ModProjectile)this).Projectile).Center = oldCenter;
			((ModProjectile)this).Projectile.Damage();
			for (int i = 0; i < 66; i++)
			{
				Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 24f, 24f) * ((ModProjectile)this).Projectile.scale, 5, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale);
				obj.velocity = Utils.NextVector2Circular(Main.rand, 16f, 16f);
				obj.noGravity = true;
				obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale + 2f;
			}
		}
		else
		{
			for (int j = 0; j < 11; j++)
			{
				Dust obj2 = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 8f, 8f) * ((ModProjectile)this).Projectile.scale, 5, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale);
				obj2.velocity = Utils.NextVector2Circular(Main.rand, 8f, 8f);
				obj2.noGravity = true;
				obj2.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale + 1f;
			}
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f || ((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			float maxRange = 320f;
			int who = -1;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (((Entity)target).whoAmI != ((Entity)npc).whoAmI && npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)npc).Center) < maxRange)
				{
					maxRange = ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					who = ((Entity)npc).whoAmI;
				}
			}
			if (who >= 0)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)Main.npc[who]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 4f)
		{
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.Y))
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X *= -1f;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y *= -1f;
			}
		}
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor * MathHelper.Lerp(0.2f, 0f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), ((ModProjectile)this).Projectile.oldRot[i], new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
