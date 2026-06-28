using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace SOTSBardHealer.Items;

public class SerpentCharmerofSage : BigInstrumentItemBase, VoidHybrid
{
	public Texture2D glowTexture => ((ModType)this).Mod.Assets.Request<Texture2D>("Items/SerpentCharmerofSage_Glow", (AssetRequestMode)2).Value;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public int VoidCost => 5 * (4 - (int)MathHelper.Clamp((float)(int)BitsByte.op_Implicit(((BardItem)this).NetInfo), 1f, 3f));

	public override int InspirationCostOnFail => 0;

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

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		((BardItem)this).Empowerments.AddInfo<FlightTime>((byte)4, 0);
		((BardItem)this).Empowerments.AddInfo<AttackSpeed>((byte)4, 0);
		((BardItem)this).Empowerments.AddInfo<InvincibilityFrames>((byte)4, 0);
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SafeSetBardDefaults()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 84;
		((Entity)((ModItem)this).Item).height = 22;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.damage = 69;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 15, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CharmedSerpent>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Flute_Sound;
		if (!Main.dedServ)
		{
			((ModItem)this).Item.GetGlobalItem<ItemUseGlow>().glowTexture = glowTexture;
		}
	}

	public override void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			position += Vector2.Normalize(velocity) * 78f;
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)level, (float)player.altFunctionUse, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		duration += 120;
		level = BitsByte.op_Implicit(((BardItem)this).NetInfo);
		level++;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("SteamFlute").Type, 1).AddIngredient(sots.Find<ModItem>("SanguiteBar").Type, 15)
				.AddTile(134)
				.Register();
		}
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 4 : 6), (float)(ModLoader.HasMod("Look") ? 2 : 4)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}
}
