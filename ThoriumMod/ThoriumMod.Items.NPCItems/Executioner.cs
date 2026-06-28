using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

public class Executioner : ModItem
{
	public override void SetDefaults()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 46;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override float UseSpeedMultiplier(Player player)
	{
		return 1f + Math.Min(1f, (float)player.GetThoriumPlayer().executeStack / 4f);
	}

	public override void ModifyHitNPC(Player player, NPC target, ref HitModifiers modifiers)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int stack = player.GetThoriumPlayer().executeStack;
		if (stack < 4)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 0.12f * (float)stack;
		}
		else
		{
			target.AddBuff(69, 180, false);
			ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
			sourceDamage2 += 0.5f;
		}
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		int numDusts = Math.Min(4, player.GetThoriumPlayer().executeStack);
		for (int i = 0; i < numDusts; i++)
		{
			int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 90, 0f, 0f, 0, default(Color), 0.75f + (float)i * 0.25f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.executeStack < 4)
		{
			thoriumPlayer.executeStack++;
			thoriumPlayer.executeStackTimer = 120;
		}
		else
		{
			thoriumPlayer.executeStackTimer = 120;
		}
	}
}
