using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class CursedHurl : ModBuff
{
	public static readonly int DamageReduction = 50;

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!player.setVortex)
		{
			player.shroomiteStealth = true;
			player.stealth = 0f;
			player.stealthTimer = 60;
		}
		player.thorns += 2f;
		player.GetThoriumPlayer().thoriumEndurance += (float)DamageReduction / 100f;
		player.GetThoriumPlayer().cursedHurl = true;
		Lighting.AddLight(((Entity)player).Center, 0.4f, 0.1f, 0.55f);
	}
}
