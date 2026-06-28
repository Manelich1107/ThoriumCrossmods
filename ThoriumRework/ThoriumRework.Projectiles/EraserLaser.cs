using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class EraserLaser : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Sets.DismountsPlayersOnHit[((ModProjectile)this).Type] = true;
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 2400;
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
				9,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				13,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.scale = 2f;
	}

	public override void AI()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
		if (!((Entity)npc).active)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1]), default(Vector2));
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
		Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)), Utils.RotatedByRandom(Vector2.UnitY, 6.2831854820251465), 4f, 6f, 20, 2400f, "Eraser Laser"));
		if (((ModProjectile)this).Projectile.localAI[0] < 5f)
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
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
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 2400f, 24f * ((ModProjectile)this).Projectile.scale, ref point);
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		ModBuff debuff = default(ModBuff);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }) && FargoSouls.TryFind<ModBuff>("FlamesoftheUniverseBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 300, true, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		float fade = ((ModProjectile)this).Projectile.localAI[0] / 5f * MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i < 2; i++)
		{
			lightColor = ((i > 0) ? Color.White : Color.Lerp(new Color(227, 168, 255, 255), new Color(189, 48, 255, 255), Math.Abs(Utils.RotatedBy(Vector2.UnitY, (double)(Main.GlobalTimeWrappedHourly * (float)Math.PI), default(Vector2)).X) * 0.5f));
			((Color)(ref lightColor)).A = 0;
			if (i > 0)
			{
				fade /= 2f;
			}
			texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2, texture.Width, texture.Height / 2), lightColor * fade * (float)(i + 1), ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, 0f), new Vector2(((ModProjectile)this).Projectile.scale * 1.5f, 0.75f) * fade * (float)(i + 1), (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor * fade * (float)(i + 1), ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, 0f), new Vector2(((ModProjectile)this).Projectile.scale * 1.5f * fade * (float)(i + 1), 2400f), (SpriteEffects)0, 0f);
			lightColor *= 0.5f;
			texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Projectile_657", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.5f * fade, (SpriteEffects)0, 0f);
		}
		fade *= 2f;
		lightColor = Color.Black * fade;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(31, texture.Height / 2 - 1, 10, 1), lightColor, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f, new Vector2(5f, 0f), new Vector2(((ModProjectile)this).Projectile.scale * fade, 2400f), (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Void", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade * 0.096f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 2400f, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade * 0.096f, (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Flash", (AssetRequestMode)2);
		lightColor = new Color(55, 55, 55, 55) * 0.5f * fade * ModContent.GetInstance<ReworkConfig>().overlay;
		Main.EntitySpriteDraw(texture, Vector2.Zero, (Rectangle?)null, lightColor, 0f, Vector2.Zero, Utils.ToVector2(Main.ScreenSize), (SpriteEffects)0, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overWiresUI.Add(index);
	}
}
