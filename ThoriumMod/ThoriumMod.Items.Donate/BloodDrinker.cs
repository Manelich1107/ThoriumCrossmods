using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "TlordsTsword" })]
public class BloodDrinker : ThoriumItem
{
	public static readonly int BloodCount = 20;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { BloodCount });

	public override void SetDefaults()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 44;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BloodDrinkerPro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return player.GetThoriumPlayer().bloodEssenceDonate > 0;
	}

	public override void UseAnimation(Player player)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = SoundID.Item34;
			((ModItem)this).Item.useStyle = 5;
			Item.staff[((ModItem)this).Item.type] = true;
			((ModItem)this).Item.noMelee = true;
		}
		else
		{
			((ModItem)this).Item.UseSound = SoundID.Item1;
			((ModItem)this).Item.useStyle = 1;
			Item.staff[((ModItem)this).Item.type] = false;
			((ModItem)this).Item.noMelee = false;
		}
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.bloodEssenceDonate < BloodCount && target.IsHostile())
		{
			thoriumPlayer.bloodEssenceDonate += 2;
			for (int i = 0; i < 15; i++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 235, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-55, 56);
				int num8 = Main.rand.Next(-55, 56);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			int bloodEssenceDonate = thoriumPlayer.bloodEssenceDonate;
			if (bloodEssenceDonate > 0)
			{
				if (bloodEssenceDonate > 1)
				{
					player.HealLife(bloodEssenceDonate);
				}
				damage = (int)((float)damage * ((float)bloodEssenceDonate * 0.2f));
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Center.Y, velocity.X, velocity.Y, type, damage, knockback, ((Entity)player).whoAmI, (float)bloodEssenceDonate, 0f, 0f);
				thoriumPlayer.bloodEssenceDonate = 0;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BloodCell>(), 7);
		obj.AddTile(134);
		obj.Register();
	}
}
