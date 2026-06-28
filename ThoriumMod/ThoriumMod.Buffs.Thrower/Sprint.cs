using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Thrower;

public class Sprint : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed += 0.25f;
		player.runAcceleration += 0.075f;
		player.accRunSpeed += 1f;
		if (((Entity)player).velocity.X > 0f || ((Entity)player).velocity.X < 0f)
		{
			for (int k = 0; k < 2; k++)
			{
				int dust1 = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y) - ((Entity)player).velocity * 0.5f, ((Entity)player).width, ((Entity)player).height, 10, 0f, 0f, 125, default(Color), 1.5f);
				Main.dust[dust1].noGravity = true;
			}
		}
	}
}
