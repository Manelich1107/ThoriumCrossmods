using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class ScytheofUndoingHeldLayer : PlayerDrawLayer
{
	private Asset<Texture2D> asset;

	public override void SetStaticDefaults()
	{
		asset = ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<ScytheofUndoing>()).Texture + "_HeldItem", (AssetRequestMode)2);
	}

	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new BeforeParent(PlayerDrawLayers.Leggings);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		Item heldItem = drawInfo.heldItem;
		bool holdingSuitableItem = heldItem.type == ModContent.ItemType<ScytheofUndoing>() && drawPlayer.GetThoriumPlayer().buffScytheofUndoingTransformationActive && drawPlayer.itemAnimation == 0 && !drawPlayer.pulley;
		if (!drawPlayer.CanVisuallyHoldItem(heldItem))
		{
			holdingSuitableItem = false;
		}
		if (drawInfo.shadow != 0f || drawPlayer.JustDroppedAnItem || drawPlayer.frozen || !holdingSuitableItem || heldItem.type <= 0 || drawPlayer.dead || (((Entity)drawPlayer).wet && heldItem.noWet))
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D weaponGlow = asset.Value;
		DrawData drawData = GetScytheItemDrawData(drawInfo, weaponGlow);
		drawInfo.DrawDataCache.Add(drawData);
	}

	private static DrawData GetScytheItemDrawData(PlayerDrawSet drawInfo, Texture2D texture)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		Item heldItem = drawInfo.heldItem;
		float adjustedItemScale = drawPlayer.GetAdjustedItemScale(heldItem);
		Rectangle sourceRect = Utils.Frame(texture, 1, 1, 0, 0, 0, 0);
		int dir = ((Entity)drawPlayer).direction;
		int offX = dir * -sourceRect.Width / 4 * 2;
		if (dir == -1)
		{
			offX += ((Entity)drawPlayer).width;
		}
		Vector2 itemOffset = Vector2.Zero;
		ItemLoader.HoldoutOrigin(drawInfo.drawPlayer, ref itemOffset);
		int handOffX = (int)itemOffset.X + dir * 30;
		float handOffY = itemOffset.Y + drawPlayer.gravDir * 10f;
		offX += handOffX;
		Vector2 offsetHand = Main.OffsetsPlayerOffhand[drawPlayer.bodyFrame.Y / 56] - new Vector2(14f, 20f);
		_ = ((Entity)drawPlayer).direction;
		_ = 1;
		if (drawPlayer.gravDir != 1f)
		{
			offsetHand.Y -= ((Entity)drawPlayer).height;
		}
		offX += (int)offsetHand.X;
		handOffY += offsetHand.Y * drawPlayer.gravDir;
		if (drawPlayer.sitting.isSitting)
		{
			handOffY += -4f * drawPlayer.gravDir;
		}
		Vector2 position = drawInfo.Position + new Vector2(0f, 20f) - Main.screenPosition;
		position = Utils.Floor(position);
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)((dir == -1) ? sourceRect.Width : 0), (float)((drawPlayer.gravDir == -1f) ? (2 * sourceRect.Height) : sourceRect.Height));
		origin -= new Vector2((float)offX, handOffY + (float)sourceRect.Height - 2f + drawInfo.mountOffSet - (16f + (float)((drawPlayer.gravDir != -1f) ? 4 : 0)));
		return new DrawData(texture, position, (Rectangle?)sourceRect, drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow), drawPlayer.bodyRotation, origin, adjustedItemScale, drawInfo.itemEffect, 0f);
	}
}
