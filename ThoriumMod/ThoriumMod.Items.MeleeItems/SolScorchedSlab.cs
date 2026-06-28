using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.MeleeItems;

public class SolScorchedSlab : ModItem
{
	public override void SetDefaults()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 94;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 174, 0f, 0f, 125, default(Color), 1f);
		Main.dust[dust].noGravity = true;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		IEntitySource source = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC newTarget = Main.npc[u];
			if (newTarget.CanBeChasedBy((object)null, false) && ((Entity)newTarget).whoAmI != ((Entity)target).whoAmI && ((Entity)player).DistanceSQ(((Entity)newTarget).Center) < 62500f)
			{
				Projectile.NewProjectile(source, ((Entity)newTarget).Center.X, ((Entity)newTarget).Center.Y - 80f, 0f, 4f, ModContent.ProjectileType<SolScorchedSlabPro>(), (int)((float)((HitInfo)(ref hit)).SourceDamage * 0.75f), 1f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SolarPebble>(), 8);
		obj.AddIngredient(2766, 10);
		obj.AddTile(134);
		obj.Register();
	}
}
