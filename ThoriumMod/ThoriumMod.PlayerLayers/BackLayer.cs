using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class BackLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.BackAcc);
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
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		ThoriumPlayer modPlayer = drawPlayer.GetThoriumPlayer();
		Color color = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		Texture2D texture = null;
		EquipType backType = (EquipType)5;
		if (drawPlayer.back == EquipLoader.GetEquipSlot(((ModType)this).Mod, "CephalopodSuit_Back", backType))
		{
			color *= modPlayer.setVanityCephalopodTimer;
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/CephalopodSuit_Glow3", (AssetRequestMode)2).Value;
		}
		else if (drawPlayer.back == EquipLoader.GetEquipSlot(((ModType)this).Mod, "CyberPunkSuit_Back", backType))
		{
			int cyber = modPlayer.GetCyberPunkValue();
			if (cyber >= 0 && cyber <= 3)
			{
				texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/CyberSetBack_Glow" + cyber, (AssetRequestMode)2).Value;
			}
		}
		if (texture != null)
		{
			Vector2 drawPos = new Vector2((float)(int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawPlayer.bodyFrame.Width / 2) + (float)(((Entity)drawPlayer).width / 2)), (float)(int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)((Entity)drawPlayer).height - (float)drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2((float)(drawPlayer.bodyFrame.Width / 2), (float)(drawPlayer.bodyFrame.Height / 2));
			DrawData val = default(DrawData);
			((DrawData)(ref val))._002Ector(texture, drawPos, (Rectangle?)drawPlayer.bodyFrame, color, drawPlayer.bodyRotation, drawInfo.bodyVect, 1f, drawInfo.playerEffect, 0f);
			val.shader = drawInfo.cBack;
			DrawData drawData = val;
			drawInfo.DrawDataCache.Add(drawData);
		}
	}
}
