using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Buffs;

public class AlluringSong : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.inspirationRegenBonus += 0.5f;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardRangeBoost += player.GetModPlayer<ThoriumPlayer>().bardRangeBoost / 2;
		ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer3.bardBuffDuration += 300;
		if (player.buffTime[buffIndex] == 0)
		{
			player.AddBuff(ModContent.BuffType<AlluringSongCD>(), 2700, true, false);
		}
	}
}
