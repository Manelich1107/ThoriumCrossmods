using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class MeatSlab : ModItem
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
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item2, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		player.AddBuff(26, 1800, true, false);
		return false;
	}
}
