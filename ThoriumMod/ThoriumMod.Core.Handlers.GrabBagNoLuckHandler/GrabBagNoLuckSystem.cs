using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;

public class GrabBagNoLuckSystem : ModSystem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_TryDropping _003C0_003E__ItemDropResolver_TryDropping;

		public static hook_RollLuck _003C1_003E__Player_RollLuck;
	}

	internal static bool NoLuckWhileDroppingItems { get; private set; }

	/// <summary>
	/// Item types in this set will not get their drops affected by luck.
	/// <br />Use this sparingly (when you can't/won't use the "no luck" rules)
	/// <br />This is technically a vanilla change that doesn't affect vanilla (because vanillas drop rules are all already "no luck", but it will affect mods that don't use those rules)
	/// </summary>
	public static HashSet<int> ApplyNoLuck { get; private set; }

	public override void OnModLoad()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ApplyNoLuck = new HashSet<int>();
		object obj = _003C_003EO._003C0_003E__ItemDropResolver_TryDropping;
		if (obj == null)
		{
			hook_TryDropping val = ItemDropResolver_TryDropping;
			_003C_003EO._003C0_003E__ItemDropResolver_TryDropping = val;
			obj = (object)val;
		}
		On_ItemDropResolver.TryDropping += (hook_TryDropping)obj;
		object obj2 = _003C_003EO._003C1_003E__Player_RollLuck;
		if (obj2 == null)
		{
			hook_RollLuck val2 = Player_RollLuck;
			_003C_003EO._003C1_003E__Player_RollLuck = val2;
			obj2 = (object)val2;
		}
		On_Player.RollLuck += (hook_RollLuck)obj2;
	}

	public override void Unload()
	{
		ApplyNoLuck = null;
	}

	private static int Player_RollLuck(orig_RollLuck orig, Player self, int range)
	{
		int ret = orig.Invoke(self, range);
		if (NoLuckWhileDroppingItems)
		{
			ret = Main.rand.Next(range);
		}
		return ret;
	}

	private static void ItemDropResolver_TryDropping(orig_TryDropping orig, ItemDropResolver self, DropAttemptInfo info)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		NoLuckWhileDroppingItems = false;
		if (info.npc == null && ApplyNoLuck.Contains(info.item))
		{
			NoLuckWhileDroppingItems = true;
		}
		try
		{
			orig.Invoke(self, info);
		}
		finally
		{
			NoLuckWhileDroppingItems = false;
		}
	}
}
