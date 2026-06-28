using Terraria;
using Terraria.Achievements;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossViscount;

namespace ThoriumRework.Achievements;

public class MyBatsAreKindaChamberless : ModAchievement
{
	public CustomFlagCondition Condition { get; private set; }

	public override void SetStaticDefaults()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		((ModAchievement)this).Achievement.SetCategory((AchievementCategory)3);
		Condition = ((ModAchievement)this).AddCondition("Condition");
		AchievementsHelper.OnNPCKilled += new NPCKilledEvent(NPCKilledListener);
	}

	private void NPCKilledListener(Player player, short npcId)
	{
		if (((Entity)player).whoAmI == Main.myPlayer && npcId == ModContent.NPCType<Viscount>() && !player.GetModPlayer<ThoriumPlayer>().wasViolatedByViscount)
		{
			((AchievementCondition)Condition).Complete();
		}
	}

	public override void Unload()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		AchievementsHelper.OnNPCKilled -= new NPCKilledEvent(NPCKilledListener);
	}
}
