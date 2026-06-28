using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossStarScouter;

namespace ThoriumRework.Projectiles;

public class VaporizingBeam : ModProjectile
{
	public override string Texture => "ThoriumRework/Projectiles/Sparkle";

	public override string GlowTexture => "ThoriumRework/Projectiles/Ray";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().scout;
	}

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 2400;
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
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		ModNPC modNPC = npc.ModNPC;
		StarScouter star = (StarScouter)(object)((modNPC is StarScouter) ? modNPC : null);
		if (star != null && star.laserTarget > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).position = ((Entity)projectile).position - Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * 4f;
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.SafeNormalize(Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.Normalize(((Entity)Main.player[star.laserTarget - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), 0.03f), ((Entity)((ModProjectile)this).Projectile).velocity);
			((ModProjectile)this).Projectile.timeLeft = 5;
			if (((ModProjectile)this).Projectile.alpha > 0)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.alpha -= 51;
			}
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 51;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha -= 51;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((ModProjectile)this).Projectile.alpha == 0)
		{
			SoundStyle item = SoundID.Item15;
			((SoundStyle)(ref item)).SoundLimitBehavior = (SoundLimitBehavior)1;
			((SoundStyle)(ref item)).MaxInstances = 100;
			((SoundStyle)(ref item)).Pitch = -0.4f;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
		}
		Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2CircularEdge(Main.rand, 1f, 1f), 6f, 2f, 4, (float)Sets.DrawScreenCheckFluff[((ModProjectile)this).Type], "Vaporizing Beam"));
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		ModBuff debuff = default(ModBuff);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }) && FargoSouls.TryFind<ModBuff>("ShadowflameBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 60, true, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		Texture2D[] texture = (Texture2D[])(object)new Texture2D[2]
		{
			ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2).Value,
			ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value
		};
		Vector2 startPos = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 endPos = startPos + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (float)Sets.DrawScreenCheckFluff[((ModProjectile)this).Type];
		Vector2 length = endPos - startPos;
		float rotation = Utils.ToRotation(length);
		float distance = ((Vector2)(ref length)).Length();
		Vector2 val;
		for (int i = 0; i < 2; i++)
		{
			float laserSize = ((ModProjectile)this).Projectile.Opacity * ((ModProjectile)this).Projectile.scale;
			if (i > 0)
			{
				lightColor = new Color(200, 200, 200, 0);
			}
			else
			{
				lightColor = Color.Lerp(new Color(189, 48, 255, 255), new Color(81, 0, 119, 255), laserSize);
			}
			float num = laserSize;
			val = new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height);
			laserSize = num * (0.075f * ((Vector2)(ref val)).Length());
			if (i > 0)
			{
				laserSize *= 0.5f;
			}
			Main.EntitySpriteDraw(texture[0], startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture[0].Width, texture[0].Height - 1), lightColor * laserSize * (float)(i + 1), rotation - (float)Math.PI / 2f, new Vector2((float)texture[0].Width * 0.5f, (float)(texture[0].Height - 1)), new Vector2(((ModProjectile)this).Projectile.scale, 0.25f) * laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[0], startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture[0].Height - 1, texture[0].Width, 1), lightColor * laserSize * (float)(i + 1), rotation - (float)Math.PI / 2f, new Vector2((float)texture[0].Width * 0.5f, 0f), new Vector2(((ModProjectile)this).Projectile.scale * laserSize, distance), (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[0], endPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture[0].Width, texture[0].Height - 1), lightColor * laserSize * (float)(i + 1), rotation + (float)Math.PI / 2f, new Vector2((float)texture[0].Width * 0.5f, (float)(texture[0].Height - 1)), new Vector2(((ModProjectile)this).Projectile.scale, 0.25f) * laserSize, (SpriteEffects)0, 0f);
			lightColor *= 0.5f;
			Main.EntitySpriteDraw(texture[1], startPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[1], startPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[1], endPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[1], endPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
		}
		if (!((EffectManager<Filter>)(object)Filters.Scene)["CrystalDestructionColor"].IsActive())
		{
			FilterManager scene = Filters.Scene;
			val = default(Vector2);
			((EffectManager<Filter>)(object)scene).Activate("CrystalDestructionColor", val, new object[0]);
		}
		((EffectManager<Filter>)(object)Filters.Scene)["CrystalDestructionColor"].GetShader().UseIntensity((0f - MathHelper.Clamp(((Entity)Main.LocalPlayer).Distance(((Entity)((ModProjectile)this).Projectile).Center) / 16f - 240f, -1f, 0f)) * 0.25f).UseProgress(1f);
		return false;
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
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 2400f, 16f * ((ModProjectile)this).Projectile.scale * ((ModProjectile)this).Projectile.Opacity, ref point);
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
