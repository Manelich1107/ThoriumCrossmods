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

namespace ThoriumRework.Projectiles;

public class GravitonOrb : ModProjectile
{
	public override string GlowTexture => "ThoriumRework/Projectiles/VisualShockwave";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().scout;
	}

	public override void SetStaticDefaults()
	{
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
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.DismountsPlayersOnHit[((ModProjectile)this).Type] = true;
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 2400;
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 96;
		((Entity)((ModProjectile)this).Projectile).height = 96;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 30;
	}

	public override void AI()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frame > Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		}
		else if (((ModProjectile)this).Projectile.timeLeft == 15)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath56, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero && ((ModProjectile)this).Projectile.timeLeft > 15)
		{
			((ModProjectile)this).Projectile.timeLeft = 15;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 15)
		{
			Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)((ModProjectile)this).Projectile).Center, Vector2.UnitY, 16f, 8f, 30, 2400f, "Graviton Detonation"));
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 15 || Main.netMode == 1)
		{
			return;
		}
		float fade = (float)((ModProjectile)this).Projectile.timeLeft / 15f;
		if (!(fade < 0.5f))
		{
			Vector2 spawnPos = Utils.NextVector2CircularEdge(Main.rand, 96f, 96f);
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + spawnPos, Vector2.Normalize(spawnPos) * MathHelper.Lerp(24f, 32f, fade), ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, -1f, 0f, fade * 0.125f);
			spawnPos = Utils.NextVector2CircularEdge(Main.rand, 92f, 92f);
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + spawnPos, Vector2.Normalize(spawnPos) * MathHelper.Lerp(28f, 36f, fade) * 2f, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, -1f, 0f, fade * 0.25f);
			spawnPos = Utils.NextVector2CircularEdge(Main.rand, 88f, 88f);
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + spawnPos, Vector2.Normalize(spawnPos) * MathHelper.Lerp(32f, 40f, fade) * 3f, ModContent.ProjectileType<StarScouterEffects>(), 0, 0f, Main.myPlayer, -1f, 0f, fade * 0.5f);
		}
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		ModBuff debuff = default(ModBuff);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }) && FargoSouls.TryFind<ModBuff>("UnstableBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 180, true, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), new Color(255, 255, 255, (int)(byte)(255f * fade)) * fade, 0f, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(5f, 1f, fade) * fade, (SpriteEffects)0, 0f);
		texture = ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture.Replace("VisualShockwave", "Ray"), (AssetRequestMode)2).Value;
		for (int i = -1; i <= 1; i += 2)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Lerp(new Color(227, 168, 255, 0), new Color(189, 48, 255, 0), fade) * fade, (float)Math.PI / 2f * (float)i, new Vector2((float)(texture.Width / 2), 0f), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(5f, 1f, fade) / ((float)texture.Width / 96f) / 3f, (SpriteEffects)2, 0f);
		}
		if (fade >= 1f)
		{
			return false;
		}
		texture = ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2).Value;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Lerp(new Color(227, 168, 255, 255), new Color(189, 48, 255, 255), fade) * fade, 0f, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(30f, 1f, fade) / ((float)texture.Width / 96f), (SpriteEffects)0, 0f);
		if (!((EffectManager<Filter>)(object)Filters.Scene)["CrystalDestructionColor"].IsActive())
		{
			((EffectManager<Filter>)(object)Filters.Scene).Activate("CrystalDestructionColor", default(Vector2), new object[0]);
		}
		((EffectManager<Filter>)(object)Filters.Scene)["CrystalDestructionColor"].GetShader().UseIntensity(0f - MathHelper.Clamp(((Entity)Main.LocalPlayer).Distance(((Entity)((ModProjectile)this).Projectile).Center) / 16f - 240f, -1f, 0f));
		return false;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath56, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		((Rectangle)(ref projHitbox)).Inflate(96 + (int)(MathHelper.Lerp(4f, 0f, fade) * 96f), (int)(MathHelper.Lerp(4f, 0f, fade) * 96f) + 96);
		return ((Rectangle)(ref projHitbox)).Intersects(targetHitbox) && Vector2.Distance(new Vector2((float)projHitbox.X, (float)projHitbox.Y) + Utils.Size(projHitbox) * 0.5f, new Vector2((float)targetHitbox.X, (float)targetHitbox.Y) + Utils.Size(targetHitbox) * 0.5f) < MathHelper.Lerp(5f, 1f, fade) * 96f;
	}

	public override bool CanHitPlayer(Player target)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft >= 15)
		{
			return ((Entity)((ModProjectile)this).Projectile).Distance(target.MountedCenter) <= (float)((((Entity)((ModProjectile)this).Projectile).width + ((Entity)((ModProjectile)this).Projectile).height) / 4);
		}
		return true;
	}
}
