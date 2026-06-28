using System;
using System.IO;
using System.Reflection;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod.Core.Handlers.WhisperingSetQuotesHandler;

namespace SpookyBardHealer;

public class NPCDrops : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("Spooky");
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			if (npc.type != spooky.Find<ModNPC>("OrroHead").Type && npc.type != spooky.Find<ModNPC>("BoroHead").Type && npc.type != spooky.Find<ModNPC>("Moco").Type && npc.type != spooky.Find<ModNPC>("SpookySpirit").Type && npc.type != spooky.Find<ModNPC>("RotGourd").Type && npc.type != spooky.Find<ModNPC>("BigBone").Type)
			{
				return npc.type == spooky.Find<ModNPC>("DaffodilEye").Type;
			}
			return true;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		try
		{
			Mod spooky = ModLoader.GetMod("Spooky");
			MethodInfo a = typeof(WhisperingSetQuotesGlobalNPC).GetMethod("RegisterQuote", BindingFlags.Static | BindingFlags.NonPublic);
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == spooky.Find<ModNPC>("RotGourd").Type),
				Language.GetText("Mods.SpookyBardHealer.WhisperingHood.RotGourd"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == spooky.Find<ModNPC>("SpookySpirit").Type),
				Language.GetText("Mods.SpookyBardHealer.WhisperingHood.SpookySpirit"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == spooky.Find<ModNPC>("Moco").Type),
				Language.GetText("Mods.SpookyBardHealer.WhisperingHood.Moco"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == spooky.Find<ModNPC>("DaffodilEye").Type),
				Language.GetText("Mods.SpookyBardHealer.WhisperingHood.Daffodil"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => (npc.type == spooky.Find<ModNPC>("OrroHead").Type && !NPC.AnyNPCs(spooky.Find<ModNPC>("BoroHead").Type)) || (npc.type == spooky.Find<ModNPC>("BoroHead").Type && !NPC.AnyNPCs(spooky.Find<ModNPC>("OrroHead").Type))),
				Language.GetText("Mods.SpookyBardHealer.WhisperingHood.OrroBoro"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == spooky.Find<ModNPC>("BigBone").Type),
				Language.GetText("Mods.SpookyBardHealer.WhisperingHood.BigBone"),
				false
			});
		}
		catch
		{
		}
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		LeadingConditionRule normalOnly = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		ModNPC modNPC = npc.ModNPC;
		if (!(((modNPC != null) ? ((ModType)modNPC).Name : null) == "OrroHead"))
		{
			ModNPC modNPC2 = npc.ModNPC;
			if (!(((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "BoroHead"))
			{
				ModNPC modNPC3 = npc.ModNPC;
				if (((modNPC3 != null) ? ((ModType)modNPC3).Name : null) == "Moco")
				{
					Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
					{
						ModContent.ItemType<Olfactor>(),
						ModContent.ItemType<Sneezoo>()
					}), false);
				}
				else
				{
					ModNPC modNPC4 = npc.ModNPC;
					if (((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "SpookySpirit")
					{
						Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[2]
						{
							ModContent.ItemType<ForbiddenCrucifix>(),
							ModContent.ItemType<ManlessHorseHead>()
						}), false);
					}
					else
					{
						ModNPC modNPC5 = npc.ModNPC;
						if (((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "RotGourd")
						{
							Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
							{
								ModContent.ItemType<RotGuard>(),
								ModContent.ItemType<Gourdnade>(),
								ModContent.ItemType<Pumpkaracas>()
							}), false);
						}
						else
						{
							ModNPC modNPC6 = npc.ModNPC;
							if (((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "BigBone")
							{
								Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
								{
									ModContent.ItemType<ScreamWhistle>(),
									ModContent.ItemType<BloomRazor>(),
									ModContent.ItemType<TendrilRoseSanguine>()
								}), false);
							}
							else
							{
								ModNPC modNPC7 = npc.ModNPC;
								if (((modNPC7 != null) ? ((ModType)modNPC7).Name : null) == "DaffodilEye")
								{
									Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[3]
									{
										ModContent.ItemType<SongFlower>(),
										ModContent.ItemType<PotofPain>(),
										ModContent.ItemType<Dandelizer>()
									}), false);
								}
							}
						}
					}
				}
				goto IL_01f3;
			}
		}
		Chains.OnSuccess((IItemDropRule)(object)normalOnly, ItemDropRule.OneFromOptionsNotScalingWithLuck(1, new int[4]
		{
			ModContent.ItemType<Backbone>(),
			ModContent.ItemType<Orriata>(),
			ModContent.ItemType<Sclerinet>(),
			ModContent.ItemType<SubclavianTrumpet>()
		}), false);
		goto IL_01f3;
		IL_01f3:
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)normalOnly);
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		bitWriter.WriteBit(npc.dontTakeDamage);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
	{
		npc.dontTakeDamage = bitReader.ReadBit();
	}
}
