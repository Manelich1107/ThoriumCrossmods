using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.NPCs.Depths;

public class BlueLobster : LobsterBase
{
	public override void SafeSetStaticDefaults()
	{
		LobsterBase.IsRegularVariant.Add(((ModNPC)this).NPC.type);
	}

	public override void SafeSetDefaults()
	{
		((ModNPC)this).NPC.catchItem = (short)ModContent.ItemType<global::ThoriumMod.Items.Depths.BlueLobster>();
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 0.75f);
			}
		}
	}
}
