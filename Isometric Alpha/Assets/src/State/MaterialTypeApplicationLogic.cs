using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate ColorReplaceSchema MaterialTypeApplicationLogic(MaterialType weaponMaterial, 
                                                                MaterialType armorMaterial,
                                                                MaterialType secondaryArmorMaterial,
                                                                ColorReplaceSchema colorSchema);

public static class MaterialTypeApplicationLogicList
{
    public readonly static MaterialTypeApplicationLogic partyMemberMaterialLogic = (weaponMaterial, 
                                                                                armorMaterial,
                                                                                secondaryArmorMaterial,
                                                                                colorSchema) =>
    {
        switch(weaponMaterial)
        {            
            case MaterialType.Leather:
                colorSchema.setColor(SpriteLayer.Weapon_Back, ColorReplacementSlot.B, ColorList.Leather_BeltBrown);
                colorSchema.setColor(SpriteLayer.Weapon_Front, ColorReplacementSlot.B, ColorList.Leather_BeltBrown);
                break;
            case MaterialType.Bronze:
                colorSchema.setColor(SpriteLayer.Weapon_Back, ColorReplacementSlot.B, ColorList.Metal_Bronze);
                colorSchema.setColor(SpriteLayer.Weapon_Front, ColorReplacementSlot.B, ColorList.Metal_Bronze);
                break;
            case MaterialType.Iron:
                colorSchema.setColor(SpriteLayer.Weapon_Back, ColorReplacementSlot.B, ColorList.Metal_Iron);
                colorSchema.setColor(SpriteLayer.Weapon_Front, ColorReplacementSlot.B, ColorList.Metal_Iron);
                break;
        }

        switch(armorMaterial)
        {            
            case MaterialType.Leather:
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.B, ColorList.Leather_BeltBrown);
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.C, ColorList.Leather_BeltBrown);
                break;
            case MaterialType.Bronze:
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.B, ColorList.Metal_Bronze);
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.C, ColorList.Metal_BronzeShadow);
                break;
            case MaterialType.Iron:
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.B, ColorList.Metal_Iron);
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.C, ColorList.Metal_IronShadow);
                break;
        }

        switch(secondaryArmorMaterial)
        {            
            case MaterialType.Leather:
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.M, ColorList.Leather_BeltBrown);
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.Y, ColorList.Leather_BeltBrown);
                break;
            case MaterialType.Bronze:
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.M, ColorList.Metal_Bronze);
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.Y, ColorList.Metal_BronzeShadow);
                break;
            case MaterialType.Iron:
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.M, ColorList.Metal_Iron);
                colorSchema.setColor(SpriteLayer.Body, ColorReplacementSlot.Y, ColorList.Metal_IronShadow);
                break;
        }

        return colorSchema;
    };

    public readonly static MaterialTypeApplicationLogic enemyMaterialLogic = (weaponMaterial, 
                                                                                armorMaterial,
                                                                                secondaryArmorMaterial,
                                                                                colorSchema) =>
    {
        return colorSchema;
    };

}
