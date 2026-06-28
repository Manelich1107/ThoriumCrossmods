using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Healer;

public class DarkEffigyBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Dust obj = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 65, 0f, 0f, 75, default(Color), 1.5f);
		obj.noGravity = true;
		obj.velocity *= 0.75f;
		int num = Main.rand.Next(-50, 51);
		obj.position.X += num;
		int num2 = Main.rand.Next(-50, 51);
		obj.position.Y += num2;
		obj.velocity.X = (float)(-num) * 0.05f;
		obj.velocity.Y = (float)(-num2) * 0.05f;
	}
}
