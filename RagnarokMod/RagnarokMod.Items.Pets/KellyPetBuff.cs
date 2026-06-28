using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Pets;

public class KellyPetBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.vanityPet[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		bool unused = false;
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref unused, ModContent.ProjectileType<KellyPetProjectile>(), 18000);
	}
}
