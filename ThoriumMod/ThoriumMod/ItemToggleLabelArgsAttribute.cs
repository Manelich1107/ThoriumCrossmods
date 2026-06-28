using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class ItemToggleLabelArgsAttribute : LabelArgsAttribute
{
	public ItemToggleLabelArgsAttribute(string name)
		: this(name, name)
	{
	}

	public ItemToggleLabelArgsAttribute(string iconName, string name)
		: base(new object[2]
		{
			iconName,
			"$Items." + name + ".DisplayName"
		})
	{
	}
}
