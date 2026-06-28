using System;
using System.Collections.Generic;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class CherubimRift : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 1000;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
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
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.ArmorPenetration = 75;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
	}

	public override void AI()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Expected O, but got Unknown
		if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((ModProjectile)this).Projectile.localAI[1] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = ((Entity)((ModProjectile)this).Projectile).Center.X;
			((ModProjectile)this).Projectile.localAI[1] = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.timeLeft == 30)
		{
			((ModProjectile)this).Projectile.ai[0] = Vector2.Distance(new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]), ((Entity)((ModProjectile)this).Projectile).Center);
			((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]), ((Entity)((ModProjectile)this).Projectile).Center, 0.5f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.timeLeft < 30)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.timeLeft % 6 == 0)
			{
				int p = Projectile.NewProjectile(Main.player[((ModProjectile)this).Projectile.owner].GetSource_ItemUse(Main.player[((ModProjectile)this).Projectile.owner].HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * (float)Main.rand.Next(-65, 66) * 0.1f, Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(Utils.NextFloat(Main.rand, (float)Math.PI / 2f) - (float)Math.PI / 4f + (float)Math.PI / 2f), default(Vector2)) * (Utils.NextBool(Main.rand, 2) ? 0.3f : (-0.3f)), ModContent.ProjectileType<CherubimBeam>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			float rotation;
			for (rotation = (float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 30f - ((ModProjectile)this).Projectile.rotation + Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f); rotation > (float)Math.PI; rotation -= (float)Math.PI * 2f)
			{
			}
			for (; rotation < -(float)Math.PI; rotation += (float)Math.PI * 2f)
			{
			}
			GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * (float)Main.rand.Next(-30, 31) * 0.1f, Utils.NextVector2Circular(Main.rand, ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length(), ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length()), Main.hslToRgb(Math.Abs(rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * 0.7f, 15, Utils.NextFloat(Main.rand, 0.4f, 0.7f) * ((ModProjectile)this).Projectile.scale * 0.8f, 0.8f, Utils.NextFloat(Main.rand, -0.03f, 0.03f), true, 0.01f, true, false), false, (GeneralDrawLayer?)null);
		}
		else if (((ModProjectile)this).Projectile.timeLeft == 30)
		{
			SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("MiracleBlight").Type, 240, false);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * ((ModProjectile)this).Projectile.ai[0] * 0.4f, ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * ((ModProjectile)this).Projectile.ai[0] * 0.4f, Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 30f), default(Vector2)).Y * (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale, ref point);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft > 30)
		{
			return false;
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float rotation;
		for (rotation = (float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 30f - ((ModProjectile)this).Projectile.rotation + Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f); rotation > (float)Math.PI; rotation -= (float)Math.PI * 2f)
		{
		}
		for (; rotation < -(float)Math.PI; rotation += (float)Math.PI * 2f)
		{
		}
		lightColor = Main.hslToRgb(Math.Abs(rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * 0.7f;
		((Color)(ref lightColor)).A = 0;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(2f * Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 30f), default(Vector2)).Y, ((ModProjectile)this).Projectile.ai[0] / (float)texture.Height + 4f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(1.75f * Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 30f), default(Vector2)).Y, ((ModProjectile)this).Projectile.ai[0] / (float)texture.Height + 4f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(100, 100, 100, 0), ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(1.5f * Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 30f), default(Vector2)).Y, ((ModProjectile)this).Projectile.ai[0] / (float)texture.Height + 4f) * 0.9f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Black, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(1.25f * Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 30f), default(Vector2)).Y, ((ModProjectile)this).Projectile.ai[0] / (float)texture.Height + 4f) * 0.7f, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[0] > 0f))
		{
			return false;
		}
		return null;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] == 0f;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overWiresUI.Add(index);
	}
}
