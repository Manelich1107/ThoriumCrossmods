using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class ResonatorsArm : BardItem
{
	private int handsOnSlot = -1;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			handsOnSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_HandsOn", (EquipType)3, (ModItem)null, ((ModType)this).Name + "_HandsOn", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<MovementSpeed>(2);
		Empowerments.AddInfo<JumpHeight>(3);
	}

	public override void SetBardDefaults()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 62;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item39;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ResonatorsArmPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void BardHoldItem(Player player)
	{
		player.handon = handsOnSlot;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.altFunctionUse == 2)
		{
			cost = 5;
		}
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			type = ModContent.ProjectileType<ResonatorsArmPro3>();
			damage = 0;
			velocity *= 0f;
		}
		else if (player.GetThoriumPlayer().itemResonatorsArmCharged)
		{
			damage *= 3;
			type = ModContent.ProjectileType<ResonatorsArmPro2>();
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			Vector2 offset = default(Vector2);
			for (int l = 0; l < 20; l++)
			{
				((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
				Dust obj = Dust.NewDustDirect(((Entity)player).position + offset, ((Entity)player).width, ((Entity)player).height, 89, 0f, 0f, 0, default(Color), 1.25f);
				obj.noGravity = true;
				obj.velocity = -offset * 0.05f;
			}
			thoriumPlayer.itemResonatorsArmTimer = 20;
			SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		}
		else if (thoriumPlayer.itemResonatorsArmCharged)
		{
			SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			thoriumPlayer.itemResonatorsArmCharged = false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleResonatorsArm, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(2260, 20);
		donatorRecipe.AddIngredient(521, 12);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
