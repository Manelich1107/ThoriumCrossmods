using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class EmergencyAirTank : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		player.buffTime[buffIndex] = 10;
		if (player.breath <= 0)
		{
			player.breath = player.breathMax;
			SoundEngine.PlaySound(ref SoundID.Drown, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			for (int k = 0; k < 20; k++)
			{
				int DustID2 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 176, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 2f);
				Main.dust[DustID2].noGravity = true;
			}
			player.DelBuff(buffIndex);
			buffIndex--;
		}
	}
}
