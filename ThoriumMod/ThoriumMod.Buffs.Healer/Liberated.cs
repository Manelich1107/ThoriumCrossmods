using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class Liberated : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.pvpBuff[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		player.maxRunSpeed += 3f;
		player.SetImmune(2, 0, noBlink: true);
		foreach (int buffType in ThoriumCacheHandler.PlayerStatusBuff)
		{
			player.buffImmune[buffType] = true;
		}
		foreach (int buffType2 in ThoriumCacheHandler.PlayerDoTBuff)
		{
			player.buffImmune[buffType2] = true;
		}
	}
}
