using CalamityMod.Items;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;

namespace RagnarokMod.Items.BardItems.Percussion;

public class DrumStick : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<MovementSpeed>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 110;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 25;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = false;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLimeBuyPrice;
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<NoProj>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public void TriggerMeleeHit(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref RagnarokModSounds.bonk, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			ModProjectile obj = thorium.Find<ModProjectile>("DrumMalletPro3");
			int projType = ((obj != null) ? obj.Type : (-1));
			if (projType >= 0)
			{
				Projectile.NewProjectile(((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, projType, damageDone, hit.Knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<DrumMallet>(1).AddIngredient<PerennialBar>(8)
			.AddTile(134)
			.Register();
	}
}
