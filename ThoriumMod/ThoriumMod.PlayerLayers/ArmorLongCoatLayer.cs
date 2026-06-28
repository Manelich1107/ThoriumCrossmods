using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class ArmorLongCoatLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.ArmorLongCoat);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || drawPlayer.invis)
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		EquipType bodyType = (EquipType)1;
		Mod mod = (Mod)(object)ThoriumMod.mod;
		drawPlayer.GetThoriumPlayer();
		Texture2D texture = null;
		int shader = drawInfo.cBody;
		Color color = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		Rectangle frame = drawPlayer.legFrame;
		Vector2 position = new Vector2((float)(int)(drawInfo.Position.X - Main.screenPosition.X - (float)(frame.Width / 2) + (float)(((Entity)drawPlayer).width / 2)), (float)(int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)((Entity)drawPlayer).height - (float)frame.Height + 4f)) + drawPlayer.legPosition;
		Vector2 origin = drawInfo.legVect;
		float rotation = drawPlayer.legRotation;
		if (drawPlayer.body == EquipLoader.GetEquipSlot(mod, "Sundress", bodyType))
		{
			color = drawInfo.colorArmorBody;
			string filePath = (drawPlayer.Male ? "Items/Vanity/Contest/Sundress_ArmorLongCoat" : "Items/Vanity/Contest/Sundress_FemaleArmorLongCoat");
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>(filePath, (AssetRequestMode)2).Value;
		}
		if (texture != null)
		{
			DrawData val = default(DrawData);
			if (drawInfo.isSitting)
			{
				Vector2 legsOffset = drawInfo.legsOffset;
				Vector2 sittingPosition = position;
				sittingPosition += legsOffset;
				sittingPosition.X += 2 * ((Entity)drawPlayer).direction;
				frame.Y = frame.Height * 5;
				((DrawData)(ref val))._002Ector(texture, sittingPosition + origin, (Rectangle?)frame, color, rotation, origin, 1f, drawInfo.playerEffect, 0f);
				val.shader = shader;
				DrawData sittingDrawData = val;
				drawInfo.DrawDataCache.Add(sittingDrawData);
			}
			else
			{
				((DrawData)(ref val))._002Ector(texture, position + origin, (Rectangle?)frame, color, rotation, origin, 1f, drawInfo.playerEffect, 0f);
				val.shader = shader;
				DrawData drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
		}
	}
}
