using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class DarknessWithin : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.flatShadowDamage += thoriumPlayer.darkFocus;
	}
}
