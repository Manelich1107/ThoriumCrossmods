using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Buffs;

public class LucidRetaliation : ModBuff
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		if (!NPC.AnyNPCs(ModLoader.GetMod("ThoriumMod").Find<ModNPC>("DreamEater").Type))
		{
			player.DelBuff(buffIndex);
			return;
		}
		if (player.HasBuff(ModContent.BuffType<TerminalLucidity>()))
		{
			player.ClearBuff(ModContent.BuffType<TerminalLucidity>());
		}
		if (player.wingTime <= 0f)
		{
			player.wingTime = player.wingTimeMax;
		}
		player.wingTime += 1f;
	}
}
