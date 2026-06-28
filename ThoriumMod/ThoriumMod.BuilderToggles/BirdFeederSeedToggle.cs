using System;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.BuilderToggles;

public class BirdFeederSeedToggle : BuilderToggle
{
	public static LocalizedText NameText { get; private set; }

	public static LocalizedText HoverOffText { get; private set; }

	public static LocalizedText HoverOnText { get; private set; }

	public override string HoverTexture => ((ModTexturedType)this).Texture;

	public override int NumberOfStates => 2;

	public override Position OrderPosition => (Position)new After(BuilderToggle.TorchBiome);

	public override bool Active()
	{
		return Main.LocalPlayer.GetThoriumPlayer().birdFeederSeedPossible;
	}

	public override bool Draw(SpriteBatch spriteBatch, ref BuilderToggleDrawParams drawParams)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		drawParams.Frame = Utils.Frame(drawParams.Texture, ((BuilderToggle)this).NumberOfStates, 2, ((BuilderToggle)this).CurrentState % ((BuilderToggle)this).NumberOfStates, 0, 0, 0);
		return true;
	}

	public override bool DrawHover(SpriteBatch spriteBatch, ref BuilderToggleDrawParams drawParams)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		drawParams.Frame = Utils.Frame(drawParams.Texture, ((BuilderToggle)this).NumberOfStates, 2, 0, 1, 0, 0);
		return true;
	}

	public override void SetStaticDefaults()
	{
		NameText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Name", (Func<string>)null);
		HoverOffText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "HoverOff", (Func<string>)null);
		HoverOnText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "HoverOn", (Func<string>)null);
	}

	public override string DisplayValue()
	{
		if (((BuilderToggle)this).CurrentState != 0)
		{
			return ((object)HoverOnText).ToString();
		}
		return ((object)HoverOffText).ToString();
	}
}
