using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace ThoriumMod.Bestiary.InfoElements;

/// <summary>
/// Base class for all thorium info elements to easier reference them (via <see cref="P:ThoriumMod.Bestiary.InfoElements.InfoElementBase`1.Instance" />).
/// <br />Icon should be 30x30
/// </summary>
/// <typeparam name="T">The class itself (used to access Instance with)</typeparam>
public abstract class InfoElementBase<T> : IBestiaryInfoElement, ILoadable, IAutoload<AutoloadImpl> where T : IBestiaryInfoElement, new()
{
	private static T _instance;

	public static T Instance
	{
		get
		{
			T instance = _instance;
			if (instance == null)
			{
				return _instance = new T();
			}
			return instance;
		}
	}

	public string ImagePath { get; init; }

	public LocalizedText NameText { get; init; }

	public InfoElementBase()
	{
	}

	public static LocalizedText GetLocalization(string name)
	{
		return ((Mod)ThoriumMod.mod).GetLocalization("Bestiary.InfoElements." + name, (Func<string>)null);
	}

	public virtual UIElement GetFilterImage()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		return (UIElement)new UIImage(ModContent.Request<Texture2D>(ImagePath, (AssetRequestMode)1))
		{
			HAlign = 0.5f,
			VAlign = 0.5f
		};
	}

	public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		UIElement uIElement = (UIElement)new UIPanel(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Stat_Panel", (AssetRequestMode)1), (Asset<Texture2D>)null, 12, 7)
		{
			Width = new StyleDimension(-14f, 1f),
			Height = new StyleDimension(34f, 0f),
			BackgroundColor = new Color(43, 56, 101),
			BorderColor = Color.Transparent,
			Left = new StyleDimension(5f, 0f)
		};
		uIElement.SetPadding(0f);
		uIElement.PaddingRight = 5f;
		UIElement filterImage = GetFilterImage();
		filterImage.HAlign = 0f;
		filterImage.Left = new StyleDimension(5f, 0f);
		UIText element = new UIText(NameText, 0.8f, false)
		{
			HAlign = 0f,
			Left = new StyleDimension(38f, 0f),
			TextOriginX = 0f,
			VAlign = 0.5f,
			DynamicallyScaleDownToWidth = true
		};
		if (filterImage != null)
		{
			uIElement.Append(filterImage);
		}
		uIElement.Append((UIElement)(object)element);
		AddOnHover(uIElement);
		return uIElement;
	}

	private void AddOnHover(UIElement button)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		button.OnUpdate += (ElementEvent)delegate(UIElement e)
		{
			ShowButtonName(e);
		};
	}

	private void ShowButtonName(UIElement element)
	{
		if (element.IsMouseHovering)
		{
			string textValue = ((object)NameText).ToString();
			Main.instance.MouseText(textValue, 0, (byte)0, -1, -1, -1, -1, 0);
		}
	}

	public void Load(Mod mod)
	{
	}

	public void Unload()
	{
		_instance = default(T);
	}
}
