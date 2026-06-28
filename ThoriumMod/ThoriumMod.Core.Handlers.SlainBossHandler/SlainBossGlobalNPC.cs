using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.Handlers.SlainBossHandler;

public class SlainBossGlobalNPC : GlobalNPC
{
	public override void OnKill(NPC npc)
	{
		if (!npc.IsBoss() && !npc.IsMiniBoss())
		{
			return;
		}
		for (int i = 0; i < npc.playerInteraction.Length; i++)
		{
			if (npc.playerInteraction[i])
			{
				Player player = Main.player[i];
				if (((Entity)player).active)
				{
					player.GetModPlayer<SlainBossPlayer>().SlainBoss(npc.type);
				}
			}
		}
	}
}
