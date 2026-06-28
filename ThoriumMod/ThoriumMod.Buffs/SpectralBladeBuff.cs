using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class SpectralBladeBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += 0.15f;
		player.GetCritChance(DamageClass.Magic) += 11f;
		player.manaCost -= 0.15f;
		player.manaRegenBonus += 8;
	}
}
