using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.LightPets;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Pet;

public class DavyJonesLockBoxBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.lightPet[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.GetThoriumPlayer().lightPetDavyJonesLockBox, ModContent.ProjectileType<DavyJonesLockBoxPro>(), 18000);
	}
}
