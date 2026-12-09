using UnityEngine;
using UnityEditor;

// Assets/Editor 폴더에 넣는다. 메뉴 Mart > Make Products를 누르면
// 상품 재질·프리팹, 5~6개짜리 묶음 프리팹, 만두 비 프리팹을 한 번에 만든다.
// 묶음의 기준점은 매대·테이블 윗면이다. 묶음을 놓을 때 Y를 0.5로 둔다.
public static class MakeProducts
{
    const string MatDir = "Assets/Materials/Products";
    const string ProdDir = "Assets/Prefabs/Products";
    const string BundleDir = "Assets/Prefabs/Bundles";

    [MenuItem("Mart/Make Products")]
    static void Make()
    {
        Folder("Assets", "Materials"); Folder("Assets/Materials", "Products");
        Folder("Assets", "Prefabs"); Folder("Assets/Prefabs", "Products"); Folder("Assets/Prefabs", "Bundles");

        // 신선
        GameObject apple = Save(Prim("Apple", PrimitiveType.Sphere, V(0.4f, 0.4f, 0.4f), Mat("Apple", "C8352B")));
        GameObject orange = Save(Prim("Orange", PrimitiveType.Sphere, V(0.4f, 0.4f, 0.4f), Mat("Orange", "E8892B")));
        GameObject cabbage = Save(Prim("Cabbage", PrimitiveType.Sphere, V(0.7f, 0.6f, 0.7f), Mat("Cabbage", "8DBF5A")));
        GameObject watermelon = Save(Prim("Watermelon", PrimitiveType.Sphere, V(0.9f, 0.9f, 0.9f), WatermelonMat()));

        GameObject carrot = new GameObject("Carrot");
        GameObject body = Prim("Body", PrimitiveType.Capsule, V(0.2f, 0.35f, 0.2f), Mat("Carrot", "E07A2E"));
        body.transform.SetParent(carrot.transform, false);
        body.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        GameObject leaf = Prim("Leaf", PrimitiveType.Cube, V(0.08f, 0.25f, 0.08f), Mat("CarrotLeaf", "4E8A3A"));
        leaf.transform.SetParent(carrot.transform, false);
        leaf.transform.localPosition = V(0.4f, 0.05f, 0f);
        leaf.transform.localRotation = Quaternion.Euler(0f, 0f, -60f);
        carrot = Save(carrot);

        // 가공식품
        GameObject snack = Save(Prim("Snack", PrimitiveType.Cube, V(0.18f, 0.7f, 0.5f), Mat("Snack", "FFFFFF", "label_snack")));
        GameObject cola = Save(Prim("Cola", PrimitiveType.Cylinder, V(0.25f, 0.25f, 0.25f), Mat("Cola", "FFFFFF", "label_cola", 0.6f)));
        GameObject ramen = Save(Prim("Ramen", PrimitiveType.Cube, V(0.45f, 0.45f, 0.6f), Mat("Ramen", "FFFFFF", "label_ramen")));

        // 키즈
        GameObject toy = Save(Prim("Toy", PrimitiveType.Cube, V(0.4f, 0.6f, 0.5f), Mat("Toy", "FFFFFF", "label_toy")));
        GameObject ballR = Save(Prim("Ball_Red", PrimitiveType.Sphere, V(0.4f, 0.4f, 0.4f), Mat("Ball_Red", "E04848", null, 0.6f)));
        GameObject ballB = Save(Prim("Ball_Blue", PrimitiveType.Sphere, V(0.4f, 0.4f, 0.4f), Mat("Ball_Blue", "4A7FD9", null, 0.6f)));
        GameObject ballY = Save(Prim("Ball_Yellow", PrimitiveType.Sphere, V(0.4f, 0.4f, 0.4f), Mat("Ball_Yellow", "F2C230", null, 0.6f)));

        // 생활용품
        GameObject detergent = Save(Prim("Detergent", PrimitiveType.Cube, V(0.3f, 0.7f, 0.4f), Mat("Detergent", "FFFFFF", "label_detergent")));
        GameObject tissue = Save(Prim("Tissue", PrimitiveType.Cube, V(0.45f, 0.45f, 0.6f), Mat("Tissue", "FFFFFF", "label_tissue")));
        GameObject soap = Save(Prim("Soap", PrimitiveType.Cube, V(0.25f, 0.15f, 0.35f), Mat("Soap", "FFFFFF", "label_soap")));
        GameObject plate = Save(Prim("Plate", PrimitiveType.Cylinder, V(0.5f, 0.02f, 0.5f), Mat("Plate", "FFFFFF", null, 0.8f)));

        // 냉장
        GameObject milk = Save(Prim("Milk", PrimitiveType.Cube, V(0.3f, 0.6f, 0.3f), Mat("Milk", "FFFFFF", "label_milk")));

        // 만두: 떨어져야 하니 Box Collider + Rigidbody
        GameObject manduGo = Prim("Mandu", PrimitiveType.Sphere, V(0.4f, 0.22f, 0.3f), Mat("Mandu", "F2E3C6", null, 0.1f));
        manduGo.AddComponent<BoxCollider>();
        manduGo.AddComponent<Rigidbody>().mass = 0.3f;
        GameObject mandu = Save(manduGo);

        // 묶음 (마지막 숫자 = ShopItem을 붙일 칸, -1이면 장식만)
        Vector3[] pile7 = {
            V(0.21f, 0.2f, -0.42f), V(0.21f, 0.2f, 0f), V(0.21f, 0.2f, 0.42f),
            V(-0.21f, 0.2f, -0.42f), V(-0.21f, 0.2f, 0f), V(-0.21f, 0.2f, 0.42f),
            V(0f, 0.47f, 0.21f) };
        Bundle("Apple", new[] { apple }, pile7, 0, "사과");
        Bundle("Orange", new[] { orange }, pile7, 0, "오렌지");
        Bundle("Ball", new[] { ballR, ballB, ballY }, pile7, 0, "공");

        Bundle("Cabbage", new[] { cabbage }, new[] {
            V(0.36f, 0.3f, -0.72f), V(0.36f, 0.3f, 0f), V(0.36f, 0.3f, 0.72f),
            V(-0.36f, 0.3f, -0.72f), V(-0.36f, 0.3f, 0f), V(-0.36f, 0.3f, 0.72f) }, 0, "양배추");

        Bundle("Watermelon", new[] { watermelon }, new[] {
            V(0.46f, 0.45f, -0.46f), V(0.46f, 0.45f, 0.46f),
            V(-0.46f, 0.45f, -0.46f), V(-0.46f, 0.45f, 0.46f), V(0f, 1.29f, 0f) }, -1, null);

        Bundle("Carrot", new[] { carrot }, new[] {
            V(0f, 0.1f, -0.44f), V(0f, 0.1f, -0.22f), V(0f, 0.1f, 0f), V(0f, 0.1f, 0.22f), V(0f, 0.1f, 0.44f),
            V(0f, 0.27f, -0.11f), V(0f, 0.27f, 0.11f) }, 0, "당근");

        Bundle("Snack", new[] { snack }, Row(6, 0.55f, 0.35f), 0, "과자");
        Bundle("Detergent", new[] { detergent }, Row(6, 0.45f, 0.35f), 0, "세제");
        Bundle("Toy", new[] { toy }, Row(5, 0.55f, 0.3f), 0, "장난감");

        Vector3[] stack6 = {
            V(0f, 0.225f, -0.975f), V(0f, 0.225f, -0.325f), V(0f, 0.225f, 0.325f), V(0f, 0.225f, 0.975f),
            V(0f, 0.675f, -0.325f), V(0f, 0.675f, 0.325f) };
        Bundle("Ramen", new[] { ramen }, stack6, 0, "라면");
        Bundle("Tissue", new[] { tissue }, stack6, 0, "휴지");

        Bundle("Milk", new[] { milk }, new[] {
            V(0.16f, 0.3f, -0.32f), V(0.16f, 0.3f, 0f), V(0.16f, 0.3f, 0.32f),
            V(-0.16f, 0.3f, -0.32f), V(-0.16f, 0.3f, 0f), V(-0.16f, 0.3f, 0.32f) }, 0, "우유");

        Bundle("Cola", new[] { cola }, new[] {
            V(0.14f, 0.25f, -0.27f), V(0.14f, 0.25f, 0f), V(0.14f, 0.25f, 0.27f),
            V(-0.14f, 0.25f, -0.27f), V(-0.14f, 0.25f, 0f), V(-0.14f, 0.25f, 0.27f) }, 0, "음료");

        Bundle("Soap", new[] { soap }, new[] {
            V(0f, 0.075f, -0.2f), V(0f, 0.225f, -0.2f), V(0f, 0.375f, -0.2f),
            V(0f, 0.075f, 0.2f), V(0f, 0.225f, 0.2f), V(0f, 0.375f, 0.2f) }, 2, "비누");

        Vector3[] plates = new Vector3[8];
        for (int i = 0; i < 4; i++)
        {
            plates[i] = V(0f, 0.02f + i * 0.045f, -0.27f);
            plates[i + 4] = V(0f, 0.02f + i * 0.045f, 0.27f);
        }
        Bundle("Plate", new[] { plate }, plates, 3, "접시");

        // 만두 비: 행사 바닥 중심 기준, 높이가 다른 다섯 줄 × 6개
        Vector3[] rows = { V(0f, 3f, -1.5f), V(0.6f, 3.8f, -0.5f), V(0f, 3.4f, 0.5f), V(0.6f, 4.3f, 1.5f), V(0.3f, 4.6f, 0f) };
        GameObject rain = new GameObject("ManduRain");
        int n = 0;
        foreach (Vector3 r in rows)
        {
            for (int i = 0; i < 6; i++)
            {
                GameObject g = (GameObject)PrefabUtility.InstantiatePrefab(mandu);
                g.transform.SetParent(rain.transform, false);
                g.transform.localPosition = r + V(-3f + i * 1.2f, 0f, 0f);
                g.transform.localRotation = Quaternion.Euler(0f, n * 37f, 0f);
                n++;
            }
        }
        PrefabUtility.SaveAsPrefabAsset(rain, BundleDir + "/ManduRain.prefab");
        Object.DestroyImmediate(rain);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("상품 만들기 끝: " + ProdDir + ", " + BundleDir);
    }

