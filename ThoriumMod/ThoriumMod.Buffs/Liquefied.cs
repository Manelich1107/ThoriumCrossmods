using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class Liquefied : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		ThoriumCacheHandler.PlayerStatusBuff.Add(((ModBuff)this).Type);
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed -= 0.5f;
		player.accRunSpeed = player.maxRunSpeed;
		player.statDefense -= 16;
		player.GetThoriumPlayer().debuffLiquefied = true;
	}
}
