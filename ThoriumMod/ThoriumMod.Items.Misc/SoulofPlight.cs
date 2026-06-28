using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "MoltenResidue" })]
public class SoulofPlight : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		Sets.AnimatesAsSoul[((ModItem)this).Item.type] = true;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(6, 4, false));
		((ModItem)this).Item.ResearchUnlockCount = 25;
		Sets.ItemIconPulse[((ModItem)this).Item.type] = true;
		Sets.ItemNoGravity[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		((ModItem)this).Item.rare = 3;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 1f;
	}

	public override void PostUpdate()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		float lightLevel = (float)Main.rand.Next(90, 111) * 0.01f;
		lightLevel *= Main.essScale;
		Lighting.AddLight(((Entity)((ModItem)this).Item).Center, new Vector3(0.3f * lightLevel, 0.2f * lightLevel, 0.08f * lightLevel));
	}
}
