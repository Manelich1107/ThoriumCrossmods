using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossBuriedChampion;

[LegacyName(new string[] { "ChampionBlade" })]
public class ChampionSwiftBlade : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 54;
		((Entity)((ModItem)this).Item).height = 54;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (modPlayer.itemSwordStrikeCooldown <= 0)
		{
			IEntitySource source_OnHit = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
			Vector2 vector = Main.MouseWorld - ((Entity)player).Center;
			float speed = 15f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			int cooldownTime = CombinedHooks.TotalUseTime((float)((ModItem)this).Item.useTime, player, ((ModItem)this).Item) + CombinedHooks.TotalAnimationTime((float)((ModItem)this).Item.useAnimation, player, ((ModItem)this).Item);
			modPlayer.itemSwordStrikeCooldown = cooldownTime / 2 - 2;
			SoundEngine.PlaySound(ref SoundID.Item19, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			Projectile.NewProjectile(source_OnHit, ((Entity)player).Center, vector, ModContent.ProjectileType<ChampionShock>(), (int)((float)((HitInfo)(ref hit)).SourceDamage * 0.75f), hit.Knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 57, 0f, 0f, 0, default(Color), 1f);
		Main.dust[dust].noGravity = true;
	}
}
