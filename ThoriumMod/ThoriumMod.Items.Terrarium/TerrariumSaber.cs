using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Terrarium;

public class TerrariumSaber : ThoriumItem
{
	public static readonly int[] dusts = new int[7] { 90, 174, 87, 89, 92, 88, 86 };

	public override void SetDefaults()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 115;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 13, 50, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<TerrariumBacklash>(), 240, false);
		Vector2 vector = ((Entity)target).Center - ((Entity)player).Center;
		float speed = 10f;
		float mag = ((Vector2)(ref vector)).Length();
		if (mag > speed)
		{
			mag = speed / mag;
			vector *= mag;
		}
		int numberProjectiles = 3;
		IEntitySource source = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
		for (int i = 0; i < numberProjectiles; i++)
		{
			Vector2 perturbedSpeed = Utils.RotatedByRandom(new Vector2(vector.X, vector.Y), (double)MathHelper.ToRadians(12f));
			int pro = Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, perturbedSpeed.X * Utils.NextFloat(Main.rand, 0.75f, 1f), perturbedSpeed.Y * Utils.NextFloat(Main.rand, 0.75f, 1f), ModContent.ProjectileType<TerrariumSaberPro>(), (int)((float)((HitInfo)(ref hit)).SourceDamage * 0.25f), hit.Knockback, ((Entity)player).whoAmI, (float)((Entity)target).whoAmI, 0f, 0f);
			Main.projectile[pro].timeLeft = 90 + Main.rand.Next(-30, 31);
		}
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < dusts.Length; i++)
		{
			int type = dusts[i];
			int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, type, 0f, 0f, 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 9);
		obj.AddTile(412);
		obj.Register();
	}
}
