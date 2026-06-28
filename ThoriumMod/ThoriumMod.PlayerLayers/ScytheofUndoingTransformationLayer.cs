using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class ScytheofUndoingTransformationLayer : PlayerDrawLayer
{
	public const int FrameCountTotal = 52;

	public const int FrameImpale = 14;

	public const int FrameCountHor = 8;

	public const int FrameCountVer = 7;

	public const int FrameHeight = 124;

	public const int FrameWidth = 196;

	private Asset<Texture2D> asset;

	public override void SetStaticDefaults()
	{
		asset = ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<ScytheofUndoing>()).Texture + "_Transformation", (AssetRequestMode)2);
	}

	public override Position GetDefaultPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return (Position)new Between((PlayerDrawLayer)null, PlayerDrawLayers.FirstVanillaLayer);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || !drawPlayer.GetThoriumPlayer().ItemScytheofUndoingTransformationOngoing)
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		int frame = drawPlayer.GetThoriumPlayer().itemScytheofUndoingTransformationFrame;
		Color color = Lighting.GetColor(Utils.ToTileCoordinates(((Entity)drawPlayer).Center));
		Vector2 position = default(Vector2);
		((Vector2)(ref position))._002Ector(drawInfo.Position.X - Main.screenPosition.X, drawInfo.Position.Y - Main.screenPosition.Y);
		position.X += ((Entity)drawPlayer).width / 2;
		position.X -= 98f;
		int offX = 43;
		if (frame >= 14)
		{
			offX -= 7;
		}
		position.X += ((Entity)drawPlayer).direction * offX;
		SpriteEffects effects = drawInfo.playerEffect;
		position.Y += drawPlayer.bodyFrame.Height;
		position.Y += ((Entity)drawPlayer).height / 2 - 5;
		position.Y -= 124f;
		if (Utils.ToDirectionInt(((Enum)effects).HasFlag((Enum)(object)(SpriteEffects)2)) == 1)
		{
			position.Y += ((Entity)drawPlayer).height / 2 + 1;
		}
		float bodyRotation = 0f;
		Rectangle sourceRect = default(Rectangle);
		((Rectangle)(ref sourceRect))._002Ector(0, 0, 196, 124);
		sourceRect.X = frame % 8 * 196;
		sourceRect.Y = frame / 8 * 124;
		position = Utils.Floor(position);
		DrawData drawData = default(DrawData);
		((DrawData)(ref drawData))._002Ector(asset.Value, position, (Rectangle?)sourceRect, color, bodyRotation, Vector2.Zero, 1f, effects, 0f);
		drawInfo.DrawDataCache.Add(drawData);
	}
}
