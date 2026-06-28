using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class GoldDuckCage : AnimalCage6x3Base
{
	public override void SafeSetStaticDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Sets.CritterCageLidStyle[((ModBlockType)this).Type] = 1;
		((ModTile)this).AddMapEntry(AnimalCage6x3Base.MapColor, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.GoldDuckCage>()).DisplayName);
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		frameCounter++;
		if (frameCounter < 7)
		{
			return;
		}
		frame++;
		if (frame == 3 || frame == 15)
		{
			if (Utils.NextBool(Main.rand, 2))
			{
				frame -= 2;
			}
			frameCounter = 0;
		}
		else if (frame == 5 || frame == 17)
		{
			frameCounter = -608 + Main.rand.Next(120, 240);
		}
		else if (frame == 0 || frame == 12)
		{
			frameCounter = -188 + Main.rand.Next(60, 120);
		}
		else
		{
			frameCounter = 0;
		}
		if (frame >= 24)
		{
			frame = 0;
		}
	}
}
