using System.Collections.Generic;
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

public class InfrasonicTuner : ModItem
{
	private bool updateDelay;

	public Texture2D glowTexture => ((ModType)this).Mod.Assets.Request<Texture2D>("Items/InfrasonicTuner_Glow", (AssetRequestMode)2).Value;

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
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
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
				modPlayer.voidMeter -= 25f;
				VoidPlayer.VoidEffect(player, -25, false, true);
			}
			if (!hideVisual && ((Entity)player).whoAmI == Main.myPlayer)
			{
				int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Subsonic Tuner"), ((Entity)player).Top, Vector2.UnitY * -4f, ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.InfrasonicTuner>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			return;
		}
		ModItem modItem = player.HeldItem.ModItem;
		BardItem instrument = (BardItem)(object)((modItem is BardItem) ? modItem : null);
		if (instrument == null || (player.GetModPlayer<VoidPlayer>().safetySwitch && !(player.GetModPlayer<VoidPlayer>().voidMeter > 0f)) || (PlayerHelper.GetThoriumPlayer(player).bardResource >= instrument.InspirationCost && PlayerHelper.GetThoriumPlayer(player).bardResource != 0))
		{
			return;
		}
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("SpookyBardHealer", ref spooky))
		{
			int b = spooky.Find<ModBuff>("SerSemisonic").Type;
			if (!player.HasBuff(b) && !player.HasBuff(spooky.Find<ModBuff>("SerSemisonicCooldown").Type))
			{
				player.AddBuff(b, 600, true, false);
			}
			b = spooky.Find<ModBuff>("InkLeaking").Type;
			if (!player.HasBuff(b))
			{
				player.AddBuff(b, 300, true, false);
			}
		}
		updateDelay = true;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			Recipe recipe = ((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<SubsonicTuner>(), 1);
			Mod spooky = default(Mod);
			if (ModLoader.TryGetMod("SpookyBardHealer", ref spooky))
			{
				recipe.AddIngredient(spooky.Find<ModItem>("CursedCassette").Type, 1).AddIngredient(spooky.Find<ModItem>("LeakingInkPipe").Type, 1);
			}
			recipe.AddIngredient(sots.Find<ModItem>("SanguiteBar").Type, 8).AddTile(134).Register();
		}
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		if (!ModLoader.HasMod("SpookyBardHealer"))
		{
			return;
		}
		int line = -1;
		foreach (TooltipLine l in tooltips)
		{
			if (l.Mod == "Terraria" && l.Name.Contains("Tooltip") && !l.Text.StartsWith("'") && !l.Text.StartsWith("\""))
			{
				line++;
			}
		}
		foreach (TooltipLine m in tooltips)
		{
			if (m.Mod == "Terraria" && m.Name == "Tooltip" + line)
			{
				m.Text = m.Text + "\n" + Language.GetTextValue("Mods.SOTSBardHealer.ItemDescriptions.InfrasonicTunerExtras");
			}
		}
	}

	public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
	{
		if (!(incomingItem.ModItem is HypersonicTuner) && !(incomingItem.ModItem is SubsonicTuner))
		{
			return !(incomingItem.ModItem is TesseractTuner);
		}
		return false;
	}
}
