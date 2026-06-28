using System.Collections.Generic;
using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace RagnarokMod.Common.UI;

public class VisFluxMeterUISystem : ModSystem
{
	private UserInterface _meterInterface;

	internal VisFluxMeterUIState MeterState;

	public override void Load()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (!Main.dedServ)
		{
			MeterState = new VisFluxMeterUIState();
			_meterInterface = new UserInterface();
			((UIElement)MeterState).Activate();
			_meterInterface.SetState((UIState)(object)MeterState);
		}
	}

	public override void Unload()
	{
		MeterState = null;
	}

	public override void UpdateUI(GameTime gameTime)
	{
		if (_meterInterface != null && Main.LocalPlayer.GetRagnarokModPlayer().HasThaumonomicon)
		{
			_meterInterface.Update(gameTime);
		}
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		int inventoryIndex = layers.FindIndex((GameInterfaceLayer l) => l.Name == "Vanilla: Inventory");
		if (inventoryIndex < 0)
		{
			return;
		}
		layers.Insert(inventoryIndex + 1, (GameInterfaceLayer)new LegacyGameInterfaceLayer("RagnarokMod: Vis/Flux Meter", (GameInterfaceDrawMethod)delegate
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			if (Main.LocalPlayer.GetRagnarokModPlayer().HasThaumonomicon)
			{
				_meterInterface.Draw(Main.spriteBatch, new GameTime());
			}
			return true;
		}, (InterfaceScaleType)1));
	}
}
