using RagnarokMod.Balancing;
using RagnarokMod.Items.Placeables.Paintings;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace RagnarokMod.Common.GlobalNPCs;

public class RagnarokGlobalNPC : GlobalNPC
{
	public bool debuffNightfallen;

	public override bool InstancePerEntity => true;

	public override void ResetEffects(NPC npc)
	{
		debuffNightfallen = false;
	}

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (!npc.boss)
		{
			return;
		}
		Player[] player = Main.player;
		foreach (Player player2 in player)
		{
			if (((Entity)player2).active && !player2.dead)
			{
				player2.GetRagnarokModPlayer().bloodflarebloodlust = 0;
			}
		}
	}

	public override void ModifyIncomingHit(NPC npc, ref HitModifiers modifiers)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (debuffNightfallen)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 0.1f;
		}
	}

	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref HitModifiers modifiers)
	{
		BalancingChangesManager.ApplyFromProjectile(npc, ref modifiers, projectile);
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		if (npc.boss && npc.type != 664)
		{
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<FateoftheGods>(), 100, 1, 1));
		}
	}
}
