using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Utilities;

internal static class ItemHelper
{
	/// <summary>
	/// Draws a texture for an item dropped in the world. Use in <see cref="M:Terraria.ModLoader.ModItem.PostDrawInWorld(Microsoft.Xna.Framework.Graphics.SpriteBatch,Microsoft.Xna.Framework.Color,Microsoft.Xna.Framework.Color,System.Single,System.Single,System.Int32)" />
	/// </summary>
	public static void BasicInWorldDraw(this Item item, SpriteBatch spriteBatch, Texture2D texture, Color color, float rotation, float scale)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		BasicInWorldDraw(spriteBatch, item.type, ((Entity)item).position, ((Entity)item).Size, texture, color, rotation, scale);
	}

	/// <summary>
	/// Draws a texture like an item dropped in the world.
	/// </summary>
	public static void BasicInWorldDraw(SpriteBatch spriteBatch, int type, Vector2 position, Vector2 size, Texture2D texture, Color color, float rotation, float scale)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		DrawAnimation obj = Main.itemAnimations[type];
		Rectangle sourceRect = ((obj != null) ? obj.GetFrame(texture, -1) : Utils.Frame(texture, 1, 1, 0, 0, 0, 0));
		Vector2 origin = Utils.Size(sourceRect) / 2f;
		spriteBatch.Draw(texture, new Vector2(position.X - Main.screenPosition.X + size.X * 0.5f, position.Y - Main.screenPosition.Y + size.Y - (float)sourceRect.Height * 0.5f), (Rectangle?)sourceRect, color, rotation, origin, scale, (SpriteEffects)0, 0f);
	}
}
