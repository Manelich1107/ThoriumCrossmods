using Terraria;
using Terraria.ModLoader;

namespace SpookyBardHealer.Buffs;

public class GourdGuarded : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		player.statDefense += 5;
	}
}
