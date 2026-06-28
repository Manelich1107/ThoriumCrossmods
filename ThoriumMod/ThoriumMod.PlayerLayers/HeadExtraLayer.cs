using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class HeadExtraLayer : PlayerDrawLayer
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || drawPlayer.invis || drawInfo.hideEntirePlayer || drawPlayer.ItemAnimationActive)
		{
			return false;
		}
		int frame = drawPlayer.bodyFrame.Y / 56;
		return Array.IndexOf(new int[5] { 1, 2, 3, 4, 5 }, frame) == -1;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		EquipType headType = (EquipType)0;
		int head = drawPlayer.head;
		Mod mod = (Mod)(object)ThoriumMod.mod;
		drawPlayer.GetThoriumPlayer();
		Texture2D texture = null;
		Color color = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		Rectangle frame = drawPlayer.bodyFrame;
		Vector2 drawPos = drawInfo.Position - Main.screenPosition + new Vector2((float)(((Entity)drawPlayer).width / 2 - frame.Width / 2), (float)(((Entity)drawPlayer).height - frame.Height) + 4f) + drawPlayer.headPosition;
		drawPos = Utils.Floor(drawPos);
		Vector2 origin = drawInfo.headVect;
		float rotation = drawPlayer.headRotation;
		if (head == EquipLoader.GetEquipSlot(mod, "DannyLamentMask", headType))
		{
			color = Lighting.GetColor(Utils.ToTileCoordinates(((Entity)drawPlayer).Center));
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Dev/DannyLamentMask_HeadExtra", (AssetRequestMode)2).Value;
		}
		else if (head == EquipLoader.GetEquipSlot(mod, "PhantomThiefWig", headType))
		{
			color = drawInfo.colorArmorHead;
			texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Donate/PhantomThiefWig_HeadExtra", (AssetRequestMode)2).Value;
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
