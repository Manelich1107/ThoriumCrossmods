using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace SpookyBardHealer.Buffs;

public class Ulcer : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int dust = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 299, 0f, 0f, 0, default(Color), 1f);
		Main.dust[dust].scale = 1.3f;
		((Color)(ref Main.dust[dust].color)).A = 0;
	}
}
