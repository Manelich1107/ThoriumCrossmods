using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class SoulAnchor : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DummyDamage>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool CanUseItem(Player player)
	{
		return !player.HasBuff(ModContent.BuffType<RevivalExhaustion>());
	}

	public override bool AltFunctionUse(Player player)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return player.GetThoriumPlayer().anchorLocation != Vector2.Zero;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				DoTeleport(player);
				player.AddBuff(ModContent.BuffType<Mortality>(), 600, true, false);
				player.AddBuff(ModContent.BuffType<RevivalExhaustion>(), 18000, true, false);
				player.statLife = thoriumPlayer.anchorLifeStorage;
				thoriumPlayer.anchorLifeStorage = 0;
			}
		}
		else
		{
			SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			thoriumPlayer.anchorLocation = ((Entity)player).Center;
			thoriumPlayer.anchorLifeStorage = player.statLife;
		}
		return false;
	}

	public static void DoTeleport(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			Vector2 newPos = thoriumPlayer.anchorLocation;
			if (newPos != Vector2.Zero)
			{
				thoriumPlayer.anchorLocation = Vector2.Zero;
				player.DoSpecialTeleport(newPos, ThoriumTeleportType.SoulAnchor, broadcast: true);
			}
		}
	}
}
