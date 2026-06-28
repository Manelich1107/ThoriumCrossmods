using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.WorldGeneration;

namespace ThoriumRework.BossChanges;

public class ProgressionTweaks : GlobalNPC
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static hook_DoDeathEvents _003C_003E9__1_0;

		internal void _003CLoad_003Eb__1_0(orig_DoDeathEvents orig, NPC self, Player closestPlayer)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			bool num = !NPC.downedGolemBoss;
			orig.Invoke(self, closestPlayer);
			if (num && NPC.downedGolemBoss && WorldGenerationSystem.AquaticDepthsBounds != WorldGenerationSystem.BoundsDefault)
			{
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey(ThoriumWorld.downedForgottenOne ? "Mods.ThoriumRework.ProgressionTweaks.AbyssionAndGolem" : "Mods.ThoriumRework.ProgressionTweaks.GolemNoAbyssion", new object[0]), new Color(50, 255, 130), -1);
			}
			if (ThoriumRework.actuallyKilledForgottenOne)
			{
				return;
			}
			bool num2;
			if (!Main.expertMode)
			{
				if (self.ModNPC is ForgottenOne)
				{
					goto IL_009e;
				}
				num2 = self.ModNPC is ForgottenOneCracked;
			}
			else
			{
				num2 = self.ModNPC is ForgottenOneReleased;
			}
			if (num2)
			{
				goto IL_009e;
			}
			goto IL_00d3;
			IL_009e:
			ChatHelper.BroadcastChatMessage(NetworkText.FromKey(NPC.downedGolemBoss ? "Mods.ThoriumRework.ProgressionTweaks.AbyssionAndGolem" : "Mods.ThoriumRework.ProgressionTweaks.AbyssionNoGolem", new object[0]), new Color(50, 255, 130), -1);
			goto IL_00d3;
			IL_00d3:
			ThoriumRework.actuallyKilledForgottenOne = true;
		}
	}

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().requireAbyssion;
	}

	public override void Load()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__1_0;
		if (obj == null)
		{
			hook_DoDeathEvents val = delegate(orig_DoDeathEvents orig, NPC self, Player closestPlayer)
			{
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
				bool num = !NPC.downedGolemBoss;
				orig.Invoke(self, closestPlayer);
				if (num && NPC.downedGolemBoss && WorldGenerationSystem.AquaticDepthsBounds != WorldGenerationSystem.BoundsDefault)
				{
					ChatHelper.BroadcastChatMessage(NetworkText.FromKey(ThoriumWorld.downedForgottenOne ? "Mods.ThoriumRework.ProgressionTweaks.AbyssionAndGolem" : "Mods.ThoriumRework.ProgressionTweaks.GolemNoAbyssion", new object[0]), new Color(50, 255, 130), -1);
				}
				if (ThoriumRework.actuallyKilledForgottenOne)
				{
					return;
				}
				bool num2;
				if (!Main.expertMode)
				{
					if (self.ModNPC is ForgottenOne)
					{
						goto IL_009e;
					}
					num2 = self.ModNPC is ForgottenOneCracked;
				}
				else
				{
					num2 = self.ModNPC is ForgottenOneReleased;
				}
				if (num2)
				{
					goto IL_009e;
				}
				goto IL_00d3;
				IL_009e:
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey(NPC.downedGolemBoss ? "Mods.ThoriumRework.ProgressionTweaks.AbyssionAndGolem" : "Mods.ThoriumRework.ProgressionTweaks.AbyssionNoGolem", new object[0]), new Color(50, 255, 130), -1);
				goto IL_00d3;
				IL_00d3:
				ThoriumRework.actuallyKilledForgottenOne = true;
			};
			_003C_003Ec._003C_003E9__1_0 = val;
			obj = (object)val;
		}
		On_NPC.DoDeathEvents += (hook_DoDeathEvents)obj;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (npc.type != 379 && npc.type != 380 && npc.type != 437)
		{
			return npc.type == 438;
		}
		return true;
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (!(WorldGenerationSystem.AquaticDepthsBounds == WorldGenerationSystem.BoundsDefault) && (!NPC.downedGolemBoss || !ThoriumWorld.downedForgottenOne))
		{
			((Entity)npc).active = false;
			npc.netUpdate = true;
		}
	}
}
