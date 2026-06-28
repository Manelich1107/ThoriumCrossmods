using CalamityBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

public class ScreamingClam : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 80, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		player.GetModPlayer<ThorlamityPlayer>().screamingClam = true;
		int p = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.ScreamingClam>();
		int z = player.ownedProjectileCounts[p];
		if (z <= 0 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Screaming Clam"), player.MountedCenter, ((Entity)player).velocity, p, (int)((StatModifier)(ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance))).ApplyTo(22f), 0f, ((Entity)player).whoAmI, (float)z, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
