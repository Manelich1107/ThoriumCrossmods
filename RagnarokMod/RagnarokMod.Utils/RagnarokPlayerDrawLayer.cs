using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace RagnarokMod.Utils;

public class RagnarokPlayerDrawLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.Head);
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Player player = drawInfo.drawPlayer;
		RagnarokModPlayer modPlayer = player.GetModPlayer<RagnarokModPlayer>();
		if (modPlayer.bloodflareHealer || modPlayer.bloodflareBard)
		{
			Vector2 pos = ((Entity)player).Top - Main.screenPosition + new Vector2(0f, -20f);
			string text = modPlayer.bloodflarebloodlust.ToString();
			Utils.DrawBorderString(Main.spriteBatch, text, pos, Color.Red, 1f, 0.5f, 0.5f, -1);
		}
	}
}
