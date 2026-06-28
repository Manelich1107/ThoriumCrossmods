using System.Linq;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public abstract class RepellentItem : ThoriumItem
{
	private int repellentBuff;

	public override void SetDefaults()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.useStyle = 9;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item3;
		((ModItem)this).Item.buffType = repellentBuff;
		((ModItem)this).Item.buffTime = 36000;
	}

	public override bool CanUseItem(Player player)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)PlayerInput.CurrentInputMode != 4 && !PlayerInput.CursorIsBusy && PlayerInput.Triggers.Current.QuickBuff)
		{
			return !player.buffType.Any((int buff) => ThoriumCacheHandler.RepellentBuff.Contains(buff));
		}
		return base.CanUseItem(player);
	}

	public override bool? UseItem(Player player)
	{
		for (int i = 0; i < player.buffType.Length; i++)
		{
			if (player.buffType[i] != ((ModItem)this).Item.buffType && ThoriumCacheHandler.RepellentBuff.Contains(player.buffType[i]))
			{
				player.DelBuff(i);
				break;
			}
		}
		return null;
	}

	protected void SetRepellentBuff(int buffID)
	{
		repellentBuff = (((ModItem)this).Item.buffType = buffID);
		ThoriumCacheHandler.RepellentBuff.Add(buffID);
	}
}
