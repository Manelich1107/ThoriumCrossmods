using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class DreamWeaversHoodDreamBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().buffDreamWeaversHoodDream = true;
	}
}
