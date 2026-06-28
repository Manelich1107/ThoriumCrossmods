using Terraria;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class ColoredDamageTypesSupport : ModSupportModule
{
	public ColoredDamageTypesSupport()
		: base("ColoredDamageTypes")
	{
	}

	public override void PostSetupContent()
	{
		if (!Main.dedServ)
		{
			(int, int, int) healerTooltipColor = (222, 151, 0);
			(int, int, int) healerDamageColor = (249, 222, 87);
			(int, int, int) healerCritColor = (222, 151, 0);
			(int, int, int) bardTooltipColor = (255, 126, 112);
			(int, int, int) bardDamageColor = (255, 182, 130);
			(int, int, int) bardCritColor = (255, 98, 81);
			base.OtherMod.Call(new object[5]
			{
				"AddDamageType",
				ThoriumDamageBase<HealerDamage>.Instance,
				healerTooltipColor,
				healerDamageColor,
				healerCritColor
			});
			base.OtherMod.Call(new object[5]
			{
				"AddDamageType",
				ThoriumDamageBase<BardDamage>.Instance,
				bardTooltipColor,
				bardDamageColor,
				bardCritColor
			});
		}
	}
}
