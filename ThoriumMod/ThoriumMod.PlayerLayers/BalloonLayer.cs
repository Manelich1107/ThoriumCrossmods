using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class BalloonLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.BalloonAcc);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || drawPlayer.invis || drawInfo.hideEntirePlayer)
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		Texture2D texture = null;
		drawPlayer.GetThoriumPlayer();
		int balloon = drawPlayer.balloon;
		EquipType balloonType = (EquipType)13;
		texture = null;
		Color lightColor = drawInfo.colorArmorBody;
		if (drawInfo.hideEntirePlayer)
		{
			lightColor = Lighting.GetColor((int)((drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f) / 16f), (int)((drawInfo.Position.Y + (float)((Entity)drawPlayer).width / 2f) / 16f));
		}
		Color color = lightColor;
		Texture2D glowTexture = null;
		Color glowColor = Color.White;
		DrawData drawData = default(DrawData);
		if (balloon == EquipLoader.GetEquipSlot(((ModType)this).Mod, "InnerFlame", balloonType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/HealerItems/InnerFlame_BalloonReal", (AssetRequestMode)2).Value;
			color = Color.Lerp(color, Color.White, 0.4f);
			glowTexture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/HealerItems/InnerFlame_BalloonReal_Glow", (AssetRequestMode)2).Value;
		}
		else if (balloon == EquipLoader.GetEquipSlot(((ModType)this).Mod, "Phylactery", balloonType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/BossLich/Phylactery_BalloonReal", (AssetRequestMode)2).Value;
			color = Color.Lerp(color, Color.White, 0.5f);
		}
		else if (balloon == EquipLoader.GetEquipSlot(((ModType)this).Mod, "OlympicTorch", balloonType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/ThrownItems/OlympicTorch_BalloonReal", (AssetRequestMode)2).Value;
			color = Color.Lerp(color, Color.White, 0.4f);
			glowTexture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/ThrownItems/OlympicTorch_BalloonReal_Glow", (AssetRequestMode)2).Value;
		}
		else if (balloon == EquipLoader.GetEquipSlot(((ModType)this).Mod, "MirroroftheBeholder", balloonType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/BossFallenBeholder/MirroroftheBeholder_BalloonReal", (AssetRequestMode)2).Value;
			color = Color.Lerp(color, Color.White, 0.5f);
			glowTexture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/BossFallenBeholder/MirroroftheBeholder_BalloonReal_Glow", (AssetRequestMode)2).Value;
		}
		if (texture != null || glowTexture != null)
		{
			Vector2 offsetHand = Main.OffsetsPlayerOffhand[drawPlayer.bodyFrame.Y / 56];
			if (((Entity)drawPlayer).direction != 1)
			{
				offsetHand.X = (float)((Entity)drawPlayer).width - offsetHand.X;
			}
			if (drawPlayer.gravDir != 1f)
			{
				offsetHand.Y -= ((Entity)drawPlayer).height;
			}
			float drawX = (float)(int)drawInfo.Position.X + offsetHand.X - Main.screenPosition.X;
			float drawY = (float)(int)drawInfo.Position.Y + offsetHand.Y * drawPlayer.gravDir - Main.screenPosition.Y;
			Vector2 drawOrigin = new Vector2(26f, 28f) + drawPlayer.Directions * new Vector2(4f, 6f);
			int frameTimeY = DateTime.Now.Millisecond % 800 / 200;
			DrawData val = default(DrawData);
			if (texture != null)
			{
				Rectangle frame = Utils.Frame(texture, 1, 4, 0, frameTimeY, 0, 0);
				((DrawData)(ref val))._002Ector(texture, new Vector2(drawX, drawY), (Rectangle?)frame, drawPlayer.GetImmuneAlphaPure(color, drawInfo.shadow), drawPlayer.bodyRotation, drawOrigin, 1f, drawInfo.playerEffect, 0f);
				val.shader = drawInfo.cBalloon;
				drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
			if (glowTexture != null)
			{
				Rectangle frame = Utils.Frame(glowTexture, 1, 4, 0, frameTimeY, 0, 0);
				((DrawData)(ref val))._002Ector(glowTexture, new Vector2(drawX, drawY), (Rectangle?)frame, drawPlayer.GetImmuneAlphaPure(glowColor, drawInfo.shadow), drawPlayer.bodyRotation, drawOrigin, 1f, drawInfo.playerEffect, 0f);
				val.shader = drawInfo.cBalloon;
				drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
		}
	}
}
