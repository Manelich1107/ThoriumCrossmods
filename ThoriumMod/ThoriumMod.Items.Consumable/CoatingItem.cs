using System;
using System.Linq;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public abstract class CoatingItem : ThoriumItem
{
	public virtual int CoatingBuff => 0;

	public virtual int PrimaryIngredientType => 0;

	public virtual int PrimaryIngredientAmount => 0;

	public sealed override void SetStaticDefaults()
	{
		int coatingBuff = CoatingBuff;
		if (coatingBuff > 0)
		{
			ThoriumCacheHandler.CoatingBuff.Add(coatingBuff);
		}
		((ModItem)this).Item.ResearchUnlockCount = 20;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.useStyle = 9;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 5, 0);
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item3;
		((ModItem)this).Item.buffType = CoatingBuff;
		((ModItem)this).Item.buffTime = 36000;
	}

	public override bool CanUseItem(Player player)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)PlayerInput.CurrentInputMode != 4 && !PlayerInput.CursorIsBusy && PlayerInput.Triggers.Current.QuickBuff)
		{
			return !player.buffType.Any((int buff) => ThoriumCacheHandler.CoatingBuff.Contains(buff));
		}
		return base.CanUseItem(player);
	}

	public override bool? UseItem(Player player)
	{
		for (int i = 0; i < player.buffType.Length; i++)
		{
			int buff = player.buffType[i];
			if (buff != ((ModItem)this).Item.buffType && ThoriumCacheHandler.CoatingBuff.Contains(buff))
			{
				player.DelBuff(i);
				break;
			}
		}
		return null;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(126, 1);
		if (PrimaryIngredientType > 0 && PrimaryIngredientAmount > 0)
		{
			recipe.AddIngredient(PrimaryIngredientType, PrimaryIngredientAmount);
			recipe.AddTile(243);
			recipe.Register();
			return;
		}
		throw new Exception("PrimaryIngredientType or PrimaryIngredientAmount do not have proper values!");
	}
}
