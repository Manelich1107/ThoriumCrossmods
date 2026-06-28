using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class BackpackLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.Backpacks);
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
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		drawPlayer.GetThoriumPlayer();
		Color color = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		Texture2D texture = null;
		EquipType backType = (EquipType)5;
		int preDrawCount = drawInfo.DrawDataCache.Count;
		DrawData val = default(DrawData);
		if (drawPlayer.head == EquipLoader.GetEquipSlot(((ModType)this).Mod, "TideTurnerHelmet", (EquipType)0) && drawPlayer.body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "TideTurnerBreastplate", (EquipType)1))
		{
			Rectangle frame = drawPlayer.bodyFrame;
			texture = ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<TideTurnerBreastplate>()).Texture + "_Back", (AssetRequestMode)2).Value;
			int frameSize = texture.Height / 20;
			int drawX = (int)(drawInfo.Position.X + 2f + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY = (int)(drawInfo.Position.Y - 3f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			((DrawData)(ref val))._002Ector(texture, new Vector2((float)drawX, (float)drawY), (Rectangle?)frame, drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow), 0f, new Vector2((float)texture.Width / 2f + (float)((((Entity)drawPlayer).direction > 0) ? 2 : 0), (float)frameSize / 2f), 1f, drawInfo.playerEffect, 0f);
			val.shader = drawInfo.cBody;
			DrawData data = val;
			drawInfo.DrawDataCache.Add(data);
		}
		if (drawPlayer.HeldItem.type == ModContent.ItemType<PocketGuardian>())
		{
			SpriteEffects effects = (SpriteEffects)0;
			int offsetX = 2;
			int offsetY = 0;
			int frame2 = drawPlayer.bodyFrame.Y / 56;
			if (((Entity)drawPlayer).direction < 0)
			{
				effects = (SpriteEffects)1;
				offsetX = 4;
			}
			offsetY = ((Array.IndexOf(new int[7] { 5, 7, 8, 9, 14, 15, 16 }, frame2) != -1) ? 2 : 0);
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/HealerItems/PocketGuardian_Back", (AssetRequestMode)2).Value;
			int frameSize2 = texture.Height;
			int drawX2 = (int)(drawInfo.Position.X - (float)offsetX + 3f + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY2 = (int)(drawInfo.Position.Y - (float)offsetY - 1f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data2 = default(DrawData);
			((DrawData)(ref data2))._002Ector(texture, new Vector2((float)drawX2, (float)drawY2), (Rectangle?)null, drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow), 0f, new Vector2((float)texture.Width / 2f, (float)frameSize2 / 2f), 1f, effects, 0f);
			drawInfo.DrawDataCache.Add(data2);
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/HealerItems/PocketGuardian_Back_Glow", (AssetRequestMode)2).Value;
			DrawData data3 = default(DrawData);
			((DrawData)(ref data3))._002Ector(texture, new Vector2((float)drawX2, (float)drawY2), (Rectangle?)null, drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow), 0f, new Vector2((float)texture.Width / 2f, (float)frameSize2 / 2f), 1f, effects, 0f);
			drawInfo.DrawDataCache.Add(data3);
		}
		if (drawPlayer.HeldItem.type == ModContent.ItemType<SnarkyGun>())
		{
			SpriteEffects effects2 = (SpriteEffects)0;
			int offsetX2 = 2;
			int offsetY2 = 0;
			int frame3 = drawPlayer.bodyFrame.Y / 56;
			if (((Entity)drawPlayer).direction < 0)
			{
				effects2 = (SpriteEffects)1;
				offsetX2 = 4;
			}
			offsetY2 = ((Array.IndexOf(new int[7] { 5, 7, 8, 9, 14, 15, 16 }, frame3) != -1) ? 2 : 0);
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Donate/SnarkyGun_Back", (AssetRequestMode)2).Value;
			int frameSize3 = texture.Height;
			int drawX3 = (int)(drawInfo.Position.X - (float)offsetX2 + 3f + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			int drawY3 = (int)(drawInfo.Position.Y - (float)offsetY2 - 1f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			DrawData data4 = default(DrawData);
			((DrawData)(ref data4))._002Ector(texture, new Vector2((float)drawX3, (float)drawY3), (Rectangle?)null, drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow), 0f, new Vector2((float)texture.Width / 2f, (float)frameSize3 / 2f), 1f, effects2, 0f);
			drawInfo.DrawDataCache.Add(data4);
		}
		if (preDrawCount >= drawInfo.DrawDataCache.Count)
		{
			if (drawPlayer.backpack == EquipLoader.GetEquipSlot(((ModType)this).Mod, "ShinobiSigil", backType))
			{
				texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/ShinobiSigilBack_Glow", (AssetRequestMode)2).Value;
			}
			if (texture != null)
			{
				Vector2 drawPos = new Vector2((float)(int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawPlayer.bodyFrame.Width / 2) + (float)(((Entity)drawPlayer).width / 2)), (float)(int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)((Entity)drawPlayer).height - (float)drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2((float)(drawPlayer.bodyFrame.Width / 2), (float)(drawPlayer.bodyFrame.Height / 2));
				((DrawData)(ref val))._002Ector(texture, drawPos, (Rectangle?)drawPlayer.bodyFrame, color, drawPlayer.bodyRotation, drawInfo.bodyVect, 1f, drawInfo.playerEffect, 0f);
				val.shader = drawInfo.cBackpack;
				DrawData drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
		}
	}
}
