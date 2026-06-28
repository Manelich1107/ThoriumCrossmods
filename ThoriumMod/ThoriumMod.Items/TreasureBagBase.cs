using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items;

public abstract class TreasureBagBase : ModItem
{
	public abstract int BossType { get; }

	public virtual bool DropDevSets => true;

	public override LocalizedText DisplayName => TreasureBagText.WithFormatArgs(new object[1] { (BossType < NPCID.Count) ? Lang.GetNPCName(BossType) : NPCLoader.GetNPC(BossType).DisplayName });

	public override LocalizedText Tooltip => Language.GetText("CommonItemTooltip.RightClickToOpen");

	public static LocalizedText TreasureBagText { get; private set; }

	public sealed override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 3;
		if (TreasureBagText == null)
		{
			TreasureBagText = ((ModType)this).Mod.GetLocalization("Common.TreasureBag", (Func<string>)null);
		}
		Sets.BossBag[((ModItem)this).Item.type] = true;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.expert = true;
		((ModItem)this).Item.rare = 9;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override bool CanRightClick()
	{
		return true;
	}

	public sealed override void RightClick(Player player)
	{
		if (DropDevSets)
		{
			IEntitySource source = player.GetSource_OpenItem(((ModItem)this).Type, (string)null);
			player.TryGettingThoriumDevArmor(source, ((ModItem)this).Type);
		}
		SafeRightClick(player);
	}

	public virtual void SafeRightClick(Player player)
	{
	}
}
