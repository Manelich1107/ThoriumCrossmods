using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SpookyBardHealer.Items;

public class MushDrum : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<JumpHeight>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.damage = 10;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.buyPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MushDrumSpore>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.BassDrum_Sound;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = 0; i < 3; i++)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity + Utils.NextVector2CircularEdge(Main.rand, (float)(i + 1), (float)(i + 1)), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spooky.Find<ModItem>("SpookyGlowshroom").Type, 30).AddTile(18)
				.Register();
		}
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation = ((((Entity)player).direction == -1) ? ((Entity)player).BottomRight : ((Entity)player).BottomLeft);
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).HoldStyle(player, itemFrame);
	}
}
