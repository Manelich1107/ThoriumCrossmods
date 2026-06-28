using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Buffs;

public class ScytheEarthBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		player.statDefense += 10;
		if (Utils.NextBool(Main.rand, 2))
		{
			Vector2 dustPos = ((Entity)player).position + new Vector2(Utils.NextFloat(Main.rand, (float)((Entity)player).width), Utils.NextFloat(Main.rand, (float)((Entity)player).height));
			int dustType = ((!Utils.NextBool(Main.rand)) ? 1 : 0);
			Dust dust = Dust.NewDustDirect(dustPos, 0, 0, dustType, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -0.5f, 0.5f), 0, default(Color), 1f);
			dust.noGravity = true;
			dust.scale = 1.3f;
			dust.alpha = 0;
		}
	}
}
