using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RagnarokMod.Buffs;

public class AuricSurge : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.pvpBuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = false;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 4))
		{
			npc.SimpleStrikeNPC(50, 0, false, 0f, (DamageClass)null, false, 0f, false);
			Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 226, 0f, 0f, 0, default(Color), 1f);
		}
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 4))
		{
			player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(player.name + " " + Language.GetTextValue("Mods.RagnarokMod.Compat.Smited"))), 10, 0, false, false, -1, true, 0f, 0f, 4.5f);
			Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 226, 0f, 0f, 0, default(Color), 1f);
		}
	}
}
