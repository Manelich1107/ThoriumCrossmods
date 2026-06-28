using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class DarkContagionDebuff : ModBuff
{
	public override void Update(NPC npc, ref int buffIndex)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		npc.GetThoriumGlobalNPC().debuffDarkContagion = true;
		if (Main.netMode == 2)
		{
			return;
		}
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target = Main.npc[i];
			if (((Entity)target).whoAmI != ((Entity)npc).whoAmI && target.CanBeChasedBy((object)null, false) && !target.buffImmune[((ModBuff)this).Type] && !target.HasBuff(((ModBuff)this).Type) && ((Entity)target).DistanceSQ(((Entity)npc).Center) < 22500f)
			{
				target.AddBuff(((ModBuff)this).Type, 300, false);
				SoundEngine.PlaySound(ref SoundID.Item95, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				for (int k = 0; k < 15; k++)
				{
					Dust.NewDustDirect(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 173, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, default(Color), 1.5f).noGravity = true;
				}
			}
		}
	}
}
