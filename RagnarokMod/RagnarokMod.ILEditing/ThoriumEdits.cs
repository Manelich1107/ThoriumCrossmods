using System;
using System.Reflection;
using CalamityMod.Items.Materials;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.ILEditing;

public class ThoriumEdits : ModSystem
{
	private static Assembly ThoriumAssembly = ((object)Thorium).GetType().Assembly;

	private static Type tlk = null;

	private static MethodInfo tlkonhit = null;

	private static ILHook tlkhook = null;

	private static Type phyl = null;

	private static MethodInfo phylrc = null;

	private static ILHook phylhook = null;

	private static MethodInfo phylMouseOver = null;

	private static ILHook phylMouseOverHook = null;

	private static Type midi = null;

	private static MethodInfo midihit = null;

	private static ILHook midihook = null;

	private static Type solo = null;

	private static MethodInfo solobuff = null;

	private static ILHook solohook = null;

	private static Type rhap = null;

	private static MethodInfo rhapbuff = null;

	private static ILHook rhaphook = null;

	private static Type bardcap = null;

	private static MethodInfo insplimit = null;

	private static ILHook insphook = null;

	private static Type gscale = null;

	private static MethodInfo gscaleup = null;

	private static ILHook gscalehook = null;

	private static Type depthaura = null;

	private static MethodInfo depthaurabuff = null;

	private static ILHook depthaurahook = null;

	private static Type ddh = null;

	private static MethodInfo ddhbuff = null;

	private static ILHook ddhhook = null;

	private static Type bardempowermentbar = null;

	private static MethodInfo getstartcoordinates = null;

	private static ILHook bardempowermentbarhook = null;

	private static Type nsm = null;

	private static MethodInfo nsmbuff = null;

	private static ILHook nsmhook = null;

	private static Type qjelly = null;

	private static MethodInfo qjellypostdraw = null;

	private static ILHook qjellyhook = null;

	private static Type scouter = null;

	private static MethodInfo scouterpostdraw = null;

	private static ILHook scouterhook = null;

	private static Type onHeal = null;

	private static MethodInfo onHealEffects = null;

	private static ILHook onHealHook = null;

	private short timer = 0;

	public int maxInsp = 60;

	private static Mod Thorium => ModLoader.GetMod("ThoriumMod");

