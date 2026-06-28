using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class DevilDaggerBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += 0.2f;
		player.GetThoriumPlayer().buffDevilDagger = true;
	}
}
