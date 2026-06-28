using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class ScytheofUndoingBuff : ModBuff
{
	public static readonly int DamageReduction = 15;

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.moveSpeed += 0.2f;
		player.runAcceleration += 0.075f;
		player.accRunSpeed += 1f;
		player.GetThoriumPlayer().thoriumEndurance += (float)DamageReduction / 100f;
		player.GetThoriumPlayer().mitigatePercentage += (float)DamageReduction / 100f;
		thoriumPlayer.buffScytheofUndoingTransformationActive = true;
		if (player.buffTime[buffIndex] <= 300)
		{
			Dust obj = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 5, 0f, 0f, 0, new Color(255, 98, 236), 2f);
			obj.noGravity = true;
			obj.velocity *= 0.75f;
			int num = Main.rand.Next(-50, 51);
			obj.position.X += num;
			int num2 = Main.rand.Next(-50, 51);
			obj.position.Y += num2;
			obj.velocity.X = (float)(-num) * 0.065f;
			obj.velocity.Y = (float)(-num2) * 0.065f;
		}
	}
}
