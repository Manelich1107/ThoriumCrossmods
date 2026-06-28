using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Healer;

public class GlowingPotionBuff : ModBuff
{
	public static readonly int Damage = 10;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { Damage });

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += (float)Damage / 100f;
	}
}
