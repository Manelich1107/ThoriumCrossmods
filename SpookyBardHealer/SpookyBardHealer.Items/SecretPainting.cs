using Microsoft.Xna.Framework;
using SpookyBardHealer.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace SpookyBardHealer.Items;

public class SecretPainting : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::SpookyBardHealer.Tiles.SecretPainting>(), 0);
		((Entity)((ModItem)this).Item).width = 16;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("Spooky").Find<ModRarity>("SentientRarity").Type;
	}

	public override void UpdateInventory(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, player.miscCounter + 20))
		{
			CombatText.NewText(player.getRect(), Color.Red, "P L A C E   M E", false, false);
		}
	}

	public override void OnConsumeItem(Player player)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		string[] placeLine = new string[4] { "A finɘ ɒɹʇwork", "A mɒsʇǝɹpiɘce", "Bɘɒutiful!", "1 pǝǝu ʏ0u" };
		CombatText.NewText(player.getRect(), Color.Red, placeLine[Main.rand.Next(placeLine.Length)], false, false);
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		string[] dropLine = new string[3] { "NoooOOOoOOo00Oooo!!1!1!", "Why mnsʇ y0u foɹsɒkǝ mɘ", "D0n't lɘɒvǝ me!!!" };
		CombatText.NewText(((ModItem)this).Item.getRect(), Color.Red, dropLine[Main.rand.Next(dropLine.Length)], false, false);
	}

	public override void OnStack(Item source, int numToTransfer)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		string[] stackLine = new string[3] { "Wǝ. Aɹe. Ouɘ!", "Яǝunion!!", "t0gɘtheɹ, sʇrongǝr!" };
		CombatText.NewText(source.getRect(), Color.Red, stackLine[Main.rand.Next(stackLine.Length)], false, false);
	}

	public override bool OnPickup(Player player)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		string[] pickupLine = new string[4] { "YeeEEeeEǝǝǝeeEǝSSss5!!11!", "Яǝunitɘd 0ncɘ more...", "Ͷevɘɿ leɒvǝ mǝ agɒin!", "GoOd, g0od!!" };
		CombatText.NewText(player.getRect(), Color.Red, pickupLine[Main.rand.Next(pickupLine.Length)], false, false);
		return true;
	}
}
