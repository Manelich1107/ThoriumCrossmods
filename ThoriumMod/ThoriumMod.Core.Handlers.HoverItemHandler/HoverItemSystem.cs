using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Items.ZRemoved;

namespace ThoriumMod.Core.Handlers.HoverItemHandler;

public class HoverItemSystem : ModSystem
{
	public static HoverItemData Data { get; private set; }

	public static void QueueHoverItem(int type, int stack)
	{
		Player localPlayer = Main.LocalPlayer;
		localPlayer.cursorItemIconID = ModContent.ItemType<HoverItemDummy>();
		localPlayer.cursorItemIconText = "";
		localPlayer.cursorItemIconEnabled = true;
		Data = new HoverItemData(type, stack);
	}

	public override void PostUpdateInput()
	{
		Data = new HoverItemData(0, 0);
	}

	public override void PostDrawInterface(SpriteBatch spriteBatch)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		int type = Data.Type;
		int stack = Data.Stack;
		if (type > 0 && stack > 0)
		{
			Texture2D texture = TextureAssets.Item[type].Value;
			DrawAnimation obj = Main.itemAnimations[type];
			Rectangle frame = ((obj != null) ? obj.GetFrame(texture, -1) : Utils.Frame(texture, 1, 1, 0, 0, 0, 0));
			Vector2 pos = Main.MouseScreen + new Vector2(12f, 12f);
			Vector2 drawPos = pos + new Vector2(16f, 16f);
			Vector2 origin = Utils.Size(frame) / 2f;
			spriteBatch.Draw(texture, drawPos, (Rectangle?)frame, Color.White, 0f, origin, 1f, (SpriteEffects)0, 0f);
			if (stack > 1)
			{
				Vector2 textPos = pos + new Vector2(32f, 40f);
				Utils.DrawBorderString(spriteBatch, stack.ToString(), textPos, Color.White, 0.8f, 1f, 1f, -1);
			}
		}
	}
}
