using System;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace RagnarokMod.Common.GlobalNPCs;

public class BioCoreAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public float speed = 18f;

	public float inertia = 10f;

	public sbyte flux;

	public bool shift;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("CryoCore").Type || npc.type == thorium.Find<ModNPC>("PyroCore").Type || npc.type == thorium.Find<ModNPC>("BioCore").Type;
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (npc.type == thorium.Find<ModNPC>("CryoCore").Type)
		{
			inertia = 25f;
		}
		else if (npc.type == thorium.Find<ModNPC>("PyroCore").Type)
		{
			inertia = 15f;
		}
		else
		{
			inertia = 10f;
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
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
			if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
			{
				return true;
			}
			if (((Entity)npc).velocity.X != 0f && ((Entity)npc).velocity.Y != 0f)
			{
				Player player = Main.player[npc.target];
				flux += (sbyte)(Utils.ToDirectionInt(shift) * ((int)Math.Abs(npc.ai[0]) % 4));
				if (flux > 75 && shift)
				{
					shift = false;
				}
				else if (flux <= -75 && !shift)
				{
					shift = true;
				}
				if (((Entity)npc).direction == 0)
				{
					((Entity)npc).direction = -1;
				}
				float num6 = speed;
				float num7 = 120f;
				npc.BasicMoveLeftRight(player, new Vector2(num7, (float)(-100 + flux)), num6, inertia, netUpdate: true);
			}
			return true;
		}
		return true;
	}
}
