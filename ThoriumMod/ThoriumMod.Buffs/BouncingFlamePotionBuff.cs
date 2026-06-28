using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class BouncingFlamePotionBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		bool atleastOne = false;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && !npc.friendly && !npc.CountsAsACritter && ((Entity)player).DistanceSQ(((Entity)npc).Center) < 140625f)
			{
				ThoriumGlobalNPC thoriumGlobalNPC = npc.GetThoriumGlobalNPC();
				if (npc.onFire3)
				{
					atleastOne = true;
					thoriumPlayer.bouncingFlameBoolHellfire = true;
				}
				else if (npc.onFrostBurn2)
				{
					atleastOne = true;
					thoriumPlayer.bouncingFlameBoolFrostbite = true;
				}
				else if (npc.shadowFlame)
				{
					atleastOne = true;
					thoriumPlayer.bouncingFlameBoolShadowFire = true;
				}
				else if (npc.onFrostBurn)
				{
					atleastOne = true;
					thoriumPlayer.bouncingFlameBoolFrostFire = true;
				}
				else if (npc.onFire2)
				{
					atleastOne = true;
					thoriumPlayer.bouncingFlameBoolCursedFire = true;
				}
				else if (npc.onFire)
				{
					atleastOne = true;
					thoriumPlayer.bouncingFlameBoolFire = true;
				}
				else if (thoriumGlobalNPC.debuffSinged)
				{
					atleastOne = true;
					thoriumPlayer.bouncingFlameBoolSingedFire = true;
				}
			}
		}
		if (atleastOne)
		{
			thoriumPlayer.bouncingFlameBool = true;
		}
	}
}
