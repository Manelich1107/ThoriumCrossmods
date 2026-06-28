using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class HarmonyoftheOldGod : BardItem
{
	internal bool shootClient;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityHunt");
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Damage>((byte)4, 0);
		base.Empowerments.AddInfo<Defense>((byte)4, 0);
		base.Empowerments.AddInfo<InvincibilityFrames>((byte)4, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)4, 0);
		base.Empowerments.AddInfo<MovementSpeed>((byte)4, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)4, 0);
		base.Empowerments.AddInfo<JumpHeight>((byte)4, 0);
		base.Empowerments.AddInfo<AquaticAbility>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 52;
		((Entity)((ModItem)this).Item).height = 106;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.useTime = 5;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.damage = 1357;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.crit = 36;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 10f;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("BurnishedAuric").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 1f;
		if (ModLoader.HasMod("CalamityHunt"))
		{
			((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.HarmonyoftheOldGod>();
		}
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/Violince", (SoundType)0);
		((SoundStyle)(ref value)).SoundLimitBehavior = (SoundLimitBehavior)1;
		((SoundStyle)(ref value)).MaxInstances = 5;
		item.UseSound = value;
		((BardItem)this).InspirationCost = 1;
	}

	public override void BardHoldItem(Player player)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[((ModItem)this).Item.shoot] <= 0)
		{
			int z = Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), ((Entity)player).Center, Vector2.Zero, ((ModItem)this).Item.shoot, player.GetWeaponDamage(((ModItem)this).Item, false), ((ModItem)this).Item.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		shootClient = true;
		if (player.itemAnimationMax == player.itemAnimation || player.itemAnimation == player.itemTime)
		{
			ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
			modPlayer.bardResource++;
		}
		return false;
	}
}
