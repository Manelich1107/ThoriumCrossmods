using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class BloomingSetBuff : ModBuff
{
	public static readonly int LifeRecovery = 3;

	public static readonly int LifeRecoveryRate = 30;

	public override void SetStaticDefaults()
	{
		Main.pvpBuff[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.lifeRecovery += LifeRecovery;
		int reduction = (int)(60f * ((float)LifeRecoveryRate / 100f));
		thoriumPlayer.lifeRecoveryIntervalReduction += reduction;
	}
}
