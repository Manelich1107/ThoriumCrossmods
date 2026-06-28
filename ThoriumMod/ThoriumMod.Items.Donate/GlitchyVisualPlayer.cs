using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Effects;

namespace ThoriumMod.Items.Donate;

public class GlitchyVisualPlayer : ModPlayer
{
	public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
	{
		bool chooseGlitch = Main.GameUpdateCount % 2 == 0;
		if (Main.netMode == 0)
		{
			if (!Main.hasFocus)
			{
				chooseGlitch = true;
			}
		}
		else if (!Main.hasFocus)
		{
			chooseGlitch = Main.GameUpdateCount % 4 < 2;
		}
		int shaderPick = (chooseGlitch ? ThoriumDyes.GlitchLinesShaderID : ThoriumDyes.GlitchRandomPixelShaderID);
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.head == EquipLoader.GetEquipSlot(((ModType)this).Mod, "GlitchyMask", (EquipType)0))
		{
			drawInfo.cHead = shaderPick;
		}
		if (drawPlayer.body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "GlitchyShirt", (EquipType)1))
		{
			drawInfo.cBody = shaderPick;
		}
		if (drawPlayer.legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "GlitchyPants", (EquipType)2))
		{
			drawInfo.cLegs = shaderPick;
		}
	}
}
