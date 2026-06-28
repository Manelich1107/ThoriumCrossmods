using Terraria;
using Terraria.Achievements;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossStarScouter;

namespace ThoriumRework.Achievements;

public class CoreCollapse : ModAchievement
{
	public CustomIntCondition Condition { get; private set; }

	public override void SetStaticDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		((ModAchievement)this).Achievement.SetCategory((AchievementCategory)3);
		Condition = ((ModAchievement)this).AddIntCondition(3);
		AchievementsHelper.OnNPCKilled += new NPCKilledEvent(NPCKilledListener);
	}

	private void NPCKilledListener(Player player, short npcId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer)
		{
			return;
		}
		int amount = -1;
		if (npcId == ModContent.NPCType<PyroCore>() || npcId == ModContent.NPCType<CryoCore>() || npcId == ModContent.NPCType<BioCore>())
		{
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (npc.ModNPC is ScouterCoreBase)
				{
					amount++;
					continue;
				}
				ModNPC modNPC = npc.ModNPC;
				StarScouter star = (StarScouter)(object)((modNPC is StarScouter) ? modNPC : null);
				if (star == null || star.tripleSpawnTimer < 600)
				{
					continue;
				}
				return;
			}
		}
		if (NPC.AnyNPCs(ModContent.NPCType<StarScouter>()) && amount > -1)
		{
			Condition.Value = 3 - amount;
		}
	}

	public override void Unload()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		AchievementsHelper.OnNPCKilled -= new NPCKilledEvent(NPCKilledListener);
	}
}
