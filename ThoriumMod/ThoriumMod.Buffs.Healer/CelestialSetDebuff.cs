using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Buffs.Healer;

public class CelestialSetDebuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		if (player.ownedProjectileCounts[ModContent.ProjectileType<CelestialSetPro>()] < 1 && player.buffTime[buffIndex] > 10)
		{
			player.buffTime[buffIndex] = 10;
		}
	}
}
