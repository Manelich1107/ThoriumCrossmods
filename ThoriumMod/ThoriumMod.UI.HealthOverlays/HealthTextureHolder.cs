using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;

namespace ThoriumMod.UI.HealthOverlays;

/// <summary>
/// Simply a wrapper for a Dictionary, but also contains logic to handle the loading of textures
/// </summary>
public class HealthTextureHolder
{
	public const string Pfix = "ThoriumMod/UI/HealthOverlays";

	private Dictionary<HealthOverlayColor, Asset<Texture2D>> TextureByColor { get; set; }

	public HealthTextureHolder(HealthOverlayVanillaStyle vanillaStyle, HealthOverlayStyle style)
	{
		TextureByColor = new Dictionary<HealthOverlayColor, Asset<Texture2D>>();
		byte b = (byte)style;
		string styleNum = b.ToString();
		string vanillaName = vanillaStyle.ToString();
		foreach (HealthOverlayColor color in Enum.GetValues(typeof(HealthOverlayColor)))
		{
			string colorName = color.ToString();
			TextureByColor[color] = ModContent.Request<Texture2D>($"{"ThoriumMod/UI/HealthOverlays"}/{vanillaName}/{styleNum}_{colorName}", (AssetRequestMode)2);
		}
	}

	public Asset<Texture2D> Get(HealthOverlayColor color)
	{
		return TextureByColor[color];
	}
}