	public override void OnModLoad()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected O, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected O, but got Unknown
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected O, but got Unknown
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Expected O, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Expected O, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Expected O, but got Unknown
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Expected O, but got Unknown
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Expected O, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected O, but got Unknown
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Expected O, but got Unknown
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Expected O, but got Unknown
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected O, but got Unknown
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Expected O, but got Unknown
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected O, but got Unknown
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Expected O, but got Unknown
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Expected O, but got Unknown
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Expected O, but got Unknown
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Expected O, but got Unknown
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Expected O, but got Unknown
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Expected O, but got Unknown
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Expected O, but got Unknown
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Expected O, but got Unknown
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Expected O, but got Unknown
		bool loadCaught = false;
		while (!loadCaught)
		{
			if (Thorium == null)
			{
				continue;
			}
			Type[] types = ThoriumAssembly.GetTypes();
			foreach (Type type in types)
			{
				if (type.Name == "TerrariansLastKnife")
				{
					tlk = type;
				}
			}
			tlkonhit = tlk.GetMethod("OnHitNPC", BindingFlags.Instance | BindingFlags.Public);
			tlkhook = new ILHook((MethodBase)tlkonhit, new Manipulator(NewLifestealMath));
			tlkhook.Apply();
			Type[] types2 = ThoriumAssembly.GetTypes();
			foreach (Type type2 in types2)
			{
				if (type2.Name == "AncientPhylactery")
				{
					phyl = type2;
					break;
				}
			}
			if (phyl == null)
			{
				((ModType)this).Mod.Logger.Warn((object)"Could not find AncientPhylactery type");
				break;
			}
			phylrc = phyl.GetMethod("RightClick", BindingFlags.Instance | BindingFlags.Public, null, new Type[2]
			{
				typeof(int),
				typeof(int)
			}, null);
			if (phylrc == null)
			{
				((ModType)this).Mod.Logger.Warn((object)"Could not find AncientPhylactery.RightClick method");
				break;
			}
			phylhook = new ILHook((MethodBase)phylrc, new Manipulator(HavocPhylactory));
			phylhook.Apply();
			phylMouseOver = phyl.GetMethod("MouseOver", BindingFlags.Instance | BindingFlags.Public, null, new Type[2]
			{
				typeof(int),
				typeof(int)
			}, null);
			if (phylMouseOver == null)
			{
				((ModType)this).Mod.Logger.Warn((object)"Could not find AncientPhylactery.MouseOver method");
				break;
			}
			phylMouseOverHook = new ILHook((MethodBase)phylMouseOver, new Manipulator(HavocPhylactory));
			phylMouseOverHook.Apply();
			Type[] types3 = ThoriumAssembly.GetTypes();
			foreach (Type type3 in types3)
			{
				if (type3.Name == "BlackMIDIPro")
				{
					midi = type3;
				}
			}
			midihit = midi.GetMethod("BardOnHitNPC", BindingFlags.Instance | BindingFlags.Public);
			midihook = new ILHook((MethodBase)midihit, new Manipulator(BlackMidiTweak));
			midihook.Apply();
			Type[] types4 = ThoriumAssembly.GetTypes();
			foreach (Type type4 in types4)
			{
				if (type4.Name == "SoloistsHatSetBuff")
				{
					solo = type4;
				}
			}
			solobuff = solo.GetMethod("Update", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public, new Type[2]
			{
				typeof(Player),
				typeof(int).MakeByRefType()
			});
			solohook = new ILHook((MethodBase)solobuff, new Manipulator(SoloistSetNerf));
			solohook.Apply();
			Type[] types5 = ThoriumAssembly.GetTypes();
			foreach (Type type5 in types5)
			{
				if (type5.Name == "InspiratorsHelmet")
				{
					rhap = type5;
				}
			}
			rhapbuff = rhap.GetMethod("ModifyEmpowerment", BindingFlags.Instance | BindingFlags.Public);
			rhaphook = new ILHook((MethodBase)rhapbuff, new Manipulator(RhapsodistSetNerf));
			rhaphook.Apply();
			Type[] types6 = ThoriumAssembly.GetTypes();
			foreach (Type type6 in types6)
			{
				if (type6.Name == "ThoriumPlayer")
				{
					bardcap = type6;
				}
			}
			insplimit = bardcap.GetMethod("PostUpdateEquips", BindingFlags.Instance | BindingFlags.Public);
			insphook = new ILHook((MethodBase)insplimit, new Manipulator(removeBardResourceCaps));
			insphook.Apply();
			Type[] types7 = ThoriumAssembly.GetTypes();
			foreach (Type type7 in types7)
			{
				if (type7.Name == "GoldenScaleBuff")
				{
					gscale = type7;
				}
			}
			gscaleup = gscale.GetMethod("Update", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			gscalehook = new ILHook((MethodBase)gscaleup, new Manipulator(tweakGoldenScaleBuff));
			gscalehook.Apply();
			Type[] types8 = ThoriumAssembly.GetTypes();
			foreach (Type type8 in types8)
			{
				if (type8.Name == "DepthDiverAura")
				{
					depthaura = type8;
				}
			}
			depthaurabuff = depthaura.GetMethod("Update", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			depthaurahook = new ILHook((MethodBase)depthaurabuff, new Manipulator(tweakDepthBreath));
			depthaurahook.Apply();
			Type[] types9 = ThoriumAssembly.GetTypes();
			foreach (Type type9 in types9)
			{
				if (type9.Name == "DepthDiverHelmet")
				{
					ddh = type9;
				}
			}
			ddhbuff = ddh.GetMethod("UpdateEquip", BindingFlags.Instance | BindingFlags.Public);
			ddhhook = new ILHook((MethodBase)ddhbuff, new Manipulator(tweakDepthDiverHelmet));
			ddhhook.Apply();
			Type[] types10 = ThoriumAssembly.GetTypes();
			foreach (Type type10 in types10)
			{
				if (type10.Name == "BardEmpowermentBar")
				{
					bardempowermentbar = type10;
				}
			}
			getstartcoordinates = bardempowermentbar.GetMethod("GetStartCoordinates", BindingFlags.Instance | BindingFlags.NonPublic);
			bardempowermentbarhook = new ILHook((MethodBase)getstartcoordinates, new Manipulator(updateEmpowermentBar));
			bardempowermentbarhook.Apply();
			Type[] types11 = ThoriumAssembly.GetTypes();
			foreach (Type type11 in types11)
			{
				if (type11.Name == "NagaSkinMask")
				{
					nsm = type11;
				}
			}
			nsmbuff = nsm.GetMethod("UpdateEquip", BindingFlags.Instance | BindingFlags.Public);
			nsmhook = new ILHook((MethodBase)nsmbuff, new Manipulator(tweakNagaSkinMask));
			nsmhook.Apply();
			Type[] types12 = ThoriumAssembly.GetTypes();
			foreach (Type type12 in types12)
			{
				if (type12.Name == "QueenJellyfish")
				{
					qjelly = type12;
				}
			}
			qjellypostdraw = qjelly.GetMethod("PostDraw", BindingFlags.Instance | BindingFlags.Public);
			qjellyhook = new ILHook((MethodBase)qjellypostdraw, new Manipulator(DisableQuellyfishPostDraw));
			qjellyhook.Apply();
			Type[] types13 = ThoriumAssembly.GetTypes();
			foreach (Type type13 in types13)
			{
				if (type13.Name == "StarScouter")
				{
					scouter = type13;
				}
			}
			scouterpostdraw = scouter.GetMethod("PostDraw", BindingFlags.Instance | BindingFlags.Public);
			scouterhook = new ILHook((MethodBase)scouterpostdraw, new Manipulator(DisableScouterPostDraw));
			scouterhook.Apply();
			Type[] types14 = ThoriumAssembly.GetTypes();
			foreach (Type type14 in types14)
			{
				if (type14.Name == "ProjectileHelper")
				{
					onHeal = type14;
				}
			}
			onHealEffects = onHeal.GetMethod("ThoriumHealTarget", BindingFlags.Static | BindingFlags.NonPublic);
			onHealHook = new ILHook((MethodBase)onHealEffects, new Manipulator(newOnHealEffects));
			onHealHook.Apply();
			ZZZtoLoadAfterThoirumEditsBardWheel.GetMaxInsp(maxInsp);
			loadCaught = true;
			break;
		}
	}

	public override void OnModUnload()
	{
		if (Thorium != null)
		{
			tlkhook.Dispose();
			phylhook.Dispose();
			ILHook obj = phylMouseOverHook;
			if (obj != null)
			{
				obj.Dispose();
			}
			midihook.Dispose();
			solohook.Dispose();
			rhaphook.Dispose();
			insphook.Dispose();
			gscalehook.Dispose();
			depthaurahook.Dispose();
			ddhhook.Dispose();
			bardempowermentbarhook.Dispose();
			nsmhook.Dispose();
			qjellyhook.Dispose();
			scouterhook.Dispose();
			onHealHook.Dispose();
		}
	}

	public override void PostUpdateEverything()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		if (timer == 1800)
		{
			timer = 0;
			if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().jelly))
			{
				qjellyhook.Undo();
				qjellypostdraw = qjelly.GetMethod("PostDraw", BindingFlags.Instance | BindingFlags.Public);
				qjellyhook = new ILHook((MethodBase)qjellypostdraw, new Manipulator(DisableQuellyfishPostDraw));
				qjellyhook.Apply();
			}
			else
			{
				qjellyhook.Undo();
			}
			if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
			{
				scouterhook.Undo();
				scouterpostdraw = scouter.GetMethod("PostDraw", BindingFlags.Instance | BindingFlags.Public);
				scouterhook = new ILHook((MethodBase)scouterpostdraw, new Manipulator(DisableScouterPostDraw));
				scouterhook.Apply();
			}
			else
			{
				scouterhook.Undo();
			}
		}
		timer++;
	}

	private void HavocPhylactory(ILContext il)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		if (!ModContent.GetInstance<BossProgressionConfig>().Lich)
		{
			return;
		}
		ILCursor c = new ILCursor(il);
		MethodInfo getItemConsumeType = phyl.GetProperty("ItemConsumeType", BindingFlags.Static | BindingFlags.Public)?.GetGetMethod();
		if (getItemConsumeType == null)
		{
			((ModType)this).Mod.Logger.Warn((object)"[Ragnarok]: Could not find AncientPhylactery.ItemConsumeType getter");
			return;
		}
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchCall(i, (MethodBase)getItemConsumeType)
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[Ragnarok]: Could not find AncientPhylactery.ItemConsumeType call in RightClick");
			return;
		}
		c.Emit(OpCodes.Pop);
		c.Emit(OpCodes.Ldc_I4, ModContent.ItemType<EssenceofHavoc>());
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcI4(i, 30)
		}))
		{
			((ModType)this).Mod.Logger.Warn((object)"[Ragnarok]: Could not find AncientPhylactery consume amount 30");
			return;
		}
		c.Emit(OpCodes.Pop);
		c.Emit(OpCodes.Ldc_I4_3);
	}

	private void NewLifestealMath(ILContext il)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (ModContent.GetInstance<ItemBalancerConfig>().genericweaponchanges)
		{
			ILCursor c = new ILCursor(il);
			if (c.TryGotoNext(new Func<Instruction, bool>[1]
			{
				(Instruction i) => ILPatternMatchingExt.MatchDiv(i)
			}))
			{
				c.Emit(OpCodes.Pop);
				c.Emit(OpCodes.Ldc_I4, 30);
				int index = c.Index;
				c.Index = index + 1;
				c.Emit(OpCodes.Conv_R8);
				c.Emit(OpCodes.Ldc_R8, 0.5);
				c.Emit(OpCodes.Call, (MethodBase)typeof(Math).GetMethod("Pow"));
				c.Emit(OpCodes.Conv_I4);
			}
		}
	}

	private void BlackMidiTweak(ILContext il)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (!ModContent.GetInstance<ItemBalancerConfig>().genericweaponchanges)
		{
			return;
		}
		ILCursor c = new ILCursor(il);
		if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchConvI4(i)
		}))
		{
			c.Emit(OpCodes.Pop);
			c.Emit(OpCodes.Ldarg, 3);
			c.EmitDelegate<Func<int, int>>((Func<int, int>)((int damageDone) => (int)Math.Sqrt(damageDone / 20)));
		}
	}

	private void SoloistSetNerf(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcR4(i, 0.35f)
		}))
		{
			c.Emit(OpCodes.Pop);
			c.Emit(OpCodes.Ldc_R4, 0.15f);
			if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
			{
				(Instruction i) => ILPatternMatchingExt.MatchLdcR4(i, 0.75f)
			}))
			{
				c.Emit(OpCodes.Pop);
				c.Emit(OpCodes.Ldc_R4, 0.3f);
			}
		}
	}

	private void RhapsodistSetNerf(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcR4(i, 600f)
		}))
		{
			c.Emit(OpCodes.Pop);
			c.Emit(OpCodes.Ldc_R4, 300);
		}
	}

	private void removeBardResourceCaps(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		for (int i = 0; i < 8; i++)
		{
			if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
			{
				(Instruction val) => ILPatternMatchingExt.MatchLdcI4(val, 40)
			}))
			{
				return;
			}
		}
		c.Emit(OpCodes.Pop);
		c.Emit(OpCodes.Ldc_I4, maxInsp);
		if (!c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction val) => ILPatternMatchingExt.MatchLdcI4(val, 40)
		}))
		{
			return;
		}
		c.Emit(OpCodes.Pop);
		c.Emit(OpCodes.Ldc_I4, maxInsp);
		if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction val) => ILPatternMatchingExt.MatchLdcI4(val, 60)
		}))
		{
			c.Emit(OpCodes.Pop);
			c.Emit(OpCodes.Ldc_I4, maxInsp + 20);
			if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
			{
				(Instruction val) => ILPatternMatchingExt.MatchLdcI4(val, 60)
			}))
			{
				c.Emit(OpCodes.Pop);
				c.Emit(OpCodes.Ldc_I4, maxInsp + 20);
			}
		}
	}

	private void tweakGoldenScaleBuff(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		ILCursor c = new ILCursor(il);
		c.EmitRet();
	}

	private void tweakDepthBreath(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		ILCursor c = new ILCursor(il);
		c.EmitRet();
	}

	private void tweakDepthDiverHelmet(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		ILCursor c = new ILCursor(il);
		c.EmitRet();
	}

	private void updateEmpowermentBar(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcR4(i, 32f)
		}) && c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdcR4(i, 32f)
		}))
		{
			c.Emit(OpCodes.Pop);
			c.Emit(OpCodes.Ldc_R4, (float)ModContent.GetInstance<ClientConfig>().BardEmpowermentBarOffsetX);
			if (c.TryGotoNext((MoveType)2, new Func<Instruction, bool>[1]
			{
				(Instruction i) => ILPatternMatchingExt.MatchLdcI4(i, 76)
			}))
			{
				c.Emit(OpCodes.Pop);
				c.Emit(OpCodes.Ldc_I4, ModContent.GetInstance<ClientConfig>().BardEmpowermentBarOffsetY);
			}
		}
	}

	private void tweakNagaSkinMask(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		ILCursor c = new ILCursor(il);
		c.EmitRet();
	}

	private void DisableQuellyfishPostDraw(ILContext il)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().jelly))
		{
			ILCursor c = new ILCursor(il);
			c.EmitRet();
		}
	}

	private void DisableScouterPostDraw(ILContext il)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
		{
			ILCursor c = new ILCursor(il);
			c.EmitRet();
		}
	}

	private void newOnHealEffects(ILContext il)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		ILCursor c = new ILCursor(il);
		c.GotoNext((MoveType)2, new Func<Instruction, bool>[2]
		{
			(Instruction i) => ILPatternMatchingExt.MatchLdarg(i, 3),
			(Instruction i) =>
			{
				ILLabel val = default(ILLabel);
				return ILPatternMatchingExt.MatchBrfalse(i, ref val);
			}
		});
		c.Emit(OpCodes.Ldloc_0);
		c.Emit(OpCodes.Ldarg_1);
		c.EmitDelegate<Action<Player, Player>>((Action<Player, Player>)delegate(Player healer, Player target)
		{
			foreach (Action<Player, Player> current in RagnarokModPlayer.OnHealEffects)
			{
				current(healer, target);
			}
		});
	}
}
