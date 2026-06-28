using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.ZRemoved;

public class TheGauntlet : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		isCheat = true;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref ThoriumSounds.Castanet, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		if (Utils.NextFloat(Main.rand) < 0.5f)
		{
			player.KillMe(PlayerDeathReason.ByCustomReason(ThoriumLocalization.TheGauntletDeathText.ToNetworkText(new object[1] { player.name })), (double)player.statLife, 1, false);
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && Utils.NextFloat(Main.rand) < 0.5f)
			{
				target.life = 1;
				target.AddBuff(ModContent.BuffType<TerrariumBacklash>(), 600, false);
			}
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TheBareGauntlet>(), 1);
		obj.AddIngredient(ModContent.ItemType<StoneRed>(), 1);
		obj.AddIngredient(ModContent.ItemType<StoneOrange>(), 1);
		obj.AddIngredient(ModContent.ItemType<StoneYellow>(), 1);
		obj.AddIngredient(ModContent.ItemType<StoneGreen>(), 1);
		obj.AddIngredient(ModContent.ItemType<StoneBlue>(), 1);
		obj.AddIngredient(ModContent.ItemType<StonePurple>(), 1);
		obj.AddTile(412);
		obj.Register();
	}
}
