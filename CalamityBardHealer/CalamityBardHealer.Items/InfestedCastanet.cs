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

public class InfestedCastanet : BardItem
{
	private int comboCounter;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<JumpHeight>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.useStyle = 13;
		((ModItem)this).Item.useTime = 9;
		((ModItem)this).Item.useAnimation = 9;
		((ModItem)this).Item.damage = 18;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.InfestedCastanet>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Castanet;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)comboCounter, (float)(player.itemTimeMax * 2), 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		if (++comboCounter > 1)
		{
			comboCounter = 0;
		}
		return false;
	}
}
