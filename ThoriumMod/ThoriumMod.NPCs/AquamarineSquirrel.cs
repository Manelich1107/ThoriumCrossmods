using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.NPCs;

public class AquamarineSquirrel : GemSquirrelBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModNPC)this).Type] = ModContent.ItemType<Aquamarine>();
	}

	public override void SafeSetDefaults()
	{
		((ModNPC)this).NPC.catchItem = (short)ModContent.ItemType<global::ThoriumMod.Items.Misc.AquamarineSquirrel>();
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 92, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
		}
	}
}
