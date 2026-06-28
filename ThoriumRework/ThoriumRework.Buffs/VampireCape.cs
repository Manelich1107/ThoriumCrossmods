using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Buffs;

public class VampireCape : ModBuff
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.RemoveAllGrapplingHooks();
		player.invis = true;
		player.slowFall = true;
		player.controlQuickHeal = false;
		player.controlQuickMana = false;
		player.controlRight = false;
		player.controlJump = false;
		player.controlLeft = false;
		player.controlDown = false;
		player.controlUp = false;
		player.controlUseItem = false;
		player.controlUseTile = false;
		player.controlHook = false;
		player.controlMount = false;
	}
}
