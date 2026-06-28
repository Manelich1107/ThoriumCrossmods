using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS.Void;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace SOTSBardHealer.Items;

public class SubsonicTuner : ModItem
{
	private bool updateDelay;

	public Texture2D glowTexture => ((ModType)this).Mod.Assets.Request<Texture2D>("Items/SubsonicTuner_Glow", (AssetRequestMode)2).Value;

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
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		player.GetModPlayer<SecretsOfThoriumPlayer>().SubsonicTuner = player.HeldItem.ModItem is VoidHybrid;
		if (updateDelay)
		{
			updateDelay = false;
			PlayerHelper.GetThoriumPlayer(player).HealInspiration(PlayerHelper.GetThoriumPlayer(player).bardResourceMax2 - PlayerHelper.GetThoriumPlayer(player).bardResource, false);
			if (!player.GetModPlayer<VoidPlayer>().frozenVoid)
			{
				VoidPlayer modPlayer = player.GetModPlayer<VoidPlayer>();
				modPlayer.voidMeter -= 50f;
				VoidPlayer.VoidEffect(player, -50, false, true);
			}
			if (!hideVisual && ((Entity)player).whoAmI == Main.myPlayer)
			{
				int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Subsonic Tuner"), ((Entity)player).Top, Vector2.UnitY * -4f, ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.SubsonicTuner>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else
		{
			ModItem modItem = player.HeldItem.ModItem;
			BardItem instrument = (BardItem)(object)((modItem is BardItem) ? modItem : null);
			if (instrument != null && (!player.GetModPlayer<VoidPlayer>().safetySwitch || player.GetModPlayer<VoidPlayer>().voidMeter > 0f) && (PlayerHelper.GetThoriumPlayer(player).bardResource < instrument.InspirationCost || PlayerHelper.GetThoriumPlayer(player).bardResource == 0))
			{
				updateDelay = true;
			}
		}
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("VibrantBar").Type, 4).AddTile(16)
				.Register();
		}
	}

	public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
	{
		if (!(incomingItem.ModItem is HypersonicTuner) && !(incomingItem.ModItem is InfrasonicTuner))
		{
			return !(incomingItem.ModItem is TesseractTuner);
		}
		return false;
	}
}
