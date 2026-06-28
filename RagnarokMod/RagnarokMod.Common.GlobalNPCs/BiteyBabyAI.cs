using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Common.GlobalNPCs;

public class BiteyBabyAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int counter;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("BiteyBaby").Type;
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if (CalamityGamemodeCheck.isBossrush && !OtherModsCompat.tbr_loaded && ModContent.GetInstance<BossConfig>().viscount == ThoriumBossRework_selection_mode.Ragnarok && ModContent.GetInstance<BossConfig>().bossrush == ThoriumBossRework_selection_mode.Ragnarok)
		{
			npc.frameCounter += 1.0;
			if (npc.frameCounter > 5.0)
			{
				counter++;
				npc.frameCounter = 0.0;
			}
			if (counter >= 4)
			{
				counter = 0;
			}
			npc.frame.Y = counter * frameHeight;
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().viscount))
		{
			return true;
		}
		if (CalamityGamemodeCheck.isBossrush)
		{
			if (OtherModsCompat.tbr_loaded)
			{
				return true;
			}
			if (ModContent.GetInstance<BossConfig>().bossrush != ThoriumBossRework_selection_mode.Ragnarok)
			{
				return true;
			}
			NPCHelper.BatAI(npc, 0, 3.5f);
			Player player = Main.player[npc.target];
			if (!((Entity)player).active || player.dead)
			{
				((Entity)npc).active = false;
				return false;
			}
			if (((Entity)npc).wet)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.5f;
			}
			if (((Entity)player).Center.X > ((Entity)npc).Center.X)
			{
				npc.spriteDirection = 1;
				return false;
			}
			npc.spriteDirection = -1;
			return false;
		}
		return true;
	}
}
