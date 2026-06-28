using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Pet;

public class Experiment3Buff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.vanityPet[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.GetThoriumPlayer().petExperiment3, ModContent.ProjectileType<Experiment3Pet>(), 18000);
	}
}
