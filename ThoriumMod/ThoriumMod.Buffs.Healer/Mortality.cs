using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Healer;

public class Mortality : ModBuff
{
	public static readonly int DamageTakenIncrease = 20;

	public static readonly int MoveSpeedDecrease = 20;

	public static readonly int DamageDecrease = 20;

	public static readonly int Combined = 20;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { Combined });

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed -= (float)MoveSpeedDecrease / 100f;
		player.endurance -= (float)DamageTakenIncrease / 100f;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage *= 1f - (float)DamageDecrease / 100f;
	}
}
