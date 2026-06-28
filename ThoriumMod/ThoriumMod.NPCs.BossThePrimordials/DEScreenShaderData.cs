using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs.BossThePrimordials;

public class DEScreenShaderData : ScreenShaderData
{
	private int YIndex;

	public DEScreenShaderData(string passName)
		: base(passName)
	{
	}

	private void UpdateYIndex()
	{
		int YType = ModContent.NPCType<DreamEater>();
		if (YIndex >= 0 && ((Entity)Main.npc[YIndex]).active && Main.npc[YIndex].type == YType)
		{
			return;
		}
		YIndex = -1;
		for (int i = 0; i < Main.npc.Length; i++)
		{
			if (((Entity)Main.npc[i]).active && Main.npc[i].type == YType)
			{
				YIndex = i;
				break;
			}
		}
	}

	public override void Apply()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UpdateYIndex();
		if (YIndex != -1)
		{
			((ScreenShaderData)this).UseTargetPosition(((Entity)Main.npc[YIndex]).Center);
		}
		((ScreenShaderData)this).Apply();
	}
}
