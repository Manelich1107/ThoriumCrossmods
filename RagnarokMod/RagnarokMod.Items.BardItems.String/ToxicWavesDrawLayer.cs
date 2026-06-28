using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace RagnarokMod.Items.BardItems.String;

public class ToxicWavesDrawLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.HeldItem);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Player player = drawInfo.drawPlayer;
		return player.HeldItem?.type == ModContent.ItemType<ToxicWaves>() && player.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<ToxicWavesRiff>();
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Player player = drawInfo.drawPlayer;
		Texture2D tex = ModContent.Request<Texture2D>("RagnarokMod/Items/BardItems/String/ToxicWavesAlt", (AssetRequestMode)2).Value;
		Vector2 drawPos = drawInfo.ItemLocation - Main.screenPosition;
		Vector2 origin = ((((Entity)player).direction == -1) ? new Vector2((float)tex.Width, (float)tex.Height) : new Vector2(0f, (float)tex.Height));
		DrawData dd = default(DrawData);
		((DrawData)(ref dd))._002Ector(tex, drawPos, (Rectangle?)tex.Bounds, drawInfo.colorArmorBody, player.itemRotation, origin, player.HeldItem.scale, (SpriteEffects)(((Entity)player).direction == -1), 0f);
		drawInfo.DrawDataCache.Add(dd);
	}
}
