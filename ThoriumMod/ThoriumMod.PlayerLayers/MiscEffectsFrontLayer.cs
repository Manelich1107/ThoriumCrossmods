using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class MiscEffectsFrontLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.ElectrifiedDebuffFront);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || drawInfo.shadow != 0f || drawPlayer.isDisplayDollOrInanimate)
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d70: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0feb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1041: Unknown result type (might be due to invalid IL or missing references)
		//IL_1061: Unknown result type (might be due to invalid IL or missing references)
		//IL_106c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1081: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_1126: Unknown result type (might be due to invalid IL or missing references)
		//IL_1130: Unknown result type (might be due to invalid IL or missing references)
		//IL_113c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1146: Unknown result type (might be due to invalid IL or missing references)
		//IL_1161: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1207: Unknown result type (might be due to invalid IL or missing references)
		//IL_1211: Unknown result type (might be due to invalid IL or missing references)
		//IL_122c: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_12da: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1408: Unknown result type (might be due to invalid IL or missing references)
		//IL_1574: Unknown result type (might be due to invalid IL or missing references)
		//IL_1579: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15de: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1605: Unknown result type (might be due to invalid IL or missing references)
		//IL_1620: Unknown result type (might be due to invalid IL or missing references)
		//IL_1681: Unknown result type (might be due to invalid IL or missing references)
		//IL_1686: Unknown result type (might be due to invalid IL or missing references)
		//IL_168b: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_147e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1483: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1500: Unknown result type (might be due to invalid IL or missing references)
		//IL_1507: Unknown result type (might be due to invalid IL or missing references)
		//IL_1511: Unknown result type (might be due to invalid IL or missing references)
		//IL_1513: Unknown result type (might be due to invalid IL or missing references)
		//IL_151d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1538: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		ThoriumPlayer modPlayer = drawPlayer.GetThoriumPlayer();
		ThoriumGlobalPro thoriumProj = default(ThoriumGlobalPro);
		DrawData data = default(DrawData);
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (!((Entity)proj).active || !proj.sentry || !proj.TryGetGlobalProjectile<ThoriumGlobalPro>(ref thoriumProj) || thoriumProj.SteamkeeperWatchTimer <= 0)
			{
				continue;
			}
			int frameCount = 8;
			int maxTimer = SteamkeeperWatch.DamageBuildupTimerMax;
			int timeOnEachFrame = maxTimer / frameCount;
			Color color = new Color(255, 255, 255, 100) * 0.75f;
			int timer = thoriumProj.SteamkeeperWatchTimer;
			int frameNum = timer / timeOnEachFrame;
			if (thoriumProj.SteamkeeperWatchTimer >= maxTimer)
			{
				continue;
			}
			float scale = 1f;
			if (!thoriumProj.SteamkeeperWatchTimerDecaying)
			{
				int scalePeriod = 60;
				int newMax = maxTimer + scalePeriod;
				int modifiedTimer = timer + scalePeriod;
				frameNum = modifiedTimer / timeOnEachFrame;
				if (modifiedTimer >= maxTimer)
				{
					frameNum = 0;
					int pulseTimer = modifiedTimer - maxTimer;
					scale += (float)Math.Sin((float)pulseTimer / ((float)scalePeriod * 4f / 3f) * ((float)Math.PI * 2f)) * 0.25f;
					if (modifiedTimer > newMax - 10)
					{
						color *= (float)(newMax - modifiedTimer) / 10f;
					}
				}
			}
			else
			{
				int scalePeriod2 = 60;
				int modifiedTimer2 = timer - scalePeriod2;
				int newMax2 = scalePeriod2;
				if (modifiedTimer2 < 0)
				{
					modifiedTimer2 *= -1;
					frameNum = 0;
					int pulseTimer2 = modifiedTimer2 - maxTimer;
					scale += (float)Math.Sin((float)pulseTimer2 / ((float)scalePeriod2 * 4f / 3f) * ((float)Math.PI * 2f)) * 0.25f;
					if (modifiedTimer2 > newMax2 - 10)
					{
						color *= (float)(newMax2 - modifiedTimer2) / 10f;
					}
				}
				byte g = (((Color)(ref color)).B = 20);
				((Color)(ref color)).G = g;
			}
			Texture2D texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/SteamkeeperWatch_Indicator", (AssetRequestMode)2).Value;
			Rectangle indicatorTrame = Utils.Frame(texture, 1, frameCount, 0, frameNum, 0, 0);
			Vector2 drawOrigin = Utils.Size(indicatorTrame) / 2f;
			((DrawData)(ref data))._002Ector(texture, ((Entity)proj).Bottom + new Vector2(0f, drawOrigin.Y + 2f) - Main.screenPosition, (Rectangle?)indicatorTrame, color, 0f, drawOrigin, scale, (SpriteEffects)0, 0f);
			data.ignorePlayerRotation = true;
			drawInfo.DrawDataCache.Add(data);
		}
		if (((Entity)drawPlayer).whoAmI == Main.myPlayer && modPlayer.anchorLocation != Vector2.Zero)
		{
			Texture2D texture2 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/SoulAnchorLocation", (AssetRequestMode)2).Value;
			Vector2 drawOrigin2 = default(Vector2);
			((Vector2)(ref drawOrigin2))._002Ector((float)texture2.Width * 0.5f, (float)texture2.Height * 0.5f);
			DrawData data2 = default(DrawData);
			((DrawData)(ref data2))._002Ector(texture2, modPlayer.anchorLocation - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * 0.5f, modPlayer.locationRotation, drawOrigin2, 1f, (SpriteEffects)0, 0f);
			data2.ignorePlayerRotation = true;
			drawInfo.DrawDataCache.Add(data2);
		}
		if (((Entity)drawPlayer).whoAmI == Main.myPlayer && modPlayer.deathLocation != Vector2.Zero && modPlayer.deathGazersGlass)
		{
			Texture2D texture3 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/DeathGazersGlassLocation", (AssetRequestMode)2).Value;
			Vector2 drawOrigin3 = default(Vector2);
			((Vector2)(ref drawOrigin3))._002Ector((float)texture3.Width * 0.5f, (float)texture3.Height * 0.5f);
			DrawData data3 = default(DrawData);
			((DrawData)(ref data3))._002Ector(texture3, modPlayer.deathLocation - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * 0.5f, modPlayer.locationRotation, drawOrigin3, 1f, (SpriteEffects)0, 0f);
			data3.ignorePlayerRotation = true;
			drawInfo.DrawDataCache.Add(data3);
		}
		if (((Entity)drawPlayer).whoAmI == Main.myPlayer && modPlayer.gateLocation != Vector2.Zero && modPlayer.gatewayGlass)
		{
			Texture2D texture4 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/GatewayGlassLocation", (AssetRequestMode)2).Value;
			Vector2 drawOrigin4 = default(Vector2);
			((Vector2)(ref drawOrigin4))._002Ector((float)texture4.Width * 0.5f, (float)texture4.Height * 0.5f);
			DrawData data4 = default(DrawData);
			((DrawData)(ref data4))._002Ector(texture4, modPlayer.gateLocation - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * 0.5f, modPlayer.locationRotation, drawOrigin4, 1f, (SpriteEffects)0, 0f);
			data4.ignorePlayerRotation = true;
			drawInfo.DrawDataCache.Add(data4);
		}
		if (((Entity)drawPlayer).whoAmI == Main.myPlayer && modPlayer.accBeholderMirror && !modPlayer.accBeholderMirrorHidden)
		{
			Texture2D texture5 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/BeholderGaze", (AssetRequestMode)2).Value;
			Vector2 drawOrigin5 = default(Vector2);
			((Vector2)(ref drawOrigin5))._002Ector((float)texture5.Width * 0.5f, (float)texture5.Height * 0.5f);
			DrawData data5 = default(DrawData);
			((DrawData)(ref data5))._002Ector(texture5, Main.MouseWorld - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * (0.15f + modPlayer.accBeholderMirrorPulse), 0f, drawOrigin5, 1f + modPlayer.accBeholderMirrorPulse, (SpriteEffects)0, 0f);
			data5.ignorePlayerRotation = true;
			drawInfo.DrawDataCache.Add(data5);
		}
		Mod mod = (Mod)(object)ThoriumMod.mod;
		EquipType neckType = (EquipType)11;
		if (drawPlayer.neck == EquipLoader.GetEquipSlot(mod, "HalcandranDeluxeApparel", neckType))
		{
			int headBobCheck = drawPlayer.bodyFrame.Y / 56;
			bool num = headBobCheck == 7 || headBobCheck == 8 || headBobCheck == 9 || headBobCheck == 14 || headBobCheck == 15 || headBobCheck == 16;
			int offSetX = ((((Entity)drawPlayer).direction <= 0) ? 1 : (-1));
			int offSetY = (num ? 26 : 24);
			if (drawPlayer.gravDir == -1f)
			{
				offSetY *= -1;
				offSetY += 6;
			}
			Texture2D texture6 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/HalcandranDeluxeHat", (AssetRequestMode)2).Value;
			int drawX3 = (int)(drawInfo.Position.X - (float)offSetX + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY3 = (int)(drawInfo.Position.Y - (float)offSetY + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data6 = default(DrawData);
			((DrawData)(ref data6))._002Ector(texture6, new Vector2((float)drawX3, (float)drawY3) + drawPlayer.headPosition, (Rectangle?)null, drawInfo.colorArmorHead, drawPlayer.headRotation, Utils.Size(texture6) / 2f, 1f, drawInfo.playerEffect, 0f);
			drawInfo.DrawDataCache.Add(data6);
		}
		if (modPlayer.debuffStaggered)
		{
			Texture2D texture7 = ModContent.GetInstance<Staggered>().PlayerTexture.Value;
			int drawX4 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY4 = (int)(drawInfo.Position.Y - 26f - Main.screenPosition.Y);
			Vector2 drawOrigin6 = default(Vector2);
			((Vector2)(ref drawOrigin6))._002Ector((float)texture7.Width * 0.5f, (float)texture7.Height * 0.5f);
			DrawData data7 = default(DrawData);
			((DrawData)(ref data7))._002Ector(texture7, new Vector2((float)drawX4, (float)drawY4), (Rectangle?)null, new Color(255, 255, 255, 0) * 0.75f, modPlayer.debuffStaggeredRotation, drawOrigin6, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data7);
		}
		if (modPlayer.itemOnemanQuartetTimer > 0)
		{
			Texture2D texture8 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Aggro_Indicator", (AssetRequestMode)2).Value;
			int drawX5 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY5 = (int)(drawInfo.Position.Y - 24f - Main.screenPosition.Y);
			DrawData data8 = default(DrawData);
			((DrawData)(ref data8))._002Ector(texture8, new Vector2((float)drawX5, (float)drawY5), (Rectangle?)null, new Color(255, 255, 255, 50) * modPlayer.itemOnemanQuartetAlpha, 0f, new Vector2((float)texture8.Width / 2f, (float)texture8.Height), 1.25f - (float)(600 - modPlayer.itemOnemanQuartetTimer) * 0.001f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data8);
		}
		if (modPlayer.realityBearer)
		{
			Texture2D texture9 = ModContent.GetInstance<RealityBearer>().PlayerTexture.Value;
			int drawX6 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY6 = (int)(drawInfo.Position.Y - 8f - Main.screenPosition.Y);
			drawY6 += (int)drawInfo.mountOffSet;
			if (drawPlayer.gravDir == -1f)
			{
				drawY6 += 2 * ((Entity)drawPlayer).height + texture9.Height / 2;
			}
			DrawData data9 = default(DrawData);
			((DrawData)(ref data9))._002Ector(texture9, new Vector2((float)drawX6, (float)drawY6), (Rectangle?)null, new Color(255, 255, 255, 150) * 1f, 0f, new Vector2((float)texture9.Width / 2f, (float)texture9.Height), 1f, drawInfo.playerEffect, 0f);
			drawInfo.DrawDataCache.Add(data9);
		}
		if (modPlayer.buffOceansBuffer)
		{
			Texture2D texture10 = ((ModType)this).Mod.Assets.Request<Texture2D>("Buffs/OceansBufferTexture", (AssetRequestMode)2).Value;
			int drawX7 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY7 = (int)(drawInfo.Position.Y - 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data10 = default(DrawData);
			((DrawData)(ref data10))._002Ector(texture10, new Vector2((float)drawX7, (float)drawY7), (Rectangle?)null, Color.White * 0.4f, 0f, Utils.Size(texture10) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data10);
		}
		if (modPlayer.accPlasmaGeneratorActive && modPlayer.accPlasmaGenerator)
		{
			Texture2D texture11 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/PlasmaGenerator_Barrier", (AssetRequestMode)2).Value;
			int drawX8 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY8 = (int)(drawInfo.Position.Y - 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data11 = default(DrawData);
			((DrawData)(ref data11))._002Ector(texture11, new Vector2((float)drawX8, (float)drawY8), (Rectangle?)null, new Color(255, 255, 255, 0) * (0.1f + modPlayer.accPlasmaGeneratorPulse), 0f, Utils.Size(texture11) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data11);
		}
		if (modPlayer.buffBubbleBulwarkWand)
		{
			Texture2D texture12 = ModContent.GetInstance<BubbleBulwarkWandBuff>().PlayerTexture.Value;
			int drawX9 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY9 = (int)(drawInfo.Position.Y - 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data12 = default(DrawData);
			((DrawData)(ref data12))._002Ector(texture12, new Vector2((float)drawX9, (float)drawY9), (Rectangle?)null, Color.White * 0.35f, 0f, Utils.Size(texture12) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data12);
		}
		if (modPlayer.buffSerpentsBubbleWand)
		{
			Texture2D texture13 = ModContent.GetInstance<SerpentsBubbleWandBuff>().PlayerTexture.Value;
			int drawX10 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY10 = (int)(drawInfo.Position.Y - 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data13 = default(DrawData);
			((DrawData)(ref data13))._002Ector(texture13, new Vector2((float)drawX10, (float)drawY10), (Rectangle?)null, Color.White * 0.2f, 0f, Utils.Size(texture13) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data13);
		}
		if (modPlayer.bubbled)
		{
			Texture2D texture14 = ModContent.GetInstance<Bubbled>().PlayerTexture.Value;
			int drawX11 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY11 = (int)(drawInfo.Position.Y + 50f - Main.screenPosition.Y);
			DrawData data14 = default(DrawData);
			((DrawData)(ref data14))._002Ector(texture14, new Vector2((float)drawX11, (float)drawY11), (Rectangle?)null, Lighting.GetColor((int)((drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f) / 16f), (int)((drawInfo.Position.Y - 4f - (float)texture14.Height / 2f) / 16f)), 0f, new Vector2((float)texture14.Width / 2f, (float)texture14.Height), 1.2f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data14);
		}
		if (modPlayer.debuffGraveLimbVisual)
		{
			Texture2D texture15 = ModContent.GetInstance<GraveLimbDebuff>().PlayerTexture.Value;
			int drawX12 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY12 = (int)(drawInfo.Position.Y + 25f - Main.screenPosition.Y);
			DrawData data15 = default(DrawData);
			((DrawData)(ref data15))._002Ector(texture15, new Vector2((float)drawX12, (float)drawY12), (Rectangle?)null, Lighting.GetColor((int)((drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f) / 16f), (int)((drawInfo.Position.Y - 4f - (float)texture15.Height / 2f) / 16f)), 0f, new Vector2((float)texture15.Width / 2f, (float)texture15.Height), 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data15);
		}
		if (modPlayer.accAbyssalShellActive)
		{
			Texture2D texture16 = ModContent.GetInstance<AbyssalShellBuff>().PlayerTexture.Value;
			int drawX13 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY13 = (int)(drawInfo.Position.Y + 50f - Main.screenPosition.Y);
			DrawData data16 = default(DrawData);
			((DrawData)(ref data16))._002Ector(texture16, new Vector2((float)drawX13, (float)drawY13), (Rectangle?)null, Lighting.GetColor((int)((drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f) / 16f), (int)((drawInfo.Position.Y - 4f - (float)texture16.Height / 2f) / 16f)), 0f, new Vector2((float)texture16.Width / 2f, (float)texture16.Height), 1f, drawInfo.playerEffect, 0f);
			drawInfo.DrawDataCache.Add(data16);
		}
		if (modPlayer.circuitStage > ConduitHelmet.SetBubbleMax)
		{
			Texture2D texture17 = ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<ConduitHelmet>()).Texture + "_Back", (AssetRequestMode)2).Value;
			int drawX14 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY14 = (int)(drawInfo.Position.Y - 1f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data17 = default(DrawData);
			((DrawData)(ref data17))._002Ector(texture17, new Vector2((float)drawX14, (float)drawY14), (Rectangle?)null, Color.White * 0.35f, 0f, Utils.Size(texture17) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data17);
		}
		if (modPlayer.accLifeQuartzShieldVisual)
		{
			Texture2D texture18 = ModContent.GetInstance<LifeQuartzShieldBuff>().PlayerTexture.Value;
			int drawX15 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY15 = (int)(drawInfo.Position.Y - 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data18 = default(DrawData);
			((DrawData)(ref data18))._002Ector(texture18, new Vector2((float)drawX15, (float)drawY15), (Rectangle?)null, Color.White * 0.25f, 0f, Utils.Size(texture18) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data18);
		}
		if (modPlayer.buffLifeBinderSetVisual)
		{
			Texture2D texture19 = ModContent.GetInstance<LifeBinderSetBuff>().PlayerTexture.Value;
			_ = texture19.Height;
			int drawX16 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY16 = (int)(drawInfo.Position.Y - 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data19 = default(DrawData);
			((DrawData)(ref data19))._002Ector(texture19, new Vector2((float)drawX16, (float)drawY16), (Rectangle?)null, Color.White * 0.25f, 0f, Utils.Size(texture19) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data19);
		}
		if (modPlayer.buffFlawlessChrysalisStartVisual)
		{
			Texture2D texture20 = ModContent.GetInstance<FlawlessChrysalisStartBuff>().PlayerTexture.Value;
			int drawX17 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY17 = (int)(drawInfo.Position.Y + 50f - Main.screenPosition.Y);
			DrawData data20 = default(DrawData);
			((DrawData)(ref data20))._002Ector(texture20, new Vector2((float)drawX17, (float)drawY17), (Rectangle?)null, Lighting.GetColor((int)((drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f) / 16f), (int)((drawInfo.Position.Y - 4f - (float)texture20.Height / 2f) / 16f)), 0f, new Vector2((float)texture20.Width / 2f, (float)texture20.Height), 1f, drawInfo.playerEffect, 0f);
			drawInfo.DrawDataCache.Add(data20);
		}
		if (modPlayer.itemPlasmaStaffStack >= 5)
		{
			float opac = 0f;
			if (modPlayer.itemPlasmaStaffStack >= 5)
			{
				opac = 0.1f;
			}
			if (modPlayer.itemPlasmaStaffStack >= 10)
			{
				opac = 0.25f;
			}
			if (modPlayer.itemPlasmaStaffStack >= 20)
			{
				opac = 0.5f;
			}
			Texture2D texture21 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/PlasmaStaff_Aura", (AssetRequestMode)2).Value;
			Rectangle plasmaFrame = Utils.Frame(texture21, 1, 4, 0, modPlayer.itemPlasmaStaffFrame, 0, 0);
			int drawX18 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY18 = (int)(drawInfo.Position.Y + 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data21 = default(DrawData);
			((DrawData)(ref data21))._002Ector(texture21, new Vector2((float)drawX18, (float)drawY18), (Rectangle?)plasmaFrame, new Color(255, 255, 255, 25) * opac, 0f, Utils.Size(plasmaFrame) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data21);
		}
		if (modPlayer.techBloodLotus2)
		{
			Texture2D texture22 = ((ModType)this).Mod.Assets.Request<Texture2D>("Buffs/Thrower/BloodLotus_Texture", (AssetRequestMode)2).Value;
			Rectangle bloodFrame = Utils.Frame(texture22, 1, 6, 0, modPlayer.techBloodLotusFrame, 0, 0);
			int drawX19 = (int)(drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY19 = (int)(drawInfo.Position.Y + 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data22 = default(DrawData);
			((DrawData)(ref data22))._002Ector(texture22, new Vector2((float)drawX19, (float)drawY19), (Rectangle?)bloodFrame, Color.White * 0.5f, 0f, Utils.Size(bloodFrame) / 2f, 1f, (SpriteEffects)0, 0f);
			drawInfo.DrawDataCache.Add(data22);
		}
		if (drawInfo.heldItem.type == ModContent.ItemType<ThoriumWand>())
		{
			Texture2D texture23 = ModContent.Request<Texture2D>("ThoriumMod/Textures/Circle816", (AssetRequestMode)2).Value;
			Vector2 drawOrigin7 = default(Vector2);
			((Vector2)(ref drawOrigin7))._002Ector((float)texture23.Width * 0.5f, (float)texture23.Height * 0.5f);
			if (Main.myPlayer == ((Entity)drawPlayer).whoAmI)
			{
				Main.EntitySpriteDraw(texture23, ((Entity)drawPlayer).Center - Main.screenPosition, (Rectangle?)null, new Color(100, 255, 255, 150) * modPlayer.itemThoriumWandOpacity, 0f, drawOrigin7, 1.1f, (SpriteEffects)0, 0f);
			}
		}
	}
}
