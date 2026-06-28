using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BossFallenBeholder;

namespace ThoriumMod.Buffs;

public class TrueStrikeTired : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage *= 1f - (float)BeholderGaze.DamageLoss / 100f;
	}
}
