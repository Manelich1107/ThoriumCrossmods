using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

namespace ThoriumMod.UI;

internal class TrackerUIBreadcrumbs : UIElement
{
	public class BreadcrumbItem : UIPanel
	{
		private readonly Item _item;

		public BreadcrumbItem(Item item)
		{
			_item = item;
			((StyleDimension)(ref ((UIElement)this).Width)).Set(22f, 0f);
			((StyleDimension)(ref ((UIElement)this).Height)).Set(22f, 0f);
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			((UIPanel)this).DrawSelf(spriteBatch);
			if (!_item.IsAir)
			{
				if (((UIElement)this).IsMouseHovering)
				{
					Main.hoverItemName = $"{_item.HoverName} [Unlocks in shop]";
				}
				int itemType = _item.type;
				Main.instance.LoadItem(itemType);
				Texture2D texture2D = TextureAssets.Item[itemType].Value;
				CalculatedStyle dimensions = ((UIElement)this).GetOuterDimensions();
				Color drawColor = _item.GetAlpha(Color.White);
				DrawAnimation obj = Main.itemAnimations[itemType];
				Rectangle frame = ((obj != null) ? obj.GetFrame(texture2D, -1) : Utils.Frame(texture2D, 1, 1, 0, 0, 0, 0));
				float drawScale = 1f;
				if ((float)frame.Width > dimensions.Width || (float)frame.Height > dimensions.Width)
				{
					drawScale = ((frame.Width <= frame.Height) ? (dimensions.Width / (float)frame.Height) : (dimensions.Width / (float)frame.Width));
				}
				drawScale *= 1.5f;
				Vector2 drawPosition = ((CalculatedStyle)(ref dimensions)).Position();
				drawPosition.X += dimensions.Width * 1f / 2f - (float)frame.Width * drawScale / 2f;
				drawPosition.Y += dimensions.Height * 1f / 2f - (float)frame.Height * drawScale / 2f;
				spriteBatch.Draw(texture2D, drawPosition, (Rectangle?)frame, drawColor, 0f, Vector2.Zero, drawScale, (SpriteEffects)0, 0f);
			}
		}
	}

	private UIHoverImageButton _paginatorLeft;

	private UIHoverImageButton _paginatorRight;

	public void SetRewards(params int[] items)
	{
		((UIElement)this).RemoveAllChildren();
		int i = 1;
		((UIElement)this).Append((UIElement)(object)_paginatorLeft);
		foreach (int type in items)
		{
			BreadcrumbItem uiElement = new BreadcrumbItem(ContentSamples.ItemsByType[type]);
			((StyleDimension)(ref ((UIElement)uiElement).Left)).Set((float)i++ * 42f, 0f);
			((UIElement)this).Append((UIElement)(object)uiElement);
		}
		((StyleDimension)(ref ((UIElement)_paginatorRight).Left)).Set((float)i++ * 42f, 0f);
		((UIElement)this).Append((UIElement)(object)_paginatorRight);
		((StyleDimension)(ref base.Width)).Set((float)i * 42f - 20f, 0f);
		((StyleDimension)(ref base.Left)).Set(20f, 0f);
		((UIElement)this).Recalculate();
	}

	public void SetLeftPaginator(UIHoverImageButton paginator)
	{
		if (_paginatorLeft == null)
		{
			_paginatorLeft = paginator;
		}
	}

	public void SetRightPaginator(UIHoverImageButton paginator)
	{
		if (_paginatorRight == null)
		{
			_paginatorRight = paginator;
		}
	}
}
