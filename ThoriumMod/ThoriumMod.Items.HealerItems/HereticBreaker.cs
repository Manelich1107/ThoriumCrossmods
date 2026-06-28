using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class HereticBreaker : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 14;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		healType = HealType.Ally;
		healAmount = 0;
		healDisplay = true;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 7, 50);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetThoriumPlayer().darkAura)
		{
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 27, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1.8f);
				Main.dust[dust].noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 10; i++)
			{
				int dust2 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1f);
				Main.dust[dust2].noGravity = true;
			}
		}
		if (!target.IsHostile())
		{
			return;
		}
		IEntitySource source = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
		for (int k = 0; k < 255; k++)
		{
			Player other = Main.player[k];
			if (((Entity)other).active && !other.dead && other != player && other.statLife < other.statLifeMax2 && ((Entity)other).DistanceSQ(((Entity)player).Center) < 202500f)
			{
				Projectile.NewProjectile(source, ((Entity)other).Center, Vector2.Zero, ModContent.ProjectileType<HealNoEffects>(), 0, 0f, ((Entity)player).whoAmI, 0f, (float)((Entity)other).whoAmI, 0f);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 8);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 8);
		obj.AddTile(16);
		obj.Register();
	}
}
