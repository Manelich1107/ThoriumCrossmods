using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Utilities;
using ThoriumMod.WorldGeneration;

namespace ThoriumMod.MapLayers;

internal class GrimPointerMapLayer : ModMapLayerLocalized
{
	private static Asset<Texture2D> texture;

	public static LocalizedText NameText { get; private set; }

	public override void Load()
	{
		texture = ModContent.Request<Texture2D>(((ModMapLayer)(object)this).Texture(), (AssetRequestMode)2);
		NameText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Name", (Func<string>)null);
	}

	public override void Unload()
	{
		texture = null;
	}

	public override void Draw(ref MapOverlayDrawContext context, ref string text)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.LocalPlayer.GetThoriumPlayer().holdingGrimPointer.Active)
		{
			Vector2 altarPosition = WorldGenerationSystem.AltarPosition;
			if (WorldGenerationSystem.HasAltar && ((MapOverlayDrawContext)(ref context)).Draw(texture.Value, altarPosition / 16f - Vector2.UnitY * 2f, Color.White, new SpriteFrame((byte)1, (byte)1, (byte)0, (byte)0), 1f, 2f, Alignment.Center).IsMouseOver)
			{
				text = ((object)NameText).ToString();
			}
		}
	}
}
