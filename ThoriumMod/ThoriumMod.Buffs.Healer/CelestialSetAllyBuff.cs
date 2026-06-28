using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class CelestialSetAllyBuff : ModBuff
{
	public static readonly int Damage = 5;

	public static readonly int Defense = 20;

	public static readonly int DamageReduction = 10;

	public static readonly int LifeRecovery = 5;

	public static readonly int LifeRecoveryRate = 6;

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)Damage / 100f;
		player.statDefense += Defense;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
		thoriumPlayer.mitigatePercentage += (float)DamageReduction / 100f;
		thoriumPlayer.lifeRecovery += LifeRecovery;
		int reduction = (int)(60f * ((float)LifeRecoveryRate / 100f));
		thoriumPlayer.lifeRecoveryIntervalReduction += reduction;
		thoriumPlayer.buffCelestialSetAlly = true;
	}
}
