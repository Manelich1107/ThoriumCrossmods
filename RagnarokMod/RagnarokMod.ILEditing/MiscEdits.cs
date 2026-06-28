using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using RagnarokMod.Items;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace RagnarokMod.ILEditing;

public class MiscEdits : ModSystem
{
	public delegate void RefAction<T>(ref T value);

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static hook_PlaySound_refSoundStyle_Nullable1_SoundUpdateCallback _003C_003E9__2_0;

		internal SlotId _003COnModLoad_003Eb__2_0(orig_PlaySound_refSoundStyle_Nullable1_SoundUpdateCallback orig, ref SoundStyle style, Vector2? position, SoundUpdateCallback callback)
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			Player player = Main.LocalPlayer;
			if (((Entity)player).active && scareCooldown <= 0)
			{
				if (DateTime.Now.Month == 4 && DateTime.Now.Day == 1)
				{
					if (Utils.NextBool(Main.rand, 5000))
					{
						SoundStyle scareStyle = default(SoundStyle);
						((SoundStyle)(ref scareStyle))._002Ector("CalamityMod/Sounds/Custom/Scare", (SoundType)0);
						scareCooldown = 600;
						return orig.Invoke(ref scareStyle, position, callback);
					}
				}
				else
				{
					Item[] inventory = player.inventory;
					SoundStyle scareStyle2 = default(SoundStyle);
					foreach (Item item in inventory)
					{
						if (item.type == ModContent.ItemType<PrimalTerror>() && item.favorited && Utils.NextBool(Main.rand, 10000))
						{
							((SoundStyle)(ref scareStyle2))._002Ector("CalamityMod/Sounds/Custom/Scare", (SoundType)0);
							scareCooldown = 600;
							return orig.Invoke(ref scareStyle2, position, callback);
						}
					}
				}
			}
			return orig.Invoke(ref style, position, callback);
		}
	}

	private static int scareCooldown;

	public override void OnModLoad()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__2_0;
		if (obj == null)
		{
			hook_PlaySound_refSoundStyle_Nullable1_SoundUpdateCallback val = delegate(orig_PlaySound_refSoundStyle_Nullable1_SoundUpdateCallback orig, ref SoundStyle style, Vector2? position, SoundUpdateCallback callback)
			{
				//IL_0112: Unknown result type (might be due to invalid IL or missing references)
				//IL_0117: Unknown result type (might be due to invalid IL or missing references)
				//IL_011b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
				Player localPlayer = Main.LocalPlayer;
				if (((Entity)localPlayer).active && scareCooldown <= 0)
				{
					if (DateTime.Now.Month == 4 && DateTime.Now.Day == 1)
					{
						if (Utils.NextBool(Main.rand, 5000))
						{
							SoundStyle val2 = default(SoundStyle);
							((SoundStyle)(ref val2))._002Ector("CalamityMod/Sounds/Custom/Scare", (SoundType)0);
							scareCooldown = 600;
							return orig.Invoke(ref val2, position, callback);
						}
					}
					else
					{
						Item[] inventory = localPlayer.inventory;
						SoundStyle val4 = default(SoundStyle);
						foreach (Item val3 in inventory)
						{
							if (val3.type == ModContent.ItemType<PrimalTerror>() && val3.favorited && Utils.NextBool(Main.rand, 10000))
							{
								((SoundStyle)(ref val4))._002Ector("CalamityMod/Sounds/Custom/Scare", (SoundType)0);
								scareCooldown = 600;
								return orig.Invoke(ref val4, position, callback);
							}
						}
					}
				}
				return orig.Invoke(ref style, position, callback);
			};
			_003C_003Ec._003C_003E9__2_0 = val;
			obj = (object)val;
		}
		On_SoundEngine.PlaySound_refSoundStyle_Nullable1_SoundUpdateCallback += (hook_PlaySound_refSoundStyle_Nullable1_SoundUpdateCallback)obj;
	}
}
