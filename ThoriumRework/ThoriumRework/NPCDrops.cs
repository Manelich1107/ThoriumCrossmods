using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.NPCs.Depths;
using ThoriumRework.Items;

namespace ThoriumRework;

public class NPCDrops : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if ((npc.type < 473 || npc.type > 475) && !(npc.ModNPC is HellBringerMimic) && !(npc.ModNPC is MyceliumMimic))
		{
			return npc.ModNPC is SubmergedMimic;
		}
		return true;
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		if (npc.type == 473)
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				OneFromOptionsDropRule val = (OneFromOptionsDropRule)(object)((rule is OneFromOptionsDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.dropIds.Length + 2;
					Array.Resize(ref val.dropIds, num);
					val.dropIds[num - 2] = ModContent.ItemType<BiterofSouls>();
					val.dropIds[num - 1] = ModContent.ItemType<EaterPiper>();
					return false;
				}
				return false;
			}, false);
		}
		else if (npc.type == 474)
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				OneFromOptionsDropRule val = (OneFromOptionsDropRule)(object)((rule is OneFromOptionsDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.dropIds.Length + 2;
					Array.Resize(ref val.dropIds, num);
					val.dropIds[num - 2] = ModContent.ItemType<ShoulderBlade>();
					val.dropIds[num - 1] = ModContent.ItemType<FluteofCurses>();
					return false;
				}
				return false;
			}, false);
		}
		else if (npc.type == 475)
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				OneFromOptionsDropRule val = (OneFromOptionsDropRule)(object)((rule is OneFromOptionsDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.dropIds.Length + 2;
					Array.Resize(ref val.dropIds, num);
					val.dropIds[num - 2] = ModContent.ItemType<ChironsCure>();
					val.dropIds[num - 1] = ModContent.ItemType<FlyingFlute>();
					return false;
				}
				return false;
			}, false);
		}
		else if (npc.ModNPC is HellBringerMimic)
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				OneFromOptionsDropRule val = (OneFromOptionsDropRule)(object)((rule is OneFromOptionsDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.dropIds.Length + 1;
					Array.Resize(ref val.dropIds, num);
					val.dropIds[num - 1] = ModContent.ItemType<HandheldRocket>();
					return false;
				}
				return false;
			}, false);
		}
		else if (npc.ModNPC is MyceliumMimic)
		{
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				OneFromOptionsDropRule val = (OneFromOptionsDropRule)(object)((rule is OneFromOptionsDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.dropIds.Length + 2;
					Array.Resize(ref val.dropIds, num);
					val.dropIds[num - 2] = ModContent.ItemType<KingTrumpet>();
					val.dropIds[num - 1] = ModContent.ItemType<SpittingShroomStaff>();
					return false;
				}
				return false;
			}, false);
		}
		else
		{
			if (!(npc.ModNPC is SubmergedMimic))
			{
				return;
			}
			((NPCLoot)(ref npcLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
			{
				OneFromOptionsDropRule val = (OneFromOptionsDropRule)(object)((rule is OneFromOptionsDropRule) ? rule : null);
				if (val != null)
				{
					int num = val.dropIds.Length + 1;
					Array.Resize(ref val.dropIds, num);
					val.dropIds[num - 1] = ModContent.ItemType<DukeFish>();
					return false;
				}
				return false;
			}, false);
		}
	}
}
