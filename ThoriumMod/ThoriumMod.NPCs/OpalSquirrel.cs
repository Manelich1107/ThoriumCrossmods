using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.NPCs;

public class OpalSquirrel : GemSquirrelBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModNPC)this).Type] = ModContent.ItemType<Opal>();
	}

	public override void SafeSetDefaults()
	{
		((ModNPC)this).NPC.catchItem = (short)ModContent.ItemType<global::ThoriumMod.Items.Misc.OpalSquirrel>();
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 5; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 86, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 88, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
		}
	}
}
