using System;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ZRemoved;

[Autoload(false)]
public class RemovedItem : ModItem
{
	private readonly string name;

	public override string Name => name;

	public override string Texture => "ThoriumMod/Items/ZRemoved/RemovedItem";

	protected override bool CloneNewInstances => true;

	public override LocalizedText DisplayName => ((ModType)this).Mod.GetLocalization(((ModItem)this).LocalizationCategory + ".RemovedItems." + ((ModType)this).Name + ".DisplayName", (Func<string>)((ModType)this).PrettyPrintName);

	public override LocalizedText Tooltip => TooltipText;

	public static LocalizedText TooltipText { get; private set; }

	public RemovedItem(string name)
	{
		this.name = name;
	}

	public override void SetStaticDefaults()
	{
		string category = ((ModItem)this).LocalizationCategory + ".RemovedItems.";
		if (TooltipText == null)
		{
			TooltipText = ((ModType)this).Mod.GetLocalization(category + "Tooltip", (Func<string>)null);
		}
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.maxStack = 9999;
	}
}
