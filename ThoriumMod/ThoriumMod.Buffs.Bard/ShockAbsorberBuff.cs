using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossGraniteEnergyStorm;

namespace ThoriumMod.Buffs.Bard;

public class ShockAbsorberBuff : ModBuff
{
	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { ShockAbsorber.Damage });

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.pvpBuff[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 2;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)ShockAbsorber.Damage / 100f;
	}
}
