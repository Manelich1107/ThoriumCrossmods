using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace SOTSBardHealer.Items;

public class PhaseKarambit : ThoriumItem
{
	public Texture2D glowTexture => ((ModType)this).Mod.Assets.Request<Texture2D>("Items/PhaseKarambit_Glow", (AssetRequestMode)2).Value;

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
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerNon = true;
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 58;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((ModItem)this).Item.damage = 76;
		((ModItem)this).Item.knockBack = 4.7f;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = 9;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.PhaseKarambit>();
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return false;
		}
		Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Projectile projectile = enumerator.Current;
			if (projectile.type == type && projectile.owner == ((Entity)player).whoAmI && projectile.ai[0] == 0f)
			{
				return false;
			}
		}
		int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		return false;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("PhaseBar").Type, 15).AddTile(134)
				.Register();
		}
	}
}
