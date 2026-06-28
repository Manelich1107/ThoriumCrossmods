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
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;

namespace SOTSBardHealer.Items;

public class SerpentFangScythe : ScytheItem, VoidHybrid
{
	internal Vector2? oldVelocity;

	private int swingDirection;

	public Texture2D glowTexture => ((ModType)this).Mod.Assets.Request<Texture2D>("Items/SerpentFangScythe_Glow", (AssetRequestMode)2).Value;

	public int VoidCost => 9;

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
		((ScytheItem)this).SetStaticDefaultsToScythe();
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 123;
		((ThoriumItem)this).healType = (HealType)1;
		((ThoriumItem)this).healDisplay = true;
		((ThoriumItem)this).healAmount = 4;
		base.scytheSoulCharge = 5;
		((Entity)((ModItem)this).Item).width = 68;
		((Entity)((ModItem)this).Item).height = 104;
		((ModItem)this).Item.value = Item.sellPrice(0, 15, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.useStyle = 100;
		((ModItem)this).Item.noUseGraphic = false;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.knockBack = 10f;
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.SerpentFangScythe>();
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			((ThoriumItem)this).healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)((ThoriumItem)this).healAmount, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
		if (!Main.dedServ)
		{
			((ModItem)this).Item.GetGlobalItem<ItemUseGlow>().glowTexture = glowTexture;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (swingDirection != -1 && swingDirection != 1)
		{
			swingDirection = 1;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float attackTime = ((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Normalize((Vector2)(((_003F?)oldVelocity) ?? (Main.MouseWorld - player.MountedCenter))), type, damage, knockback, ((Entity)player).whoAmI, attackTime, attackTime, player.GetAdjustedItemScale(((ModItem)this).Item));
			((Entity)Main.projectile[z]).direction = swingDirection;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		swingDirection = -swingDirection;
		oldVelocity = null;
		return false;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("SanguiteBar").Type, 15).AddTile(134)
				.Register();
		}
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		player.itemLocation.X -= 18 * ((Entity)player).direction;
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation = Vector2.Zero;
	}

	public override bool MeleePrefix()
	{
		return true;
	}
}
