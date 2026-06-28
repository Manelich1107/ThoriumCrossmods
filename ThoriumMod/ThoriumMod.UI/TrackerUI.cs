using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Contracts;
using ThoriumMod.UI.Core;

namespace ThoriumMod.UI;

internal class TrackerUI : ToggableUI
{
	private DragableUIPanel _basePanel;

	private UIText _contractTitle;

	private UIText _contractDescription;

	private UIImageFramed _contractImage;

	private TrackerUIBreadcrumbs _breadcrumbs;

	private int _currentContractIndex;

	internal const float PADDING = 10f;

	internal const float BASE_WIDTH = 500f;

	internal const float BASE_HEIGHT = 400f;

	internal const float BTN_SIZE = 22f;

	internal const float CONTRACT_FRAME_SIZE = 72f;

	internal const float TITLE_WRAP_SIZE = 458f;

	public override void ToggleUI(UserInterface theInterface, UIState uiStateInstance = null)
	{
		base.ToggleUI(theInterface, uiStateInstance);
		if (Visible)
		{
			_currentContractIndex = 0;
			UpdateUiInformation();
		}
	}

	public override void OnInitialize()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Expected O, but got Unknown
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Expected O, but got Unknown
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Expected O, but got Unknown
		_basePanel = new DragableUIPanel();
		((UIElement)_basePanel).SetPadding(0f);
		((StyleDimension)(ref ((UIElement)_basePanel).Left)).Set(400f, 0f);
		((StyleDimension)(ref ((UIElement)_basePanel).Top)).Set(100f, 0f);
		((StyleDimension)(ref ((UIElement)_basePanel).Width)).Set(500f, 0f);
		((StyleDimension)(ref ((UIElement)_basePanel).Height)).Set(400f, 0f);
		((UIPanel)_basePanel).BackgroundColor = new Color(73, 94, 171);
		_contractImage = new UIImageFramed(TextureAssets.MagicPixel, new Rectangle(0, 0, 0, 0));
		((StyleDimension)(ref ((UIElement)_contractImage).Left)).Set(14f, 0f);
		((StyleDimension)(ref ((UIElement)_contractImage).Top)).Set(14f, 0f);
		((StyleDimension)(ref ((UIElement)_contractImage).Width)).Set(64f, 0f);
		((StyleDimension)(ref ((UIElement)_contractImage).Height)).Set(64f, 0f);
		((UIElement)_basePanel).Append((UIElement)(object)_contractImage);
		UIImage monsterFrame = new UIImage(ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Border", (AssetRequestMode)1));
		((StyleDimension)(ref ((UIElement)monsterFrame).Left)).Set(10f, 0f);
		((StyleDimension)(ref ((UIElement)monsterFrame).Top)).Set(10f, 0f);
		((StyleDimension)(ref ((UIElement)monsterFrame).Width)).Set(72f, 0f);
		((StyleDimension)(ref ((UIElement)monsterFrame).Height)).Set(72f, 0f);
		((UIElement)_basePanel).Append((UIElement)(object)monsterFrame);
		_contractTitle = new UIText("<Title>", 1f, false);
		((StyleDimension)(ref ((UIElement)_contractTitle).Left)).Set(92f, 0f);
		((StyleDimension)(ref ((UIElement)_contractTitle).Top)).Set(10f, 0f);
		((UIElement)_basePanel).Append((UIElement)(object)_contractTitle);
		UIPanel descriptionHolder = new UIPanel();
		((StyleDimension)(ref ((UIElement)descriptionHolder).Left)).Set(10f, 0f);
		((StyleDimension)(ref ((UIElement)descriptionHolder).Top)).Set(92f, 0f);
		((StyleDimension)(ref ((UIElement)descriptionHolder).Width)).Set(-20f, 1f);
		((StyleDimension)(ref ((UIElement)descriptionHolder).Height)).Set(-102f, 1f);
		((UIElement)_basePanel).Append((UIElement)(object)descriptionHolder);
		_breadcrumbs = new TrackerUIBreadcrumbs();
		((StyleDimension)(ref ((UIElement)_breadcrumbs).Top)).Set(46f, 0f);
		((StyleDimension)(ref ((UIElement)_breadcrumbs).Height)).Set(22f, 0f);
		((UIElement)_breadcrumbs).HAlign = 0.5f;
		((UIElement)_basePanel).Append((UIElement)(object)_breadcrumbs);
		_contractDescription = new UIText("<Description>", 1f, false);
		((UIElement)descriptionHolder).Append((UIElement)(object)_contractDescription);
		UIHoverImageButton closeButton = new UIHoverImageButton(Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete", (AssetRequestMode)1), "Close");
		((StyleDimension)(ref ((UIElement)closeButton).Left)).Set(468f, 0f);
		((StyleDimension)(ref ((UIElement)closeButton).Top)).Set(10f, 0f);
		((StyleDimension)(ref ((UIElement)closeButton).Width)).Set(22f, 0f);
		((StyleDimension)(ref ((UIElement)closeButton).Height)).Set(22f, 0f);
		((UIElement)closeButton).OnLeftClick += new MouseEvent(CloseButtonClicked);
		((UIElement)_basePanel).Append((UIElement)(object)closeButton);
		UIHoverImageButton paginatorLeft = new UIHoverImageButton(ModContent.Request<Texture2D>("ThoriumMod/UI/Common/ButtonPlayFlipped", (AssetRequestMode)1), "Previous");
		((StyleDimension)(ref ((UIElement)paginatorLeft).Width)).Set(22f, 0f);
		((StyleDimension)(ref ((UIElement)paginatorLeft).Height)).Set(22f, 0f);
		((UIElement)paginatorLeft).OnLeftClick += new MouseEvent(LeftButtonClicked);
		_breadcrumbs.SetLeftPaginator(paginatorLeft);
		UIHoverImageButton paginatorRight = new UIHoverImageButton(Main.Assets.Request<Texture2D>("Images/UI/ButtonPlay", (AssetRequestMode)1), "Next");
		((StyleDimension)(ref ((UIElement)paginatorRight).Width)).Set(22f, 0f);
		((StyleDimension)(ref ((UIElement)paginatorRight).Height)).Set(22f, 0f);
		((UIElement)paginatorRight).OnLeftClick += new MouseEvent(RightButtonClicked);
		_breadcrumbs.SetRightPaginator(paginatorRight);
		((UIElement)this).Append((UIElement)(object)_basePanel);
	}

	private void UpdateUiInformation()
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		if (_currentContractIndex >= 0 && _currentContractIndex < ContractVault.AvailableCount)
		{
			MonsterContract contract = (from c in ContractVault.AvailableContracts
				orderby (int)c.Criterion, c.Difficulty
				select c).ElementAt(_currentContractIndex);
			string wrappedTitle = FontAssets.MouseText.Value.CreateWrappedText(((object)ContractVault.GetContractTitle(contract)).ToString(), 458f);
			_contractTitle.SetText(wrappedTitle);
			string wrappedDescription = FontAssets.MouseText.Value.CreateWrappedText(((object)ContractVault.GetContractDescription(contract)).ToString(), 458f);
			_contractDescription.SetText(wrappedDescription);
			_breadcrumbs.SetRewards(contract.Rewards.Select((ContractReward r) => r.Item).ToArray());
			int x = ((!contract.IsCompleted) ? 64 : 0);
			Rectangle frame = default(Rectangle);
			((Rectangle)(ref frame))._002Ector(x, 0, 64, 64);
			_contractImage.SetImage(contract.Image, frame);
		}
	}

	private void CloseButtonClicked(UIMouseEvent evt, UIElement listeningElement)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.MenuOpen, (Vector2?)null, (SoundUpdateCallback)null);
		ToggleUI(ThoriumUISystem._trackerUserInterface);
	}

	private void LeftButtonClicked(UIMouseEvent evt, UIElement listeningElement)
	{
		if (_currentContractIndex > 0)
		{
			_currentContractIndex--;
			UpdateUiInformation();
		}
	}

	private void RightButtonClicked(UIMouseEvent evt, UIElement listeningElement)
	{
		if (_currentContractIndex < ContractVault.AvailableCount - 1)
		{
			_currentContractIndex++;
			UpdateUiInformation();
		}
	}
}
