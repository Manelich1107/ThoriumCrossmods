using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class TerrariumDefenderBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 4; i++)
		{
			int type = 0;
			switch (Main.rand.Next(7))
			{
			case 0:
				type = 90;
				break;
			case 1:
				type = 174;
				break;
			case 2:
				type = 87;
				break;
			case 3:
				type = 89;
				break;
			case 4:
				type = 92;
				break;
			case 5:
				type = 88;
				break;
			case 6:
				type = 86;
				break;
			}
			Dust obj = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, type, 0f, 0f, 100, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity *= 0.75f;
			int num = Main.rand.Next(-50, 51);
			obj.position.X += num;
			int num2 = Main.rand.Next(-50, 51);
			obj.position.Y += num2;
			obj.velocity.X = (float)(-num) * 0.06f;
			obj.velocity.Y = (float)(-num2) * 0.06f;
		}
	}
}
