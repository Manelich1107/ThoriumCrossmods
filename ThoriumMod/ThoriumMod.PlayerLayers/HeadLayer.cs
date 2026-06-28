using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class HeadLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.Head);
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
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		EquipType headType = (EquipType)0;
		int head = drawPlayer.head;
		Mod mod = (Mod)(object)ThoriumMod.mod;
		ThoriumPlayer modPlayer = drawPlayer.GetThoriumPlayer();
		Texture2D texture = null;
		Color originalColor = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		Color color = originalColor;
		Rectangle frame = drawPlayer.bodyFrame;
		Vector2 drawPos = drawInfo.Position - Main.screenPosition + new Vector2((float)(((Entity)drawPlayer).width / 2 - frame.Width / 2), (float)(((Entity)drawPlayer).height - frame.Height) + 4f) + drawPlayer.headPosition;
		drawPos = Utils.Floor(drawPos);
		Vector2 origin = drawInfo.headVect;
		float rotation = drawPlayer.headRotation;
		int shader = drawInfo.cHead;
		if (modPlayer.setVanityFolv)
		{
			color *= modPlayer.setVanityFolvTimer;
			texture = mod.Assets.Request<Texture2D>("Glow/FolvsAncientHat_Glow" + (modPlayer.setVanityFolvStage + 1), (AssetRequestMode)2).Value;
		}
		else if (modPlayer.setVanityDarkNexus)
		{
			color *= modPlayer.setVanityDarkNexusTimer;
			texture = mod.Assets.Request<Texture2D>("Glow/DarkNexusMask_Glow", (AssetRequestMode)2).Value;
		}
		else if (modPlayer.setVanityProtogen)
		{
			color *= modPlayer.setVanityProtogenTimer;
			texture = mod.Assets.Request<Texture2D>("Glow/Protogen_Glow", (AssetRequestMode)2).Value;
		}
		else if (modPlayer.setVanityCephalopod)
		{
			color *= modPlayer.setVanityCephalopodTimer;
			texture = mod.Assets.Request<Texture2D>("Glow/CephalopodHelmet_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "ProspectorHeadgear", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/ProspectorSetHead_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "LightAutomatonMask", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/LightAutomatonSetHead_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "SnarbolaxCap", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/SnarbolaxSetHead_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "CyberPunkHeadset", headType))
		{
			int cyber = modPlayer.GetCyberPunkValue();
			if (cyber >= 0 && cyber <= 3)
			{
				texture = mod.Assets.Request<Texture2D>("Glow/CyberSetHead_Glow" + cyber, (AssetRequestMode)2).Value;
			}
			int frameHeight = texture.Height / 16;
			int startY = frameHeight * modPlayer.cyberPunkHeadsetFrame;
			((Rectangle)(ref frame))._002Ector(0, startY, texture.Width, frameHeight);
			int bodyFrame = drawPlayer.bodyFrame.Y / drawPlayer.bodyFrame.Height;
			drawPos += Main.OffsetsPlayerHeadgear[bodyFrame] + new Vector2((float)(((Entity)drawPlayer).direction * 4), -2f);
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "ConduitHelmet", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/ConduitSetHead_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "ShootingStarHat", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/ShootingStarSetHead_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "GeodeHelmet", headType))
		{
			color = new Color(255, 255, 255, 0) * 0.75f;
			texture = mod.Assets.Request<Texture2D>("Glow/GeodeHelmet_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "TideHunterCap", headType))
		{
			color *= 0.33f;
			texture = mod.Assets.Request<Texture2D>("Glow/TideHunterSetHead_Glow_Outer", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "Sunhat", headType))
		{
			color = drawInfo.colorArmorHead;
			shader = modPlayer.cHeadCached;
			texture = mod.Assets.Request<Texture2D>("Items/Vanity/Contest/Sunhat_Head_Dyed", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "WarlockHood", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/WarlockSetHead_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "PyromancerCowl", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/PyroSetHead_Glow1", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "MagmaSeersMask", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/PyroSetHead_Glow2", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "ShadeMasterMask", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/ShadeMasterSetHead_Glow", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "BioTechHood", headType))
		{
			texture = mod.Assets.Request<Texture2D>("Glow/BioTechSetHead_Glow", (AssetRequestMode)2).Value;
			int frameHeight2 = texture.Height / 6;
			int startY2 = frameHeight2 * modPlayer.bioTechHoodFrame;
			((Rectangle)(ref frame))._002Ector(0, startY2, texture.Width, frameHeight2);
			int bodyFrame2 = drawPlayer.bodyFrame.Y / drawPlayer.bodyFrame.Height;
			drawPos += Main.OffsetsPlayerHeadgear[bodyFrame2] + new Vector2((float)(((Entity)drawPlayer).direction * 4), -2f);
		}
		if (texture != null)
		{
			DrawData val = default(DrawData);
			((DrawData)(ref val))._002Ector(texture, drawPos + origin, (Rectangle?)frame, color, rotation, origin, 1f, drawInfo.playerEffect, 0f);
			val.shader = shader;
			DrawData drawData = val;
			drawInfo.DrawDataCache.Add(drawData);
			if (head == EquipLoader.GetEquipSlot(mod, "TideHunterCap", headType))
			{
				color = originalColor * 0.66f;
				texture = mod.Assets.Request<Texture2D>("Glow/TideHunterSetHead_Glow_Middle", (AssetRequestMode)2).Value;
				((DrawData)(ref val))._002Ector(texture, drawPos + origin, (Rectangle?)frame, color, rotation, origin, 1f, drawInfo.playerEffect, 0f);
				val.shader = shader;
				drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
				color = originalColor;
				texture = mod.Assets.Request<Texture2D>("Glow/TideHunterSetHead_Glow_Inner", (AssetRequestMode)2).Value;
				((DrawData)(ref val))._002Ector(texture, drawPos + origin, (Rectangle?)frame, color, rotation, origin, 1f, drawInfo.playerEffect, 0f);
				val.shader = shader;
				drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
		}
	}
}
