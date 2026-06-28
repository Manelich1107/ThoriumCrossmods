using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.UI.ResourceBars;

namespace ThoriumMod.UI;

[Autoload(/*Could not decode attribute arguments.*/)]
internal class ThoriumInterfaceResources : ModSystem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_Update _003C0_003E__OnResolutionChanged;
	}

	private static List<InterfaceResource> Resources;

	private static Vector2 LastScreenSize;

	private static bool LastMapFullscreen;

	public static ReadOnlyCollection<InterfaceResource> GetResources()
	{
		return new ReadOnlyCollection<InterfaceResource>(Resources);
	}

	public override void Load()
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		Resources = new List<InterfaceResource>
		{
			new BardWheel(),
			new ExhaustionBar(),
			new TechniqueBar(),
			new FamiliarGauge(),
			new BardEmpowermentBar(),
			new HellfireMinigunGauge(),
			new HungeringBlossomGauge(),
			new BardTimer(),
			new WondrousWandGauge(),
			new SnarkyGunGauge(),
			new UselessStaffGauge(),
			new SnowWhiteGauge(),
			new TotemCallerGauge(),
			new MasterLibramGauge(),
			new RudeWandGauge(),
			new SmiteHammerGauge(),
			new WishingGlassGauge(),
			new GeomancersBrushGauge(),
			new EnchantersEnergyGauge(),
			new InCombatGauge(),
			new InformationalIcons(),
			new KineticBatteryGauge(),
			new WhiteKnightGauge(),
			new SonicAmplifierGauge(),
			new OmegaBlasterGauge(),
			new QuakeGauntletGauge(),
			new ScytheofUndoingGauge(),
			new ManaInjectionKitGauge()
		};
		object obj = _003C_003EO._003C0_003E__OnResolutionChanged;
		if (obj == null)
		{
			hook_Update val = OnResolutionChanged;
			_003C_003EO._003C0_003E__OnResolutionChanged = val;
			obj = (object)val;
		}
		On_Main.Update += (hook_Update)obj;
	}

	public override void Unload()
	{
		Resources = null;
	}

	public override void PostDrawInterface(SpriteBatch spriteBatch)
	{
		InterfaceResource.ResetThoriumGaugeOffset();
	}

	public override void UpdateUI(GameTime gameTime)
	{
		InterfaceResource.SetMousePositionUI();
		foreach (InterfaceResource resource in GetResources())
		{
			resource.Update(gameTime);
		}
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
	{
		foreach (InterfaceResource resource in GetResources())
		{
			int layer = resource.GetInsertIndex(layers);
			if (layer != -1)
			{
				layers.Insert(layer, (GameInterfaceLayer)(object)resource);
			}
		}
	}

	private static void OnResolutionChanged(orig_Update orig, Main self, GameTime gameTime)
	{
		OnResolutionChanged_Inner();
		orig.Invoke(self, gameTime);
	}

	private static void OnResolutionChanged_Inner()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Vector2 screenSize = default(Vector2);
		((Vector2)(ref screenSize))._002Ector((float)Main.screenWidth, (float)Main.screenHeight);
		if (!Main.mapFullscreen && (LastScreenSize != screenSize || LastMapFullscreen))
		{
			foreach (InterfaceResource resource in GetResources())
			{
				resource.OnResolutionChanged(screenSize);
			}
		}
		LastMapFullscreen = Main.mapFullscreen;
		LastScreenSize = screenSize;
	}
}
