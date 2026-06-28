using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class Gashadokuro : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(3, 3, false));
		base.Empowerments.AddInfo<AttackSpeed>((byte)4, 0);
		base.Empowerments.AddInfo<Defense>((byte)4, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)4, 0);
		base.Empowerments.AddInfo<MovementSpeed>((byte)4, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)4, 0);
		base.Empowerments.AddInfo<JumpHeight>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 56;
		((ModItem)this).Item.useStyle = 14;
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.useTime = 60;
		((ModItem)this).Item.useAnimation = 60;
		((ModItem)this).Item.damage = 888;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.crit = 66;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 10f;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("CalamityRed").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 10;
		}
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.Gashadokuro>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = new SoundStyle("CalamityBardHealer/Sounds/CalamityBell", (SoundType)0);
		((BardItem)this).InspirationCost = 2;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
