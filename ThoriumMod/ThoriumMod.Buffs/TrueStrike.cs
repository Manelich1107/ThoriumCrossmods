using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BossFallenBeholder;

namespace ThoriumMod.Buffs;

public class TrueStrike : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetCritChance(DamageClass.Generic) += 100f;
		if (((Entity)player).whoAmI == Main.myPlayer && player.buffTime[buffIndex] == 0)
		{
			player.buffTime[buffIndex] = 3600 * BeholderGaze.CooldownMinutes;
			player.buffType[buffIndex] = ModContent.BuffType<TrueStrikeTired>();
		}
	}
}
