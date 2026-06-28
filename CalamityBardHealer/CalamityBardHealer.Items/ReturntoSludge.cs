using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace CalamityBardHealer.Items;

public class ReturntoSludge : BardItem
{
	private int sludge = -1;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Damage>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 50;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.damage = 23;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 40, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 6f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SludgeBomb>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bard_Horn;
		((ModItem)this).Item.channel = true;
		((BardItem)this).InspirationCost = 1;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((Color)(ref lightColor)).A = 200;
		return lightColor;
	}

	public override void BardHoldItem(Player player)
	{
		if (!player.channel || (sludge >= 0 && !((Entity)Main.projectile[sludge]).active))
		{
			sludge = -1;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (sludge < 0)
			{
				sludge = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, sludge, 0f, 0f, 0f, 0, 0, 0);
			}
			else if (Main.projectile[sludge].ai[0] < 10f)
			{
				Main.projectile[sludge].ai[0] += 1f;
				Projectile obj = Main.projectile[sludge];
				obj.damage += damage;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, sludge, 0f, 0f, 0f, 0, 0, 0);
				for (int i = 1; i <= 5; i++)
				{
					int abyssal = Dust.NewDust(((Entity)Main.projectile[sludge]).position, ((Entity)Main.projectile[sludge]).width, ((Entity)Main.projectile[sludge]).height, 173, 0f, 0f, 100, default(Color), 0.7f + Main.projectile[sludge].ai[0] * 0.1f);
					Main.dust[abyssal].noGravity = true;
					Dust obj2 = Main.dust[abyssal];
					obj2.velocity *= (float)i;
				}
			}
			else
			{
				sludge = -1;
				player.channel = false;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("PurifiedGel").Type, 15).AddIngredient(calamity.Find<ModItem>("BlightedGel").Type, 15)
				.AddTile(220)
				.Register();
		}
	}
}
