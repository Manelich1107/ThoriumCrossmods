using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.PlayerLayers;

public abstract class InstrumentLayerBase : PlayerDrawLayer
{
	public abstract bool Front { get; }

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		Item heldItem = drawInfo.heldItem;
		if (drawInfo.shadow != 0f || drawPlayer.JustDroppedAnItem || drawPlayer.frozen || heldItem.type <= 0 || drawPlayer.dead || (((Entity)drawPlayer).wet && heldItem.noWet))
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		Color instrumentColor = drawInfo.itemColor;
		if (instrumentColor == Color.Transparent)
		{
			instrumentColor = Lighting.GetColor((int)((drawInfo.Position.X + (float)((Entity)drawPlayer).width / 2f) / 16f), (int)((drawInfo.Position.Y + (float)((Entity)drawPlayer).width / 2f) / 16f));
		}
		Vector2 offset = Vector2.Zero;
		InstrumentLayerHelper.SetDrawingFront(Front);
		Texture2D texture = InstrumentLayerHelper.GetTexture(drawInfo, ref instrumentColor, ref offset);
		if (texture != null)
		{
			float drawX = (int)(drawInfo.Position.X + 1f + (float)((Entity)drawPlayer).width / 2f - Main.screenPosition.X);
			float drawY = (int)(drawInfo.Position.Y - 11f + (float)((Entity)drawPlayer).height / 2f - Main.screenPosition.Y);
			Vector2 position = default(Vector2);
			((Vector2)(ref position))._002Ector(drawX, drawY);
			offset += new Vector2(0f, drawInfo.mountOffSet);
			position += offset;
			DrawData data = default(DrawData);
			((DrawData)(ref data))._002Ector(texture, position, (Rectangle?)null, drawPlayer.GetImmuneAlphaPure(instrumentColor, drawInfo.shadow), 0f, Utils.Size(texture) / 2f, 1f, drawInfo.playerEffect, 0f);
			drawInfo.DrawDataCache.Add(data);
			Color glowmaskColor = Color.White;
			texture = InstrumentLayerHelper.GetTexture(drawInfo, ref glowmaskColor, ref offset, glowmask: true);
			if (texture != null)
			{
				((Vector2)(ref position))._002Ector(drawX, drawY);
				offset += new Vector2(0f, drawInfo.mountOffSet);
				position += offset;
				((DrawData)(ref data))._002Ector(texture, position, (Rectangle?)null, drawPlayer.GetImmuneAlphaPure(glowmaskColor, drawInfo.shadow), 0f, Utils.Size(texture) / 2f, 1f, drawInfo.playerEffect, 0f);
				drawInfo.DrawDataCache.Add(data);
			}
		}
	}
}
