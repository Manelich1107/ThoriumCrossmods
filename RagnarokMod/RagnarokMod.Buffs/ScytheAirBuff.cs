using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Buffs;

public class ScytheAirBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed += 0.2f;
		if (player.wingTimeMax > 0)
		{
			player.wingTimeMax += (int)((float)player.wingTimeMax * 0.2f);
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			Vector2 dustPos = ((Entity)player).position + new Vector2(Utils.NextFloat(Main.rand, (float)((Entity)player).width), Utils.NextFloat(Main.rand, (float)((Entity)player).height));
			Dust dust = Dust.NewDustDirect(dustPos, 0, 0, 16, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -0.5f, 0.5f), 0, default(Color), 1f);
			dust.noGravity = true;
			dust.scale = 1.1f;
			dust.alpha = 0;
		}
	}
}
