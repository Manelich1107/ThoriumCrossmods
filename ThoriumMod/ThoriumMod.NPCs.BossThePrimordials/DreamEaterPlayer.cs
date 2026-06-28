using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.NPCs.BossThePrimordials;

public class DreamEaterPlayer : ModPlayer
{
	private bool canApplyBuff;

	public override void PreUpdateBuffs()
	{
		if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && canApplyBuff && canApplyBuff)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<RealityBearer>(), int.MaxValue, true, false);
			canApplyBuff = false;
		}
	}

	public void SetCanApplyBuff()
	{
		canApplyBuff = true;
	}
}
