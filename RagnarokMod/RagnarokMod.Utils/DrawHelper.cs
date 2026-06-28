using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace RagnarokMod.Utils;

public static class DrawHelper
{
	public static bool DrawItemInWorldScaled(Item item, SpriteBatch spriteBatch, Color lightColor, ref float rotation, ref float scale, float targetScale)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		scale = targetScale;
		Texture2D texture = TextureAssets.Item[item.type].Value;
		float scaledHeight = (float)texture.Height * scale;
		Vector2 position = ((Entity)item).TopLeft - Main.screenPosition;
		position.Y += (float)((Entity)item).height - scaledHeight;
		spriteBatch.Draw(texture, position, (Rectangle?)null, lightColor, rotation, Vector2.Zero, scale, (SpriteEffects)0, 0f);
		return false;
	}
}
