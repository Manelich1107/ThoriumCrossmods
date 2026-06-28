using CalamityMod.DataStructures;
using CalamityMod.Systems.Collections;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.GlobalNPCs;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RagnarokMod.Buffs;

public class NightfallenDebuff : ModBuff
{
	public static DebuffData debuffData = new DebuffData
	{
		EnemyLostRegen = 200f,
		DrawAboveNPC = true
	};

	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.pvpBuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = false;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
		CalamityBuffSets.DebuffDataset[((ModBuff)this).Type] = debuffData;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 109, 0f, 0f, 0, default(Color), 1f);
		npc.GetGlobalNPC<RagnarokGlobalNPC>().debuffNightfallen = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(player.name + " " + Language.GetTextValue("Mods.RagnarokMod.Compat.Darkness"))), 5, 0, false, false, -1, true, 0f, 0f, 4.5f);
		Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 109, 0f, 0f, 0, default(Color), 1f);
	}
}
