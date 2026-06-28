using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.Vanity.Contest;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class LegsLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.Leggings);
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
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		EquipType legsType = (EquipType)2;
		int legs = drawPlayer.legs;
		Mod mod = (Mod)(object)ThoriumMod.mod;
		ThoriumPlayer modPlayer = drawPlayer.GetThoriumPlayer();
		Color color = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		Texture2D texture = null;
		int shader = drawInfo.cLegs;
		if (modPlayer.setVanityDarkNexus)
		{
			color *= modPlayer.setVanityDarkNexusTimer;
			texture = mod.Assets.Request<Texture2D>("Glow/DarkNexusLeggings_Glow", (AssetRequestMode)2).Value;
		}
		else if (modPlayer.setVanityCephalopod)
		{
			color *= modPlayer.setVanityCephalopodTimer;
			texture = mod.Assets.Request<Texture2D>("Glow/CephalopodLeggings_Glow", (AssetRequestMode)2).Value;
		}
		else if (legs == EquipLoader.GetEquipSlot(mod, "CyberPunkLeggings", legsType))
		{
			int cyber = modPlayer.GetCyberPunkValue();
			if (cyber >= 0 && cyber <= 3)
			{
				texture = mod.Assets.Request<Texture2D>("Glow/CyberSetLegs_Glow" + cyber, (AssetRequestMode)2).Value;
			}
		}
		else if (legs == EquipLoader.GetEquipSlot(mod, "ConduitLeggings", legsType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/ConduitSetLegs_Glow", (AssetRequestMode)2).Value;
		}
		else if (legs == EquipLoader.GetEquipSlot(mod, "GeodeGreaves", legsType))
		{
			color = new Color(255, 255, 255, 0) * 0.75f;
			texture = mod.Assets.Request<Texture2D>("Glow/GeodeGreaves_Glow", (AssetRequestMode)2).Value;
		}
		else if (legs == EquipLoader.GetEquipSlot(mod, "PyromancerLeggings", legsType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/PyroSetLegs_Glow", (AssetRequestMode)2).Value;
		}
		else if (legs == EquipLoader.GetEquipSlot(mod, "ShadeMasterTreads", legsType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/ShadeMasterSetLegs_Glow", (AssetRequestMode)2).Value;
		}
		else if (legs == EquipLoader.GetEquipSlot(mod, "SunnySandals", legsType) || legs == SunnySandals.legSlotFemale)
		{
			color = drawInfo.colorArmorLegs;
			shader = modPlayer.cLegsCached;
			texture = ((!drawPlayer.Male) ? mod.Assets.Request<Texture2D>("Items/Vanity/Contest/SunnySandalsFemale_Legs_Dyed", (AssetRequestMode)2).Value : mod.Assets.Request<Texture2D>("Items/Vanity/Contest/SunnySandals_Legs_Dyed", (AssetRequestMode)2).Value);
		}
		if (texture != null)
		{
			if (drawInfo.isSitting && (!PlayerLayerHelper.ShouldOverrideLegs_CheckShoes(ref drawInfo) || drawPlayer.wearsRobe))
			{
				PlayerLayerHelper.DrawSittingLegsMethod(ref drawInfo, texture, color, shader);
				return;
			}
			Vector2 drawPos = drawInfo.Position - Main.screenPosition + new Vector2((float)(((Entity)drawPlayer).width / 2 - drawPlayer.legFrame.Width / 2), (float)(((Entity)drawPlayer).height - drawPlayer.legFrame.Height) + 4f) + drawPlayer.legPosition;
			Vector2 legsOffset = drawInfo.legVect;
			DrawData val = default(DrawData);
			((DrawData)(ref val))._002Ector(texture, Utils.Floor(drawPos) + legsOffset, (Rectangle?)drawPlayer.legFrame, color, drawPlayer.legRotation, legsOffset, 1f, drawInfo.playerEffect, 0f);
			val.shader = shader;
			DrawData drawData = val;
			drawInfo.DrawDataCache.Add(drawData);
		}
	}
}
