using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria.ModLoader;

namespace RagnarokMod.ILEditing;

public class ZZZtoLoadAfterThoirumEditsBardWheel : ModSystem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static Manipulator _003C0_003E__updateBardWheel;

		public static Manipulator _003C1_003E__increaseMaxLevel;
	}

	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	private static Assembly ThoriumAssembly = ((object)thorium).GetType().Assembly;

	private static Type bardwheel = null;

	private static MethodInfo drawself = null;

	private static Type empowerment = null;

	private static MethodInfo maxlevel = null;

	private static ILHook bardwheelhook = null;

	private static ILHook maxlevelhook = null;

	private static int maxInsp = 0;

	private static bool CaughtInspChange = false;

	public override void OnModLoad()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		while (!CaughtInspChange)
		{
			if (maxInsp == 0)
			{
				continue;
			}
			Type[] types = ThoriumAssembly.GetTypes();
			foreach (Type type in types)
			{
				if (type.Name == "BardWheel")
				{
					bardwheel = type;
				}
			}
			drawself = bardwheel.GetMethod("DrawSelf", BindingFlags.Instance | BindingFlags.NonPublic);
			MethodInfo methodInfo = drawself;
			object obj = _003C_003EO._003C0_003E__updateBardWheel;
			if (obj == null)
			{
				Manipulator val = updateBardWheel;
				_003C_003EO._003C0_003E__updateBardWheel = val;
				obj = (object)val;
			}
			bardwheelhook = new ILHook((MethodBase)methodInfo, (Manipulator)obj);
			bardwheelhook.Apply();
			Type[] types2 = ThoriumAssembly.GetTypes();
			foreach (Type type2 in types2)
			{
				if (type2.Name == "Empowerment")
				{
					empowerment = type2;
				}
			}
			maxlevel = empowerment.GetMethod("get_MaxLevel");
			MethodInfo methodInfo2 = maxlevel;
			object obj2 = _003C_003EO._003C1_003E__increaseMaxLevel;
			if (obj2 == null)
			{
				Manipulator val2 = increaseMaxLevel;
				_003C_003EO._003C1_003E__increaseMaxLevel = val2;
				obj2 = (object)val2;
			}
			maxlevelhook = new ILHook((MethodBase)methodInfo2, (Manipulator)obj2);
			maxlevelhook.Apply();
			CaughtInspChange = true;
		}
	}

	public override void OnModUnload()
	{
		bardwheelhook.Dispose();
		maxlevelhook.Dispose();
	}

	private static void updateBardWheel(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcI4(i, 40)
		}))
		{
			c.Emit(OpCodes.Pop);
			c.Emit(OpCodes.Ldc_I4, maxInsp);
		}
	}

	private static void increaseMaxLevel(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcI4(i, 4)
		}))
		{
			c.Emit(OpCodes.Pop);
			c.Emit(OpCodes.Ldc_I4, 10);
		}
	}

	public static void GetMaxInsp(int insp)
	{
		maxInsp = insp;
	}
}
