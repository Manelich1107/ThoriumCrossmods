using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class GroomsGift : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Projectiles/WhiteBall";

	public override string GlowTexture => "Redemption/Textures/WhiteFlare";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 6;
		((Entity)((ModProjectile)this).Projectile).height = 6;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override void AI()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.ai[0] = -1f;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.34f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.96f;
			return;
		}
		if (((ModProjectile)this).Projectile.ai[0] < 0f && ((ModProjectile)this).Projectile.timeLeft > 10)
		{
			((ModProjectile)this).Projectile.timeLeft = 10;
			return;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 10)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0f;
			return;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.ToRadians(MathHelper.SmoothStep(((ModProjectile)this).Projectile.ai[1], ((ModProjectile)this).Projectile.ai[2], (float)((ModProjectile)this).Projectile.timeLeft / 300f)), default(Vector2)), (double)(Utils.RotatedBy(Vector2.UnitX, (double)(MathHelper.ToRadians((float)((Entity)((ModProjectile)this).Projectile).whoAmI) + (float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 60f), default(Vector2)).Y * 0.001f), default(Vector2));
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		float maxRange = 320f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
			{
				maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
				((ModProjectile)this).Projectile.ai[0] = i + 1;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.ai[2] = 0f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ai[0] = -1f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ai[0] = -1f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		lightColor = new Color(117, 10, 47, 255);
		float size = ((ModProjectile)this).Projectile.scale * MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 10f) / 10f;
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset, (Rectangle?)null, Color.Lerp(lightColor, new Color(94, 53, 104, 255), (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) * 2f, 0f, Utils.Size(texture) * 0.5f, size * MathHelper.Lerp(0.5f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		Vector2 val5;
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				Texture2D obj = texture;
				Vector2 val = ((ModProjectile)this).Projectile.oldPos[j] + offset;
				Rectangle? val2 = new Rectangle(texture.Width / 2, 0, 1, texture.Height);
				Color val3 = Color.Lerp(lightColor, new Color(94, 53, 104, 255), (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length) * 2f;
				float num = Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[j] - ((ModProjectile)this).Projectile.oldPos[j - 1]);
				Vector2 val4 = new Vector2(2f, (float)texture.Height) * 0.5f;
				val5 = ((ModProjectile)this).Projectile.oldPos[j - 1] - ((ModProjectile)this).Projectile.oldPos[j];
				Main.EntitySpriteDraw(obj, val, val2, val3, num, val4, new Vector2(((Vector2)(ref val5)).Length(), size * MathHelper.Lerp(0.5f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("Redemption/Textures/WhiteGlow", (AssetRequestMode)2);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + offset, (Rectangle?)null, Color.Lerp(new Color(117, 10, 47, 0), new Color(94, 53, 104, 0), (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * 0.2f, 0f, Utils.Size(texture) * 0.5f, size * MathHelper.Lerp(0.5f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		lightColor *= MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 10f) / 10f;
		((Color)(ref lightColor)).A = 0;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		float num2 = size;
		Vector2 unitY = Vector2.UnitY;
		double num3 = Main.GlobalTimeWrappedHourly * (float)Math.PI;
		val5 = default(Vector2);
		size = num2 + Utils.RotatedBy(unitY, num3, val5).X * size * 0.1f;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * 2f, 0f, Utils.Size(texture) * 0.5f, size * 1.1f, (SpriteEffects)0, 0f);
		return false;
	}
}
