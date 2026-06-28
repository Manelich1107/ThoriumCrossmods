using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class ElectricChain : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 30;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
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
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.extraUpdates = 4;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
	}

	public override void AI()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft % 2 == 0)
		{
			if (((ModProjectile)this).Projectile.timeLeft % 4 == 0)
			{
				((ModProjectile)this).Projectile.ai[1] = Main.rand.Next(-40, 40);
			}
			else
			{
				((ModProjectile)this).Projectile.ai[1] *= -1f;
			}
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.ai[0] + MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1])), default(Vector2)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		float maxRange = 800f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			if (i != ((Entity)target).whoAmI && Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
			{
				maxRange = ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
				((ModProjectile)this).Projectile.ai[0] = Utils.ToRotation(((Entity)Main.npc[i]).Center + ((Entity)Main.npc[i]).velocity - ((Entity)((ModProjectile)this).Projectile).Center);
			}
		}
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length - 1; k++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[k]) && !Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[k + 1]) && ((ModProjectile)this).Projectile.oldPos[k] != Vector2.Zero && ((ModProjectile)this).Projectile.oldPos[k + 1] != Vector2.Zero)
			{
				Main.EntitySpriteDraw(texture, Vector2.Lerp(((ModProjectile)this).Projectile.oldPos[k], ((ModProjectile)this).Projectile.oldPos[k + 1], 0.5f) - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[k] - ((ModProjectile)this).Projectile.oldPos[k + 1]), Utils.Size(texture) / 2f, new Vector2(Vector2.Distance(((ModProjectile)this).Projectile.oldPos[k], ((ModProjectile)this).Projectile.oldPos[k + 1]), (((ModProjectile)this).Projectile.scale - (float)k * 0.02f) * 1.5f), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}
}