    static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }

    // 매대 길이(z) 방향으로 한 줄
    static Vector3[] Row(int count, float gap, float y)
    {
        Vector3[] p = new Vector3[count];
        for (int i = 0; i < count; i++) p[i] = V(0f, y, (i - (count - 1) / 2f) * gap);
        return p;
    }

    static void Folder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }

    static Texture2D FindTex(string name)
    {
        foreach (string guid in AssetDatabase.FindAssets(name + " t:Texture2D"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(p) == name) return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        }
        Debug.LogWarning("그림을 못 찾음: " + name);
        return null;
    }

    static Material Mat(string name, string hex, string tex = null, float smooth = 0.2f)
    {
        string path = MatDir + "/Mat_" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(m, path);
        }
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        m.color = c;
        if (tex != null) m.mainTexture = FindTex(tex);
        m.SetFloat("_Glossiness", smooth);
        EditorUtility.SetDirty(m);
        return m;
    }

    // 이미 만든 수박 재질이 있으면 그대로 쓴다.
    static Material WatermelonMat()
    {
        foreach (string guid in AssetDatabase.FindAssets("Mat_Watermelon t:Material"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(p) == "Mat_Watermelon") return AssetDatabase.LoadAssetAtPath<Material>(p);
        }
        return Mat("Watermelon", "FFFFFF", "watermelon");
    }

    // 장식용이라 콜라이더는 지운다.
    static GameObject Prim(string name, PrimitiveType type, Vector3 scale, Material m)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = m;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static GameObject Save(GameObject go)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, ProdDir + "/P_" + go.name + ".prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    // 프리팹을 늘어놓아 묶음을 만들고, pick 칸 하나에만 ShopItem을 붙인다.
    static void Bundle(string name, GameObject[] prefabs, Vector3[] pos, int pick, string itemName)
    {
        GameObject root = new GameObject("Bundle_" + name);
        for (int i = 0; i < pos.Length; i++)
        {
            GameObject g = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[i % prefabs.Length]);
            g.transform.SetParent(root.transform, false);
            g.transform.localPosition = pos[i];
            if (i == pick)
            {
                g.name = name + "_Pick";
                g.AddComponent<ShopItem>().itemName = itemName;
            }
        }
        PrefabUtility.SaveAsPrefabAsset(root, BundleDir + "/Bundle_" + name + ".prefab");
        Object.DestroyImmediate(root);
    }
}
