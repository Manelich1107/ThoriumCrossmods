using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class BeardExtraLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.ArmOverItem);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || drawPlayer.invis || drawPlayer.ItemAnimationActive)
		{
			return false;
		}
		if (drawPlayer.beard <= 0 || (drawPlayer.head >= 0 && Sets.PreventBeardDraw[drawPlayer.head]))
		{
			return false;
		}
		int frame = drawPlayer.bodyFrame.Y / 56;
		return Array.IndexOf(new int[5] { 1, 2, 3, 4, 5 }, frame) == -1;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		EquipType beardType = (EquipType)14;
		int beard = drawPlayer.beard;
		Mod mod = (Mod)(object)ThoriumMod.mod;
		drawPlayer.GetThoriumPlayer();
		Texture2D texture = null;
		Color color = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		Rectangle frame = drawPlayer.bodyFrame;
		Vector2 drawPos = drawInfo.Position - Main.screenPosition + new Vector2((float)(((Entity)drawPlayer).width / 2 - frame.Width / 2), (float)(((Entity)drawPlayer).height - frame.Height) + 4f) + drawPlayer.headPosition;
		drawPos = Utils.Floor(drawPos);
		Vector2 origin = drawInfo.headVect;
		float rotation = drawPlayer.headRotation;
		if (beard == EquipLoader.GetEquipSlot(mod, "SpaceDwarfBeard", beardType))
		{
			color = drawPlayer.GetHairColor(true);
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Vanity/Contest/SpaceDwarfBeard_BeardExtra", (AssetRequestMode)2).Value;
		}
		if (texture != null)
		{
			DrawData val = default(DrawData);
			((DrawData)(ref val))._002Ector(texture, drawPos + origin, (Rectangle?)frame, color, rotation, origin, 1f, drawInfo.playerEffect, 0f);
			val.shader = drawInfo.cHead;
			DrawData drawData = val;
			drawInfo.DrawDataCache.Add(drawData);
		}
	}
}
