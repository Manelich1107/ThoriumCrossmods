using System;
using System.Collections.Generic;
using System.Reflection;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using RagnarokMod.Common.Configs;
using RagnarokMod.Items.BardItems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;

namespace RagnarokMod.ILEdits;

public class BigInstrumentPatchSystem : ModSystem
{
	public static float DefaultDamageDecreaseOnFail = 0.5f;

	public static bool ShouldPlayMissSound = true;

	public static Dictionary<int, bool> MissSoundOverrides = new Dictionary<int, bool>();

	public static SoundStyle MissSoundStyle = SoundID.Item16;

	private static ILHook damageDecreaseHook = null;

	private static ILHook soundGateHook = null;

	private static ILHook soundStyleHook = null;

	private static ILHook clampHook = null;

	public override void OnModLoad()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		Type bigInstrumentType = typeof(BigInstrumentItemBase);
		MethodInfo bardShootMethod = bigInstrumentType.GetMethod("BardShoot", BindingFlags.Instance | BindingFlags.Public);
		damageDecreaseHook = new ILHook((MethodBase)bigInstrumentType.GetMethod("get_DamageDecreaseOnFail", BindingFlags.Instance | BindingFlags.Public), new Manipulator(PatchDamageDecreaseOnFail));
		damageDecreaseHook.Apply();
		((ModType)this).Mod.Logger.Info((object)"[BigInstrumentPatch] damageDecreaseHook applied");
		soundGateHook = new ILHook((MethodBase)bardShootMethod, new Manipulator(PatchSoundGate));
		soundGateHook.Apply();
		((ModType)this).Mod.Logger.Info((object)"[BigInstrumentPatch] soundGateHook applied");
		soundStyleHook = new ILHook((MethodBase)bardShootMethod, new Manipulator(PatchSoundStyle));
		soundStyleHook.Apply();
		((ModType)this).Mod.Logger.Info((object)"[BigInstrumentPatch] soundStyleHook applied");
		clampHook = new ILHook((MethodBase)bardShootMethod, new Manipulator(PatchClamp));
		clampHook.Apply();
		((ModType)this).Mod.Logger.Info((object)"[BigInstrumentPatch] clampHook applied");
	}

	public override void Unload()
	{
		ILHook obj = damageDecreaseHook;
		if (obj != null)
		{
			obj.Dispose();
		}
		ILHook obj2 = soundGateHook;
		if (obj2 != null)
		{
			obj2.Dispose();
		}
		ILHook obj3 = soundStyleHook;
		if (obj3 != null)
		{
			obj3.Dispose();
		}
		ILHook obj4 = clampHook;
		if (obj4 != null)
		{
			obj4.Dispose();
		}
	}

	private void PatchDamageDecreaseOnFail(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcR4(i, 0.75f)
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[BigInstrumentPatch] Could not find ldc.r4 0.75 in get_DamageDecreaseOnFail");
			return;
		}
		c.Emit(OpCodes.Pop);
		c.EmitDelegate<Func<float>>((Func<float>)(() => DefaultDamageDecreaseOnFail));
	}

	private void PatchSoundGate(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[2]
		{
			(Instruction i) =>
			{
				MethodReference val = default(MethodReference);
				return ILPatternMatchingExt.MatchCall(i, ref val) && ((MemberReference)val).Name == "PlaySound";
			},
			(Instruction i) => ILPatternMatchingExt.MatchPop(i)
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[BigInstrumentPatch] PatchSoundGate: Could not find PlaySound+pop");
			return;
		}
		ILLabel afterSound = c.MarkLabel();
		c.Index = 0;
		if (!c.TryGotoNext((MoveType)0, new Func<Instruction, bool>[1]
		{
			(Instruction i) =>
			{
				FieldReference val = default(FieldReference);
				return ILPatternMatchingExt.MatchLdsflda(i, ref val) && ((MemberReference)val).Name == "Item16";
			}
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[BigInstrumentPatch] PatchSoundGate: Could not find ldsflda SoundID::Item16");
			return;
		}
		c.EmitDelegate<Func<bool>>((Func<bool>)delegate
		{
			Item heldItem = Main.LocalPlayer.HeldItem;
			int type = heldItem.type;
			bool value;
			return (!(heldItem.ModItem is BigRiffInstrumentBase bigRiffInstrumentBase) || Main.LocalPlayer.GetRagnarokModPlayer().activeRiffType != bigRiffInstrumentBase.RiffType || ClientConfig.Instance.MissSoundDuringRiff) && (MissSoundOverrides.TryGetValue(type, out value) ? value : ShouldPlayMissSound);
		});
		c.Emit(OpCodes.Brfalse, (object)afterSound);
	}

	private void PatchSoundStyle(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) =>
			{
				FieldReference val = default(FieldReference);
				return ILPatternMatchingExt.MatchLdsflda(i, ref val) && ((MemberReference)val).Name == "Item16";
			}
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[BigInstrumentPatch] PatchSoundStyle: Could not find ldsflda SoundID::Item16");
			return;
		}
		c.Emit(OpCodes.Pop);
		c.Emit(OpCodes.Ldsflda, typeof(BigInstrumentPatchSystem).GetField("MissSoundStyle", BindingFlags.Static | BindingFlags.Public));
	}

	private void PatchClamp(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[4]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcI4(i, 10),
			(Instruction i) => ILPatternMatchingExt.MatchDiv(i),
			(Instruction i) => ILPatternMatchingExt.MatchLdcI4(i, 1),
			(Instruction i) => ILPatternMatchingExt.MatchAdd(i)
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[BigInstrumentPatch] PatchClamp: Could not find clamp entry sequence");
			return;
		}
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcI4(i, 1)
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[BigInstrumentPatch] PatchClamp: Could not find clamp min");
			return;
		}
		c.Emit(OpCodes.Pop);
		c.EmitDelegate<Func<int>>((Func<int>)delegate
		{
			ModItem modItem = Main.LocalPlayer.HeldItem.ModItem;
			BigInstrumentItemBase val = (BigInstrumentItemBase)(object)((modItem is BigInstrumentItemBase) ? modItem : null);
			if (val != null)
			{
				EmpowermentList empowerments = ((BardItem)val).Empowerments;
				if (empowerments != null && empowerments.Count > 0 && empowerments[0].Count > 0)
				{
					return empowerments[0][0].Item2;
				}
			}
			return 1;
		});
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcI4(i, 3)
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[BigInstrumentPatch] PatchClamp: Could not find clamp max");
			return;
		}
		c.Emit(OpCodes.Pop);
		c.EmitDelegate<Func<int>>((Func<int>)delegate
		{
			ModItem modItem = Main.LocalPlayer.HeldItem.ModItem;
			BigInstrumentItemBase val = (BigInstrumentItemBase)(object)((modItem is BigInstrumentItemBase) ? modItem : null);
			if (val != null)
			{
				EmpowermentList empowerments = ((BardItem)val).Empowerments;
				if (empowerments != null && empowerments.Count > 0 && empowerments[0].Count > 0)
				{
					return empowerments[0][0].Item2 + 2;
				}
			}
			return 3;
		});
	}
}
