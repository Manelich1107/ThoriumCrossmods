using System.Collections.Generic;
using System.Linq;
using CalamityMod.Balancing;
using CalamityMod.Systems.Collections;
using RagnarokMod.Projectiles.BardPro.Electronic;
using RagnarokMod.Projectiles.BardPro.Percussion;
using RagnarokMod.Projectiles.BardPro.Riff;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Balancing;

public sealed class BalancingChangesManager : ModSystem
{
	public static IEnumerable<int> BrainOfCthulu = new List<int> { 266, 267 };

	internal static List<NPCBalancingChange> NPCSpecificBalancingChanges = null;

	private static IBalancingRule[] Do(params IBalancingRule[] rules)
	{
		return rules;
	}

	private static NPCBalancingChange[] Bundle(IEnumerable<int> npcIDs, params IBalancingRule[] rules)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		NPCBalancingChange[] changes = (NPCBalancingChange[])(object)new NPCBalancingChange[npcIDs.Count()];
		for (int i = 0; i < changes.Length; i++)
		{
			changes[i] = new NPCBalancingChange(npcIDs.ElementAt(i), rules);
		}
		return changes;
	}

	public override void SetStaticDefaults()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		NPCSpecificBalancingChanges = new List<NPCBalancingChange>();
		Bundle(CalamityNPCTypeSets.EaterOfWorlds, Do((IBalancingRule)new ProjectileResistBalancingRule(0.5f, new int[1] { ModContent.ProjectileType<FungalSpore>() })));
		Bundle(CalamityNPCTypeSets.EaterOfWorlds, Do((IBalancingRule)new ProjectileResistBalancingRule(0.5f, new int[1] { ModContent.ProjectileType<InfestationMushroomRain>() })));
		Bundle(CalamityNPCTypeSets.Destroyer, Do((IBalancingRule)new ProjectileResistBalancingRule(0.25f, new int[1] { ModContent.ProjectileType<GlacialWave>() })));
		Bundle(CalamityNPCTypeSets.DevourerOfGods, Do((IBalancingRule)new ProjectileResistBalancingRule(0.5f, new int[1] { ModContent.ProjectileType<RadioMicPro>() })));
		Bundle(CalamityNPCTypeSets.DevourerOfGods, Do((IBalancingRule)new ProjectileResistBalancingRule(0.5f, new int[1] { ModContent.ProjectileType<RadioMicShadowBurst>() })));
		Bundle(CalamityNPCTypeSets.DevourerOfGods, Do((IBalancingRule)new ProjectileResistBalancingRule(0.5f, new int[1] { ModContent.ProjectileType<EctambourinePro>() })));
	}

	public override void Unload()
	{
		NPCSpecificBalancingChanges = null;
	}

	public static void ApplyFromProjectile(NPC npc, ref HitModifiers modifiers, Projectile proj)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		foreach (NPCBalancingChange balanceChange in NPCSpecificBalancingChanges)
		{
			if (npc.type != balanceChange.NPCType)
			{
				continue;
			}
			IBalancingRule[] balancingRules = balanceChange.BalancingRules;
			foreach (IBalancingRule balancingRule in balancingRules)
			{
				if (balancingRule.AppliesTo(npc, modifiers, proj))
				{
					balancingRule.ApplyBalancingChange(npc, ref modifiers);
				}
			}
		}
	}
}
