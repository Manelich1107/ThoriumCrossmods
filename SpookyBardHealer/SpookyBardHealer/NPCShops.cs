using System;
using Spooky.Core;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer;

public class NPCShops : GlobalNPC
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
			return npc.type == spooky.Find<ModNPC>("SuspiciousSkeleton").Type;
		}
		return false;
	}

	public override void ModifyShop(NPCShop shop)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		shop.Add<CandleCove>((Condition[])(object)new Condition[1]
		{
			new Condition("Mods.ThoriumMod.Conditions.DownedViscount", (Func<bool>)(() => ThoriumWorld.downedViscount))
		});
		shop.Add<CursedCassette>((Condition[])(object)new Condition[1]
		{
			new Condition("Mods.Spooky.Conditions.SpookySpiritDowned", (Func<bool>)(() => Flags.downedSpookySpirit))
		});
		shop.Add<LeakingInkPipe>((Condition[])(object)new Condition[1]
		{
			new Condition("Mods.ThoriumMod.Conditions.DownedQueenJellyfish", (Func<bool>)(() => ThoriumWorld.downedQueenJellyfish))
		});
	}
}
