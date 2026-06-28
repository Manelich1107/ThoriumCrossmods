using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Buffs;

public class ScytheBrimstoneBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		player.GetRagnarokModPlayer().brimstoneFlamesOnHit = true;
		if (Utils.NextBool(Main.rand, 4))
		{
			Vector2 dustPos = ((Entity)player).position + new Vector2(Utils.NextFloat(Main.rand, (float)((Entity)player).width), Utils.NextFloat(Main.rand, (float)((Entity)player).height));
			Dust dust = Dust.NewDustDirect(dustPos, 0, 0, 60, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -0.5f, 0.5f), 0, default(Color), 1f);
			dust.noGravity = true;
			dust.scale = 1.5f;
			dust.alpha = 0;
		}
	}
}
