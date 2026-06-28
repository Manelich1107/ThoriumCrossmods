using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace ThoriumRework.Buffs;

public class BubblyShield : ModBuff
{
	public override string Texture => "ThoriumMod/Buffs/RefreshingBubble";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		player.statDefense += 10;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.MetalShieldMax += 10;
		ThoriumPlayer thoriumPlayer2 = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer2.thoriumEndurance += 0.1f;
		PlayerHelper.GetThoriumPlayer(player).bubbled = true;
	}
}
