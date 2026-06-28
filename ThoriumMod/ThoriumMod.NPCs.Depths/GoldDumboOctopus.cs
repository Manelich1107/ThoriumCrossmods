using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.NPCs.Depths;

public class GoldDumboOctopus : DumboOctopusBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.GoldCrittersCollection.Add(((ModNPC)this).NPC.type);
	}

	public override void SafeSetDefaults()
	{
		((ModNPC)this).NPC.rarity = 3;
		((ModNPC)this).NPC.catchItem = (short)ModContent.ItemType<global::ThoriumMod.Items.Depths.GoldDumboOctopus>();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new GoldCritterUICollectionInfoProvider(DumboOctopusBase.IsRegularVariant.ToArray(), ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[((ModNPC)this).NPC.type]);
	}

	public override void SafeAI()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 150))
		{
			int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 269, 0f, 0f, 150, default(Color), 1.2f);
			Main.dust[dust].noGravity = true;
			Main.dust[dust].scale = 1.2f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
		}
	}
}
