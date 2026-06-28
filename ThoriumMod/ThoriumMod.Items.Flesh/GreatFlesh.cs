using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Flesh;

public class GreatFlesh : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
		Sets.IsAPickup[((ModItem)this).Item.type] = true;
		Sets.ItemsThatShouldNotBeInInventory[((ModItem)this).Item.type] = true;
		Sets.ItemSpawnDecaySpeed[((ModItem)this).Item.type] = 4;
		Sets.IgnoresEncumberingStone[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
	}

	public override bool ItemSpace(Player player)
	{
		return true;
	}

	public override bool CanPickup(Player player)
	{
		return true;
	}

	public override bool OnPickup(Player player)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int healed = Main.rand.Next(3, 6);
		player.HealLife(healed);
		player.AddBuff(ModContent.BuffType<FleshFrenzy>(), 300, true, false);
		SoundEngine.PlaySound(ref SoundID.NPCDeath12, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		return false;
	}
}
