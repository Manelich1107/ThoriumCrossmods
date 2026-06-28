using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class LittleRedPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CutTiles;
	}

	private const string texturePath = "ThoriumMod/Projectiles/LittleRedPro";

	private float scaleMultiplier = 0.9f;

	public const int slashTextureWidth = 170;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 10;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Texture2D innerSlashTexture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/LittleRedPro_Effect1", (AssetRequestMode)2).Value;
		Texture2D outerSlashTexture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/LittleRedPro_Effect2", (AssetRequestMode)2).Value;
		Texture2D edgeTexture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/LittleRedPro_Effect3", (AssetRequestMode)2).Value;
		Rectangle sourceRectangle = default(Rectangle);
		((Rectangle)(ref sourceRectangle))._002Ector(0, 0, innerSlashTexture.Width, innerSlashTexture.Height);
		Vector2 origin = Utils.Size(sourceRectangle) / 2f;
		Vector2 baseVector = Vector2.UnitY * (float)((Entity)player).direction;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
		SpriteEffects spriteEffect = (SpriteEffects)(((Entity)player).direction != -1);
		for (int i = 0; i < 3; i++)
		{
			float rotationVector1Adjust = Utils.ToRotation(Utils.RotatedBy(Utils.RotatedBy(baseVector, (double)((float)Math.PI * -2f * (float)i / 3f * (float)((Entity)player).direction), default(Vector2)), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)));
			float rotationVector2Adjust = Utils.ToRotation(Utils.RotatedBy(Utils.RotatedBy(baseVector, (double)(-(float)Math.PI * (float)(2 * i + 1) / 3f * (float)((Entity)player).direction), default(Vector2)), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)));
			float rotationVector3Adjust = Utils.ToRotation(Utils.RotatedBy(Utils.RotatedBy(baseVector, (double)((float)Math.PI * -2f * (float)((Entity)player).direction / 9f), default(Vector2)), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)));
			float rotationVector4Adjust = Utils.ToRotation(Utils.RotatedBy(Utils.RotatedBy(baseVector, (double)((float)Math.PI * 2f * (float)((Entity)player).direction / 9f), default(Vector2)), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)));
			Color lightColorAdjust = lightColor * (0.7f - (float)i * 0.2f);
			float colorAlpha1 = (0.7f - (float)i * 0.2f) * 255f;
			Color color1 = Utils.MultiplyRGBA(new Color(213, 66, 66, (int)colorAlpha1), lightColorAdjust);
			float colorAlpha2 = (0.9f - (float)i * 0.25f) * 255f;
			Color color2 = Utils.MultiplyRGBA(new Color(25, 22, 19, (int)colorAlpha2), lightColor);
			float colorAlpha3 = (0.65f - (float)i * 0.2f) * 255f;
			Color color3 = Utils.MultiplyRGBA(new Color(25, 22, 19, (int)colorAlpha3), lightColor);
			float colorAlpha4 = (0.3f - (float)i * 0.3f) * 255f;
			Color color4 = Utils.MultiplyRGBA(new Color(106, 106, 106, (int)colorAlpha4), lightColorAdjust);
			Color color5 = Utils.MultiplyRGBA(new Color(192, 192, 192, (int)colorAlpha4), lightColorAdjust);
			Color color6 = Utils.MultiplyRGBA(new Color(174, 6, 15, 204), lightColor * 0.9f);
			Main.EntitySpriteDraw(outerSlashTexture, drawPos, (Rectangle?)sourceRectangle, color1, rotationVector1Adjust, origin, scaleMultiplier * 1.1f, spriteEffect, 0f);
			if (i == 0)
			{
				Main.EntitySpriteDraw(outerSlashTexture, drawPos, (Rectangle?)sourceRectangle, color5, rotationVector4Adjust, origin, scaleMultiplier * 1.1f, spriteEffect, 0f);
				Main.EntitySpriteDraw(outerSlashTexture, drawPos, (Rectangle?)sourceRectangle, color6, rotationVector3Adjust, origin, scaleMultiplier * 1.1f, spriteEffect, 0f);
			}
			if (i != 2)
			{
				Main.EntitySpriteDraw(innerSlashTexture, drawPos, (Rectangle?)sourceRectangle, color3, rotationVector2Adjust, origin, scaleMultiplier * 0.9f, spriteEffect, 0f);
			}
			Main.EntitySpriteDraw(innerSlashTexture, drawPos, (Rectangle?)sourceRectangle, color2, rotationVector1Adjust, origin, scaleMultiplier * 0.9f, spriteEffect, 0f);
			Main.EntitySpriteDraw(edgeTexture, drawPos, (Rectangle?)sourceRectangle, color4, rotationVector1Adjust, origin, scaleMultiplier * 1.1f, spriteEffect, 0f);
		}
		return false;
	}

	public sealed override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Gouge>(), 120, false);
	}

	public override void AI()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && (!Main.mouseRight || !((Entity)player).active || player.dead || player.noItems || player.CCed))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.SetDummyItemTime(2);
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)Math.PI * 2f / 15f * (float)((Entity)player).direction;
		if (((ModProjectile)this).Projectile.soundDelay == 0)
		{
			((ModProjectile)this).Projectile.soundDelay = 8;
			SoundEngine.PlaySound(ref SoundID.Item7, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
	}

	public override void CutTiles()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		Vector2 vTop = Vector2.UnitY * 170f * ((ModProjectile)this).Projectile.scale;
		Rectangle sourceRectangle = default(Rectangle);
		((Rectangle)(ref sourceRectangle))._002Ector(0, 0, 170, 170);
		DelegateMethods.tilecut_0 = (TileCuttingContext)2;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center - vTop;
		Vector2 val2 = ((Entity)((ModProjectile)this).Projectile).Center + vTop;
		float num = sourceRectangle.Width;
		object obj = _003C_003EO._003C0_003E__CutTiles;
		if (obj == null)
		{
			TileActionAttempt val3 = DelegateMethods.CutTiles;
			_003C_003EO._003C0_003E__CutTiles = val3;
			obj = (object)val3;
		}
		Utils.PlotTileLine(val, val2, num, (TileActionAttempt)obj);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Vector2 v = Utils.ClosestPointInRect(targetHitbox, ((Entity)((ModProjectile)this).Projectile).Center) - ((Entity)((ModProjectile)this).Projectile).Center;
		Utils.SafeNormalize(v, Vector2.UnitX);
		float num2 = 85f * scaleMultiplier * ((ModProjectile)this).Projectile.scale;
		return ((Vector2)(ref v)).Length() < num2 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, Utils.ToVector2(((Rectangle)(ref targetHitbox)).Center), 0, 0);
	}
}
