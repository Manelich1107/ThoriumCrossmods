using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class LifeSpiritBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.lightPet[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.GetThoriumPlayer().lightPetLifeSpirit, ModContent.ProjectileType<LifeSpirit>(), 18000);
	}
}
