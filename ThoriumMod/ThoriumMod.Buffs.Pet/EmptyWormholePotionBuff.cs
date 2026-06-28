using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.LightPets;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Pet;

public class EmptyWormholePotionBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.lightPet[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.GetThoriumPlayer().lightPetUselessFriend, ModContent.ProjectileType<EmptyWormholePotionPro>(), 18000);
	}
}
