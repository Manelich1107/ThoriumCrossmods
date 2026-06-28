using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Pet;

public class PinkSlimeBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.vanityPet[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.GetThoriumPlayer().petPinkSlime, ModContent.ProjectileType<PinkSlime>(), 18000);
	}
}
