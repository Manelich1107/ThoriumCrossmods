using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.HealthOverlays;

public class HealthOverlay : ModResourceOverlay
{
	private readonly Dictionary<string, Asset<Texture2D>> vanillaAssetCache = new Dictionary<string, Asset<Texture2D>>();

	private const string fancyFolder = "Images/UI/PlayerResourceSets/FancyClassic/";

	private const string barsFolder = "Images/UI/PlayerResourceSets/HorizontalBars/";

	private static Dictionary<HealthOverlayVanillaStyle, Dictionary<HealthOverlayStyle, HealthTextureHolder>> Textures { get; set; }

	public override void Load()
	{
		Textures = new Dictionary<HealthOverlayVanillaStyle, Dictionary<HealthOverlayStyle, HealthTextureHolder>>();
		foreach (HealthOverlayVanillaStyle vanillaStyle in Enum.GetValues(typeof(HealthOverlayVanillaStyle)))
		{
			Textures[vanillaStyle] = new Dictionary<HealthOverlayStyle, HealthTextureHolder>();
			foreach (HealthOverlayStyle style in Enum.GetValues(typeof(HealthOverlayStyle)))
			{
				Textures[vanillaStyle][style] = new HealthTextureHolder(vanillaStyle, style);
			}
		}
	}

	public override void Unload()
	{
		Textures = null;
	}

	public override void PostDrawResource(ResourceOverlayDrawContext context)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (CanHealthOverlayDraw(out var overlayColor))
		{
			Asset<Texture2D> asset = context.texture;
			HealthOverlayVanillaStyle? style = null;
			if (asset == TextureAssets.Heart || asset == TextureAssets.Heart2)
			{
				style = HealthOverlayVanillaStyle.Default;
			}
			else if (CompareAssets(asset, "Images/UI/PlayerResourceSets/FancyClassic/Heart_Fill") || CompareAssets(asset, "Images/UI/PlayerResourceSets/FancyClassic/Heart_Fill_B"))
			{
				style = HealthOverlayVanillaStyle.New;
			}
			else if (CompareAssets(asset, "Images/UI/PlayerResourceSets/HorizontalBars/HP_Fill") || CompareAssets(asset, "Images/UI/PlayerResourceSets/HorizontalBars/HP_Fill_Honey"))
			{
				style = HealthOverlayVanillaStyle.HorizontalBars;
			}
			if (style.HasValue)
			{
				context.texture = Get(style.Value, overlayColor);
				((ResourceOverlayDrawContext)(ref context)).Draw();
			}
		}
	}

	private bool CompareAssets(Asset<Texture2D> existingAsset, string compareAssetPath)
	{
		if (!vanillaAssetCache.TryGetValue(compareAssetPath, out var asset))
		{
			Asset<Texture2D> val = (vanillaAssetCache[compareAssetPath] = Main.Assets.Request<Texture2D>(compareAssetPath, (AssetRequestMode)2));
			asset = val;
		}
		return existingAsset == asset;
	}

	public static bool CanHealthOverlayDraw(out HealthOverlayColor overlayColor)
	{
		overlayColor = HealthOverlayColor.Blue;
		Player player = Main.LocalPlayer;
		if (player.ghost)
		{
			return false;
		}
		if (!ThoriumConfigClient.Instance.ShowLifeShield)
		{
			return false;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		HealthOverlayColor? overlayColor2 = (thoriumPlayer.buffDreamWeaversHoodDreamAlly ? new HealthOverlayColor?(HealthOverlayColor.Purple) : (thoriumPlayer.buffLifeBinderSetVisual ? new HealthOverlayColor?(HealthOverlayColor.Green) : ((thoriumPlayer.shieldHealth > 0) ? new HealthOverlayColor?(HealthOverlayColor.Blue) : (thoriumPlayer.setDemonBlood ? new HealthOverlayColor?(HealthOverlayColor.Red) : ((HealthOverlayColor?)null)))));
		if (overlayColor2.HasValue)
		{
			overlayColor = overlayColor2.Value;
			return true;
		}
		return false;
	}

	/// <summary>
	/// Returns the texture based on the selected config setting
	/// </summary>
	public static Asset<Texture2D> Get(HealthOverlayVanillaStyle vanillaStyle, HealthOverlayColor color)
	{
		return GetHolder(vanillaStyle).Get(color);
	}

	/// <summary>
	/// Returns the holder based on the selected config setting
	/// </summary>
	public static HealthTextureHolder GetHolder(HealthOverlayVanillaStyle vanillaStyle)
	{
		return Textures[vanillaStyle][ThoriumConfigClient.Instance.LifeShieldStyle];
	}
}
