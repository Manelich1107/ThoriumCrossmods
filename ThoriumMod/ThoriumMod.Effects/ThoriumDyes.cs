using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Dyes;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Effects;

[Autoload(/*Could not decode attribute arguments.*/)]
public class ThoriumDyes : ModSystem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static ColorProcessingMethod _003C0_003E__InspirationColor;
	}

	public static int GlitchLinesShaderID { get; private set; }

	public static int GlitchRandomPixelShaderID { get; private set; }

	public override void OnModLoad()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		HairShaderDataSet hair = GameShaders.Hair;
		int num = ModContent.ItemType<InspirationHairDye>();
		LegacyHairShaderData val = new LegacyHairShaderData();
		object obj = _003C_003EO._003C0_003E__InspirationColor;
		if (obj == null)
		{
			ColorProcessingMethod val2 = InspirationColor;
			_003C_003EO._003C0_003E__InspirationColor = val2;
			obj = (object)val2;
		}
		hair.BindShader<LegacyHairShaderData>(num, val.UseLegacyMethod((ColorProcessingMethod)obj));
		ArmorShaderDataSet armor = GameShaders.Armor;
		((ArmorShaderData)armor.BindShader<ReflectiveArmorShaderData>(ModContent.ItemType<ReflectiveThoriumDye>(), GetReflectiveArmorShaderData())).UseColor(0.4f, 1.7f, 1.6f);
		((ArmorShaderData)armor.BindShader<ReflectiveArmorShaderData>(ModContent.ItemType<ReflectiveAquaiteDye>(), GetReflectiveArmorShaderData())).UseColor(0.4f, 1.2f, 2.3f);
		((ArmorShaderData)armor.BindShader<ReflectiveArmorShaderData>(ModContent.ItemType<ReflectiveMagmaDye>(), GetReflectiveArmorShaderData())).UseColor(2.2f, 0.9f, 0.3f);
		armor.BindShader<ArmorShaderData>(ModContent.ItemType<RippleDye>(), new ArmorShaderData(((ModType)this).Mod.Assets.Request<Effect>("Effects/WaterRippleBend", (AssetRequestMode)2), "WaterRippleBend")).UseColor(Color.White);
		armor.BindShader<ArmorShaderData>(ModContent.ItemType<WhiteDwarfDye>(), new ArmorShaderData(((ModType)this).Mod.Assets.Request<Effect>("Effects/WhiteDwarfRipple", (AssetRequestMode)2), "WhiteDwarfRipple")).UseColor(new Color(209, 250, 155)).UseSaturation(1.2f);
		armor.BindShader<ArmorShaderData>(ModContent.ItemType<ShootingStarDye>(), new ArmorShaderData(((ModType)this).Mod.Assets.Request<Effect>("Effects/ShootingStarVortex", (AssetRequestMode)2), "ShootingStarVortex")).UseImage("Images/Misc/Perlin").UseColor(new Color(178, 51, 51))
			.UseOpacity(1f)
			.UseSaturation(1.5f);
		armor.BindShader<ArmorShaderData>(ModContent.ItemType<CelestialDye>(), new ArmorShaderData(((ModType)this).Mod.Assets.Request<Effect>("Effects/CelestialDistortion", (AssetRequestMode)2), "CelestialDistortion")).UseImage("Images/Misc/Perlin").UseColor(new Color(247, 209, 69));
		ArmorShaderData data = new ArmorShaderData(((ModType)this).Mod.Assets.Request<Effect>("Effects/GlitchLines", (AssetRequestMode)2), "GlitchLines");
		int glitchDye = ModContent.ItemType<GlitchDye>();
		armor.BindShader<ArmorShaderData>(glitchDye, data);
		GlitchLinesShaderID = armor.GetShaderIdFromItemId(glitchDye);
		data = new ArmorShaderData(((ModType)this).Mod.Assets.Request<Effect>("Effects/GlitchRandomPixel", (AssetRequestMode)2), "GlitchRandomPixel");
		int pixelDye = ModContent.ItemType<PixelDye>();
		armor.BindShader<ArmorShaderData>(pixelDye, data.UseImage("Images/Misc/Perlin"));
		GlitchRandomPixelShaderID = armor.GetShaderIdFromItemId(pixelDye);
	}

	private static ReflectiveArmorShaderData GetReflectiveArmorShaderData()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		return new ReflectiveArmorShaderData(Main.PixelShaderRef, "ArmorReflectiveColor");
	}

	private static Color InspirationColor(Player player, Color color, ref bool lighting)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		int maxDif = Math.Min(thoriumPlayer.bardResource, thoriumPlayer.bardResourceMax);
		color = ((maxDif <= 20) ? Color.Lerp(new Color(34, 29, 45), new Color(31, 169, 151), 1f / (float)Utils.Clamp<int>(thoriumPlayer.bardResourceMax, 1, 20) * (float)maxDif) : ((maxDif > 30) ? Color.Lerp(new Color(141, 0, 193), new Color(255, 170, 0), 1f / (float)Math.Min(thoriumPlayer.bardResourceMax - 30, 10) * (float)(maxDif - 30)) : Color.Lerp(new Color(31, 169, 151), new Color(141, 0, 193), 1f / (float)Math.Min(thoriumPlayer.bardResourceMax - 20, 10) * (float)(maxDif - 20))));
		int extraResourceMax = thoriumPlayer.bardResourceMax2 - thoriumPlayer.bardResourceMax;
		if (extraResourceMax > 0 && thoriumPlayer.bardResource > thoriumPlayer.bardResourceMax)
		{
			color = ((thoriumPlayer.bardResource - thoriumPlayer.bardResourceMax > 10) ? Color.Lerp(new Color(30, 124, 255), new Color(255, 90, 30), 1f / (float)(extraResourceMax - 10) * (float)(thoriumPlayer.bardResource - thoriumPlayer.bardResourceMax - 10)) : Color.Lerp(color, new Color(30, 124, 255), 1f / (float)Math.Min(extraResourceMax, 10) * (float)(thoriumPlayer.bardResource - thoriumPlayer.bardResourceMax)));
		}
		return color;
	}
}
