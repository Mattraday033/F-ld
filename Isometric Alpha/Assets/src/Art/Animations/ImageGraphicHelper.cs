using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//does the parts of ImageGraphicRenderer's work that Unity only lets a component do. The wrapper adds it to its Image's object.
//The Image calls ModifyMesh whenever it rebuilds its mesh, which is where it's flipped and hidden
[DisallowMultipleComponent]
public class ImageGraphicHelper : MonoBehaviour, IMeshModifier
{
    private Image image;

    //the material copies given to the image, which Image doesn't destroy on its own
    private readonly List<Material> ownMaterials = new List<Material>();

    public static ImageGraphicHelper getHelper(Image image)
    {
        if(!image.TryGetComponent(out ImageGraphicHelper helper))
        {
            helper = image.gameObject.AddComponent<ImageGraphicHelper>();
        }

        helper.image = image;

        return helper;
    }

    #region Mesh
    private bool _FlipX = false;
    public bool flipX
    {
        get { return _FlipX; }
        set { setMeshFlag(ref _FlipX, value); }
    }

    private bool _ForceRenderingOff = false;
    public bool forceRenderingOff
    {
        get { return _ForceRenderingOff; }
        set { setMeshFlag(ref _ForceRenderingOff, value); }
    }

    //true once the sprite is set to null through the wrapper. An Image that was never given a sprite is left to draw as a plain color
    private bool _SpriteCleared = false;
    public bool spriteCleared
    {
        get { return _SpriteCleared; }
        set { setMeshFlag(ref _SpriteCleared, value); }
    }

    private void setMeshFlag(ref bool flag, bool value)
    {
        if(flag == value)
        {
            return;
        }

        flag = value;
        image.SetVerticesDirty();
    }

    public void ModifyMesh(VertexHelper vertices)
    {
        //an Image without a sprite draws a white box, where a SpriteRenderer draws nothing
        if(_ForceRenderingOff || (_SpriteCleared && image.sprite == null))
        {
            vertices.Clear();
            return;
        }

        if(!_FlipX)
        {
            return;
        }

        UIVertex vertex = new UIVertex();

        //the pivot is at the local origin, so this mirrors the image around it the way SpriteRenderer.flipX does
        for(int index = 0; index < vertices.currentVertCount; index++)
        {
            vertices.PopulateUIVertex(ref vertex, index);
            vertex.position.x = -vertex.position.x;
            vertices.SetUIVertex(vertex, index);
        }
    }

    public void ModifyMesh(Mesh mesh)
    {
        //Empty on purpose, the interface still asks for this obsolete version but Image doesn't use it
    }
    #endregion

    //Image.material hands back the shared material, so the image is given its own the first time it's asked for
    public Material getOwnMaterial()
    {
        if(!ownMaterials.Contains(image.material))
        {
            Material instance = new Material(image.material);

            ownMaterials.Add(instance);
            image.material = instance;
        }

        return image.material;
    }

    private void OnDestroy()
    {
        foreach(Material ownMaterial in ownMaterials)
        {
            Destroy(ownMaterial);
        }

        ownMaterials.Clear();
    }
}
