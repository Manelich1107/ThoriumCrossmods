using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class Destabilized : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		ThoriumCacheHandler.PlayerDoTBuff.Add(((ModBuff)this).Type);
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().Destabilized = true;
	}
}
