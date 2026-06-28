using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class Enfeeble : ModBuff
{
	public static readonly int FlatDamage = LightsLament.FlatDamage;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { FlatDamage });

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().debuffEnfeeble = true;
	}
}
