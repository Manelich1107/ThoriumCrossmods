using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace ThoriumMod.UI;

[Autoload(/*Could not decode attribute arguments.*/)]
public class ThoriumUISystem : ModSystem
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Predicate<GameInterfaceLayer> _003C_003E9__8_0;

		public static GameInterfaceDrawMethod _003C_003E9__8_1;

		public static Predicate<GameInterfaceLayer> _003C_003E9__8_2;

		public static GameInterfaceDrawMethod _003C_003E9__8_3;

		internal bool _003CModifyInterfaceLayers_003Eb__8_0(GameInterfaceLayer layer)
		{
			return layer.Name.Equals("Vanilla: Mouse Text");
		}

		internal bool _003CModifyInterfaceLayers_003Eb__8_1()
		{
			if (_trackerUserInterface.CurrentState is TrackerUI trackerUi && _lastUpdateUIGameTime != null && trackerUi.Visible)
			{
				_trackerUserInterface.Draw(Main.spriteBatch, _lastUpdateUIGameTime);
			}
			return true;
		}

		internal bool _003CModifyInterfaceLayers_003Eb__8_2(GameInterfaceLayer layer)
		{
			return layer.Name.Equals("Vanilla: Mouse Over");
		}

		internal bool _003CModifyInterfaceLayers_003Eb__8_3()
		{
			if (_lastUpdateUIGameTime != null)
			{
				UserInterface glassShardFakeItemMouseoverUIInterface = ThoriumUISystem.glassShardFakeItemMouseoverUIInterface;
				if (((glassShardFakeItemMouseoverUIInterface != null) ? glassShardFakeItemMouseoverUIInterface.CurrentState : null) != null)
				{
					ThoriumUISystem.glassShardFakeItemMouseoverUIInterface.Draw(Main.spriteBatch, _lastUpdateUIGameTime);
				}
			}
			return true;
		}
	}

	internal static UserInterface _trackerUserInterface;

	internal static UserInterface glassShardFakeItemMouseoverUIInterface;

	internal static GlassShardFakeItemMouseoverUI glassShardFakeItemMouseoverUI;

	internal static TrackerUI TrackerUI;

	private static GameTime _lastUpdateUIGameTime;

	public override void OnModLoad()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		TrackerUI = new TrackerUI();
		((UIElement)TrackerUI).Activate();
		_trackerUserInterface = new UserInterface();
		glassShardFakeItemMouseoverUI = new GlassShardFakeItemMouseoverUI();
		((UIElement)glassShardFakeItemMouseoverUI).Activate();
		glassShardFakeItemMouseoverUIInterface = new UserInterface();
		glassShardFakeItemMouseoverUIInterface.SetState((UIState)(object)glassShardFakeItemMouseoverUI);
	}

	public override void OnModUnload()
	{
		_trackerUserInterface = null;
		TrackerUI = null;
		glassShardFakeItemMouseoverUIInterface = null;
		glassShardFakeItemMouseoverUI = null;
	}

	public override void UpdateUI(GameTime gameTime)
	{
		_lastUpdateUIGameTime = gameTime;
		if (_trackerUserInterface != null && _trackerUserInterface.CurrentState != null)
		{
			_trackerUserInterface.Update(gameTime);
		}
		if (glassShardFakeItemMouseoverUIInterface != null && glassShardFakeItemMouseoverUIInterface.CurrentState != null)
		{
			glassShardFakeItemMouseoverUIInterface.Update(gameTime);
		}
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		int mouseTextIndex = layers.FindIndex((GameInterfaceLayer layer) => layer.Name.Equals("Vanilla: Mouse Text"));
		if (mouseTextIndex != -1)
		{
			string text = ((ModType)this).Mod.Name + ": Tracker UI";
			object obj = _003C_003Ec._003C_003E9__8_1;
			if (obj == null)
			{
				GameInterfaceDrawMethod val = delegate
				{
					if (_trackerUserInterface.CurrentState is TrackerUI trackerUI && _lastUpdateUIGameTime != null && trackerUI.Visible)
					{
						_trackerUserInterface.Draw(Main.spriteBatch, _lastUpdateUIGameTime);
					}
					return true;
				};
				_003C_003Ec._003C_003E9__8_1 = val;
				obj = (object)val;
			}
			layers.Insert(mouseTextIndex, (GameInterfaceLayer)new LegacyGameInterfaceLayer(text, (GameInterfaceDrawMethod)obj, (InterfaceScaleType)1));
		}
		int mouseOverIndex = layers.FindIndex((GameInterfaceLayer layer) => layer.Name.Equals("Vanilla: Mouse Over"));
		if (mouseOverIndex == -1)
		{
			return;
		}
		int index = ++mouseOverIndex;
		string text2 = ((ModType)this).Mod.Name + ": Glass Shard Fake Item Mouse Over";
		object obj2 = _003C_003Ec._003C_003E9__8_3;
		if (obj2 == null)
		{
			GameInterfaceDrawMethod val2 = delegate
			{
				if (_lastUpdateUIGameTime != null)
				{
					UserInterface obj3 = glassShardFakeItemMouseoverUIInterface;
					if (((obj3 != null) ? obj3.CurrentState : null) != null)
					{
						glassShardFakeItemMouseoverUIInterface.Draw(Main.spriteBatch, _lastUpdateUIGameTime);
					}
				}
				return true;
			};
			_003C_003Ec._003C_003E9__8_3 = val2;
			obj2 = (object)val2;
		}
		layers.Insert(index, (GameInterfaceLayer)new LegacyGameInterfaceLayer(text2, (GameInterfaceDrawMethod)obj2, (InterfaceScaleType)1));
	}
}
