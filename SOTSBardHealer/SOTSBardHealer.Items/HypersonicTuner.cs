using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS.Void;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace SOTSBardHealer.Items;

public class HypersonicTuner : ModItem
{
	public Texture2D glowTexture => ((ModType)this).Mod.Assets.Request<Texture2D>("Items/HypersonicTuner_Glow", (AssetRequestMode)2).Value;

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Item[((ModItem)this).Item.type].Value.Width * 0.5f, (float)((Entity)((ModItem)this).Item).height * 0.5f);
		Main.spriteBatch.Draw(glowTexture, new Vector2(((Entity)((ModItem)this).Item).Center.X - (float)(int)Main.screenPosition.X, ((Entity)((ModItem)this).Item).Center.Y - (float)(int)Main.screenPosition.Y), (Rectangle?)null, Color.White, rotation, drawOrigin, scale, (SpriteEffects)0, 0f);
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 48;
		((ModItem)this).Item.rare = 9;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		VoidPlayer obj = VoidPlayer.ModPlayer(player);
		obj.voidMeterMax2 += PlayerHelper.GetThoriumPlayer(player).bardResourceMax2;
		obj.voidRegenSpeed += PlayerHelper.GetThoriumPlayer(player).inspirationRegenBonus - 1f;
		player.GetModPlayer<SecretsOfThoriumPlayer>().HypersonicTuner = true;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<SubsonicTuner>(), 1).AddIngredient(sots.Find<ModItem>("PhaseBar").Type, 16)
				.AddIngredient(sots.Find<ModItem>("DissolvingBrilliance").Type, 1)
				.AddTile(134)
				.Register();
		}
	}

	public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
	{
		if (!(incomingItem.ModItem is SubsonicTuner) && !(incomingItem.ModItem is InfrasonicTuner))
		{
			return !(incomingItem.ModItem is TesseractTuner);
		}
		return false;
	}
}
