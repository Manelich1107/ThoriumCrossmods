using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class SpiritsGraceBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		player.maxRunSpeed += 1.5f;
		player.runAcceleration += 0.1f;
		player.SetImmune(2, 0);
		if (!player.sleeping.isSleeping && ((Entity)(object)player).IsOnStandableGround())
		{
			int num37 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 57, 0f, 0f, 200, default(Color), 1.5f);
			Main.dust[num37].noGravity = true;
			Main.dust[num37].noLight = true;
			Dust obj = Main.dust[num37];
			obj.velocity *= 0f;
		}
	}
}
