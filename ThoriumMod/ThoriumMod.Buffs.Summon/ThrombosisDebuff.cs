using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Summon;

public class ThrombosisDebuff : ModBuff
{
	public static readonly int TagDamage = 6;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { TagDamage });

	public override void SetStaticDefaults()
	{
		Sets.IsATagBuff[((ModBuff)this).Type] = true;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetGlobalNPC<ThrombosisDebuffNPC>().enabled = true;
	}
}
