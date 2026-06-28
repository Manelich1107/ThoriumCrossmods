using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumRework.BossChanges;

namespace ThoriumRework;

public class ThoriumBossBars : GlobalBossBar
{
	public override bool PreDraw(SpriteBatch spriteBatch, NPC npc, ref BossBarDrawParams drawParams)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (QueenJellyfishRework.JellyfishTrioTotalHealth > 0 && ModContent.GetInstance<ReworkTogglesConfig>().jelly && npc.dontTakeDamage && npc.ai[0] == 6f && npc.ai[1] > 60f && npc.ai[1] <= 120f && npc.ModNPC is QueenJellyfish)
		{
			drawParams.Shield = 0f;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC jellies = enumerator.Current;
				if (jellies.ModNPC is DistractingJellyfish || jellies.ModNPC is SpittingJellyfish || jellies.ModNPC is ZealousJellyfish)
				{
					drawParams.Shield += jellies.life;
				}
			}
			drawParams.ShieldMax = QueenJellyfishRework.JellyfishTrioTotalHealth;
		}
		else if (GraniteEnergyStormRework.lastHitEnergyStormShield && ModContent.GetInstance<ReworkTogglesConfig>().ges && npc.ModNPC is GraniteEnergyStorm)
		{
			drawParams.Shield = 0f;
			drawParams.ShieldMax = 0f;
			bool addedCoalescedHealth = false;
			bool addedEncroachingHealth = false;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC orbiters = enumerator.Current;
				if (orbiters.ModNPC is CoalescedEnergy)
				{
					if (!addedCoalescedHealth)
					{
						drawParams.ShieldMax += orbiters.lifeMax * 5;
						addedCoalescedHealth = true;
					}
					drawParams.Shield += orbiters.life;
				}
				else if (orbiters.ModNPC is EncroachingEnergy)
				{
					if (!addedEncroachingHealth)
					{
						drawParams.ShieldMax += orbiters.lifeMax * 3;
						addedEncroachingHealth = true;
					}
					drawParams.Shield += orbiters.life;
				}
			}
		}
		else
		{
			ModNPC modNPC = npc.ModNPC;
			StarScouter star = (StarScouter)(object)((modNPC is StarScouter) ? modNPC : null);
			if (star != null && star.tripleSpawn && npc.alpha != 0 && npc.behindTiles && npc.dontTakeDamage)
			{
				drawParams.Shield = 0f;
				Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
				while (enumerator.MoveNext())
				{
					NPC cores = enumerator.Current;
					if (cores.ModNPC is ScouterCoreBase)
					{
						drawParams.ShieldMax = cores.lifeMax * 3;
						drawParams.Shield += cores.life;
					}
				}
			}
		}
		return true;
	}
}
