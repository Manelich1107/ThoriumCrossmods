using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Buffs;

public class ScytheOasisBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		player.lifeRegen += 40;
		if (Utils.NextBool(Main.rand, 2))
		{
			Vector2 dustPos = ((Entity)player).position + new Vector2(Utils.NextFloat(Main.rand, (float)((Entity)player).width), Utils.NextFloat(Main.rand, (float)((Entity)player).height));
			Dust dust = Dust.NewDustDirect(dustPos, 0, 0, 2, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -0.5f, 0.5f), 0, Color.LimeGreen, 1f);
			dust.noGravity = true;
			dust.scale = 1.1f;
			dust.alpha = 0;
		}
	}
}
