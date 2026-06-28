using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossFallenBeholder;

[LegacyName(new string[] { "ThermogenicImpaler" })]
public class HellishHalberd : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.Spears[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 35;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<HellishHalberdPro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}

	public override bool? CanAutoReuseItem(Player player)
	{
		if (player.GetThoriumPlayer().hellishHalberdCharge == 5 || ((ModItem)this).Item.useStyle == 1)
		{
			return true;
		}
		return ((ModItem)this).CanAutoReuseItem(player);
	}

	public override void UseAnimation(Player player)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetThoriumPlayer().hellishHalberdCharge == 5)
		{
			((ModItem)this).Item.useStyle = 1;
			((ModItem)this).Item.noMelee = false;
			((ModItem)this).Item.noUseGraphic = false;
			((ModItem)this).Item.UseSound = SoundID.Item74;
		}
		else
		{
			((ModItem)this).Item.useStyle = 5;
			((ModItem)this).Item.noMelee = true;
			((ModItem)this).Item.noUseGraphic = true;
			((ModItem)this).Item.UseSound = SoundID.Item1;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.hellishHalberdCharge == 5)
		{
			thoriumPlayer.hellishHalberdSwingGlow = true;
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 2f, velocity.Y * 2f, ModContent.ProjectileType<HellishHalberdPro2>(), (int)((float)damage * 0.67f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			thoriumPlayer.hellishHalberdCharge = 0;
		}
		else
		{
			thoriumPlayer.hellishHalberdSwingGlow = false;
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (((ModItem)this).Item.useStyle == 1)
		{
			int thermoDust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 6, 0f, 0f, 100, default(Color), 1.5f);
			Main.dust[thermoDust].noGravity = true;
			Main.dust[thermoDust].velocity.X = 0f;
			Main.dust[thermoDust].velocity.Y = (float)Main.rand.Next(-8, -4) * 0.5f;
		}
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/HellishHalberd_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
