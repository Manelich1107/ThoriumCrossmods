using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public class ScytheofUndoingPro2 : ThoriumProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CutTiles;
	}

	private const string texturePath = "ThoriumMod/Projectiles/Scythe/ScytheofUndoingPro2";

	private float scaleMultiplier = 1.2f;

	public const int slashTextureWidth = 170;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
		ScytheofUndoing.RegisterProjForMessage(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 7;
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
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Texture2D innerSlashTexture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Scythe/ScytheofUndoingPro2_Effect1", (AssetRequestMode)2).Value;
		Texture2D outerSlashTexture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Scythe/ScytheofUndoingPro2_Effect2", (AssetRequestMode)2).Value;
		Texture2D edgeTexture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Scythe/ScytheofUndoingPro2_Effect3", (AssetRequestMode)2).Value;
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
			Color color1 = Utils.MultiplyRGBA(new Color(100, 40, 40, (int)colorAlpha1), lightColorAdjust);
			float colorAlpha2 = (0.9f - (float)i * 0.25f) * 255f;
			Color color2 = Utils.MultiplyRGBA(new Color(25, 25, 25, (int)colorAlpha2), lightColor);
			float colorAlpha3 = (0.65f - (float)i * 0.2f) * 255f;
			Color color3 = Utils.MultiplyRGBA(new Color(25, 25, 25, (int)colorAlpha3), lightColor);
			float colorAlpha4 = (0.3f - (float)i * 0.3f) * 255f;
			Color color4 = Utils.MultiplyRGBA(new Color(40, 40, 40, (int)colorAlpha4), lightColorAdjust);
			Color color5 = Utils.MultiplyRGBA(new Color(190, 50, 50, (int)colorAlpha4), lightColorAdjust);
			Color color6 = Utils.MultiplyRGBA(new Color(125, 0, 0, 204), lightColor * 0.9f);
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
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (target.IsHostile())
		{
			int heal = 3;
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			if (heal > 0 && (float)player.statLife < (float)player.statLifeMax2 * ((float)ScytheofUndoing.HealthThreshold / 100f))
			{
				Main.player[((ModProjectile)this).Projectile.owner].HealLife(heal);
				Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), ModContent.ProjectileType<VampireScepterPro2>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			int charge = 2;
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (((ModProjectile)this).Projectile.ai[0] <= 0f && ((ModProjectile)this).Projectile.ai[1] >= 20f)
			{
				player.AddBuff(ModContent.BuffType<SoulEssence>(), 1800, true, false);
				CombatText.NewText(((Entity)target).Hitbox, new Color(100, 255, 200), charge, false, true);
				thoriumPlayer.soulEssence += charge;
				((ModProjectile)this).Projectile.ai[0] = 30f;
			}
		}
	}

	public override void AI()
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		bool fullyTransformed = player.GetThoriumPlayer().buffScytheofUndoingTransformationActive;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && (!Main.mouseLeft || !((Entity)player).active || player.dead || player.noItems || player.CCed || !fullyTransformed))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] < 20f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.ai[0] -= 1f;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.SetDummyItemTime(2);
		if (((Entity)player).velocity.X != 0f)
		{
			player.ChangeDir(Utils.ToDirectionInt(((Entity)player).velocity.X >= 0f));
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)Math.PI * 2f / 15f * (float)((Entity)player).direction;
		if (((ModProjectile)this).Projectile.soundDelay == 0)
		{
			((ModProjectile)this).Projectile.soundDelay = 8;
			SoundEngine.PlaySound(ref SoundID.Item7, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		int num9 = Math.Sign(((Entity)player).direction);
		Vector2 vector3 = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)num9);
		Vector2 value3 = Utils.RotatedBy(vector3, (double)((float)Math.PI / 2f * (float)((Entity)player).direction), default(Vector2));
		for (int k = 0; k < 4; k++)
		{
			float scaleFactor2 = 1f;
			float scaleFactor3 = 1f;
			switch (k)
			{
			case 1:
				scaleFactor3 = -1f;
				break;
			case 2:
				scaleFactor3 = 1.25f;
				scaleFactor2 = 0.5f;
				break;
			case 3:
				scaleFactor3 = -1.25f;
				scaleFactor2 = 0.5f;
				break;
			}
			if (Utils.NextBool(Main.rand, 6))
			{
				Dust dust5 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 0, 0, 5, 0f, 0f, 125, default(Color), 1f);
				dust5.position = ((Entity)((ModProjectile)this).Projectile).Center + vector3 * (60f + Utils.NextFloat(Main.rand) * 20f) * scaleFactor3;
				dust5.velocity = value3 * (4f + 4f * Utils.NextFloat(Main.rand)) * scaleFactor3 * scaleFactor2;
				dust5.noGravity = true;
				dust5.noLight = true;
				dust5.scale = 2f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust5.noGravity = false;
				}
			}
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
