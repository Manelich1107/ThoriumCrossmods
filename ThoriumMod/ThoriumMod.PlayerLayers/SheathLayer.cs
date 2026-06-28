using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class SheathLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new BeforeParent(PlayerDrawLayers.BackAcc);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || drawPlayer.invis || drawInfo.hideEntirePlayer || drawInfo.shadow != 0f)
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		EquipType waistType = (EquipType)8;
		_ = drawPlayer.waist;
		drawPlayer.GetThoriumPlayer();
		Color color = drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow);
		Texture2D texture = null;
		Texture2D glowTexture = null;
		Color glowColor = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		DrawData drawData = default(DrawData);
		if (drawPlayer.waist == EquipLoader.GetEquipSlot(((ModType)this).Mod, "WrithingSheath", waistType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/MeleeItems/WrithingSheath_Back", (AssetRequestMode)2).Value;
			glowTexture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/MeleeItems/WrithingSheath_Back_Glow", (AssetRequestMode)2).Value;
		}
		else if (drawPlayer.waist == EquipLoader.GetEquipSlot(((ModType)this).Mod, "LeatherSheath", waistType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/MeleeItems/LeatherSheath_Back", (AssetRequestMode)2).Value;
		}
		else if (drawPlayer.waist == EquipLoader.GetEquipSlot(((ModType)this).Mod, "LeechingSheath", waistType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/MeleeItems/LeechingSheath_Back", (AssetRequestMode)2).Value;
		}
		else if (drawPlayer.waist == EquipLoader.GetEquipSlot(((ModType)this).Mod, "TitanSlayerSheath", waistType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/MeleeItems/TitanSlayerSheath_Back", (AssetRequestMode)2).Value;
		}
		else if (drawPlayer.waist == EquipLoader.GetEquipSlot(((ModType)this).Mod, "GardenersSheath", waistType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Donate/GardenersSheath_Back", (AssetRequestMode)2).Value;
		}
		else if (drawPlayer.waist == EquipLoader.GetEquipSlot(((ModType)this).Mod, "JetstreamSheath", waistType))
		{
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Donate/JetstreamSheath_Back", (AssetRequestMode)2).Value;
		}
		if (texture != null || glowTexture != null)
		{
			SpriteEffects effects = (SpriteEffects)0;
			int offsetX = 2;
			int offsetY = 0;
			int frame = drawPlayer.bodyFrame.Y / 56;
			if (((Entity)drawPlayer).direction < 0)
			{
				effects = (SpriteEffects)1;
				offsetX = 4;
			}
			offsetY = ((Array.IndexOf(new int[7] { 5, 7, 8, 9, 14, 15, 16 }, frame) != -1) ? 2 : 0);
			if (drawPlayer.gravDir == -1f)
			{
				effects = (SpriteEffects)(effects | 2);
				offsetY *= (int)drawPlayer.gravDir;
				offsetY += -2;
			}
			int drawX = (int)(drawInfo.Position.X - (float)offsetX + 3f + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY = (int)(drawInfo.Position.Y - (float)offsetY - 1f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			Vector2 position = default(Vector2);
			((Vector2)(ref position))._002Ector((float)drawX, (float)drawY);
			DrawData val = default(DrawData);
			if (texture != null)
			{
				int frameSize = texture.Height;
				((DrawData)(ref val))._002Ector(texture, position, (Rectangle?)null, color, 0f, new Vector2((float)texture.Width / 2f, (float)frameSize / 2f), 1f, effects, 0f);
				val.shader = drawInfo.cWaist;
				drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
			if (glowTexture != null)
			{
				int frameSize2 = glowTexture.Height;
				((DrawData)(ref val))._002Ector(glowTexture, position, (Rectangle?)null, glowColor, 0f, new Vector2((float)glowTexture.Width / 2f, (float)frameSize2 / 2f), 1f, effects, 0f);
				val.shader = drawInfo.cWaist;
				drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
		}
	}
}
