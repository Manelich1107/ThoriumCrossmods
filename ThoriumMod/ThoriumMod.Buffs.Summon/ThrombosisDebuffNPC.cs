using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Summon;

public class ThrombosisDebuffNPC : GlobalNPC
{
	public bool enabled;

	public override bool InstancePerEntity => true;

	public override void ResetEffects(NPC npc)
	{
		enabled = false;
	}

	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref HitModifiers modifiers)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!projectile.npcProj && !projectile.trap && projectile.IsMinionOrSentryRelated && enabled)
		{
			float projTagMultiplier = Sets.SummonTagDamageMultiplier[projectile.type];
			ref AddableFloat flatBonusDamage = ref modifiers.FlatBonusDamage;
			flatBonusDamage += (float)ThrombosisDebuff.TagDamage * projTagMultiplier;
		}
	}
}
