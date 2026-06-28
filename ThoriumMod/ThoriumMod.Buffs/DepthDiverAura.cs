using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Buffs;

public class DepthDiverAura : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (player.breath <= player.breathMax + 2)
		{
			player.breath = player.breathMax + 3;
		}
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)DepthDiverHelmet.SetDamage / 100f;
		player.moveSpeed += (float)DepthDiverHelmet.SetMovementSpeed / 100f;
	}
}
