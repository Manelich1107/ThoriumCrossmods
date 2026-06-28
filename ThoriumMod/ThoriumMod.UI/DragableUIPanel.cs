using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace ThoriumMod.UI;

internal class DragableUIPanel : UIPanel
{
	private Vector2 offset;

	public bool dragging;

	public override void LeftMouseDown(UIMouseEvent evt)
	{
		((UIElement)this).LeftMouseDown(evt);
		DragStart(evt);
	}

	public override void LeftMouseUp(UIMouseEvent evt)
	{
		((UIElement)this).LeftMouseUp(evt);
		DragEnd(evt);
	}

	private void DragStart(UIMouseEvent evt)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		offset = new Vector2(evt.MousePosition.X - ((UIElement)this).Left.Pixels, evt.MousePosition.Y - ((UIElement)this).Top.Pixels);
		dragging = true;
	}

	private void DragEnd(UIMouseEvent evt)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Vector2 end = evt.MousePosition;
		dragging = false;
		((StyleDimension)(ref ((UIElement)this).Left)).Set(end.X - offset.X, 0f);
		((StyleDimension)(ref ((UIElement)this).Top)).Set(end.Y - offset.Y, 0f);
		((UIElement)this).Recalculate();
	}

	public override void Update(GameTime gameTime)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)this).Update(gameTime);
		if (((UIElement)this).ContainsPoint(Main.MouseScreen))
		{
			Main.LocalPlayer.mouseInterface = true;
		}
		if (dragging)
		{
			((StyleDimension)(ref ((UIElement)this).Left)).Set((float)Main.mouseX - offset.X, 0f);
			((StyleDimension)(ref ((UIElement)this).Top)).Set((float)Main.mouseY - offset.Y, 0f);
			((UIElement)this).Recalculate();
		}
		CalculatedStyle dimensions = ((UIElement)this).Parent.GetDimensions();
		Rectangle parentSpace = ((CalculatedStyle)(ref dimensions)).ToRectangle();
		dimensions = ((UIElement)this).GetDimensions();
		Rectangle val = ((CalculatedStyle)(ref dimensions)).ToRectangle();
		if (!((Rectangle)(ref val)).Intersects(parentSpace))
		{
			((UIElement)this).Left.Pixels = Utils.Clamp<float>(((UIElement)this).Left.Pixels, 0f, (float)((Rectangle)(ref parentSpace)).Right - ((UIElement)this).Width.Pixels);
			((UIElement)this).Top.Pixels = Utils.Clamp<float>(((UIElement)this).Top.Pixels, 0f, (float)((Rectangle)(ref parentSpace)).Bottom - ((UIElement)this).Height.Pixels);
			((UIElement)this).Recalculate();
		}
	}
}
