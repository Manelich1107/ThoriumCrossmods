using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.Bestiary;
using Terraria.ModLoader;
using Terraria.UI;

namespace ThoriumMod.Bestiary.BackgroundProviders;

/// <summary>
/// Base class for all thorium background providers to easier reference them (via <see cref="P:ThoriumMod.Bestiary.BackgroundProviders.BackgroundProviderBase`1.Instance" />)
/// </summary>
/// <typeparam name="T">The class itself (used to access Instance with)</typeparam>
public abstract class BackgroundProviderBase<T> : IBestiaryBackgroundImagePathAndColorProvider, IBestiaryInfoElement, ILoadable, IAutoload<AutoloadImpl> where T : IBestiaryInfoElement, new()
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

	public Color? Color { get; init; }

	public BackgroundProviderBase()
	{
	}

	public Asset<Texture2D> GetBackgroundImage()
	{
		return ModContent.Request<Texture2D>(ImagePath, (AssetRequestMode)1);
	}

	public Color? GetBackgroundColor()
	{
		return Color;
	}

	public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
	{
		return null;
	}

	public void Load(Mod mod)
	{
	}

	public void Unload()
	{
		_instance = default(T);
	}
}
