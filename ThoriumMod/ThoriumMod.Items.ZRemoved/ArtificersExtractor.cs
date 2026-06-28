using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ZRemoved;

public class ArtificersExtractor : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<TrueDamage>.Instance;
		((ModItem)this).Item.damage = 20;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = -1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int color = Main.rand.Next(3);
		int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, color switch
		{
			0 => 15, 
			1 => 57, 
			_ => 58, 
		}, 0f, 0f, 75, default(Color), 1f);
		Main.dust[dust].noGravity = true;
	}

	public override void ModifyHitNPC(Player player, NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ref AddableFloat scalingArmorPenetration = ref modifiers.ScalingArmorPenetration;
		scalingArmorPenetration += 1f;
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage += 0.005f * (float)(100 - player.GetThoriumPlayer().statEnchantersEnergy);
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		player.GetThoriumPlayer().statEnchantersEnergy += 10;
		CombatText.NewText(((Entity)player).Hitbox, new Color(165, 250, 255), "+10", false, true);
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 10; k++)
		{
			int color = Main.rand.Next(3) switch
			{
				0 => 15, 
				1 => 57, 
				_ => 58, 
			};
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-65, 66), (float)Main.rand.Next(-65, 66));
			Dust obj = Dust.NewDustDirect(((Entity)target).position + offset, ((Entity)target).width, ((Entity)target).height, color, 0f, 0f, 75, default(Color), 1.15f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}
}
