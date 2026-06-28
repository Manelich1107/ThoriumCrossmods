using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class WidowsKiss : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player target, ref int buffIndex)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (target.buffTime[buffIndex] == 5)
		{
			for (int i = 0; i < 10; i++)
			{
				Dust.NewDustDirect(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 44, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 2.4f).noGravity = true;
			}
			target.statLife = (int)((float)target.statLife / 2f);
		}
	}
}
