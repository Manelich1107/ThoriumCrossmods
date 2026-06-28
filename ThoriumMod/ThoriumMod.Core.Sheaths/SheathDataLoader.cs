using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.Sheaths;

public class SheathDataLoader : ModSystem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_ItemCheck_StartActualUse _003C0_003E__On_Player_ItemCheck_StartActualUse;
	}

	private static readonly Lazy<List<SheathData>> ListLazy = new Lazy<List<SheathData>>(() => new List<SheathData>());

	internal static List<SheathData> List => ListLazy.Value;

	public static int Count => List.Count;

	public override void OnModLoad()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__On_Player_ItemCheck_StartActualUse;
		if (obj == null)
		{
			hook_ItemCheck_StartActualUse val = On_Player_ItemCheck_StartActualUse;
			_003C_003EO._003C0_003E__On_Player_ItemCheck_StartActualUse = val;
			obj = (object)val;
		}
		On_Player.ItemCheck_StartActualUse += (hook_ItemCheck_StartActualUse)obj;
	}

	private static void On_Player_ItemCheck_StartActualUse(orig_ItemCheck_StartActualUse orig, Player self, Item sItem)
	{
		orig.Invoke(self, sItem);
		if (SheathData.ValidItem(sItem))
		{
			self.GetThoriumPlayer().sheathTracker.StartAnimationTime(self.itemAnimationMax);
		}
	}

	public override void OnModUnload()
	{
		List.Clear();
	}

	public static int Register(SheathData obj)
	{
		int count = List.Count;
		ModTypeLookup<SheathData>.Register(obj);
		List.Add(obj);
		return count;
	}

	public static SheathData Get(int id)
	{
		if (id < 0 || id >= List.Count)
		{
			return null;
		}
		return List[id];
	}

	public static SheathData Get<T>() where T : SheathData
	{
		return Get(GetID<T>());
	}

	public static int GetID<T>() where T : SheathData
	{
		return GetID(ModContent.GetInstance<T>());
	}

	public static int GetID(SheathData data)
	{
		return data.Type;
	}
}
