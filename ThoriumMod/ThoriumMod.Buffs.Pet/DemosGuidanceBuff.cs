using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.LightPets;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Pet;

public class DemosGuidanceBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.lightPet[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.GetThoriumPlayer().lightPetDemosGuidance, ModContent.ProjectileType<DemosGuidance>(), 18000);
	}
}
