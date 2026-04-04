using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/ModuleLibrary")]
public class ModuleLibrary : ScriptableObject
{
    [SerializeField]
    private GameObject importedModules;

    private Dictionary<string, List<Module>> moduleLibrary = new Dictionary<string, List<Module>>();

    private void Awake()
    {
        ImportModules();
    }

    public void ImportModules()
    {
        for (int i = 1; i < 256; i++)
        {
            moduleLibrary.Add(Convert.ToString(i, 2).PadLeft(8, '0'), new List<Module>());
        }

        foreach (Transform child in importedModules.transform)
        {
            Mesh mesh = child.GetComponent<MeshFilter>().sharedMesh;
            string name = child.name;
            moduleLibrary[name].Add(new Module(name, mesh, 0, false));
            if (!RotationEqualCheck(name))
            {
                moduleLibrary[RotateName(name, 1)].Add(new Module(RotateName(name, 1), mesh, 1, false));
                if (!RotationTwiceEqualCheck(name))
                {
                    moduleLibrary[RotateName(name, 2)].Add(new Module(RotateName(name, 2), mesh, 2, false));
                    moduleLibrary[RotateName(name, 3)].Add(new Module(RotateName(name, 3), mesh, 3, false));
                    if (!FlipRotationEqualCheck(name))
                    {
                        moduleLibrary[FlipName(name)].Add(new Module(FlipName(name), mesh, 0, true));
                        moduleLibrary[RotateName(FlipName(name), 1)].Add(new Module(RotateName(FlipName(name), 1), mesh, 1, true));
                        moduleLibrary[RotateName(FlipName(name), 2)].Add(new Module(RotateName(FlipName(name), 2), mesh, 2, true));
                        moduleLibrary[RotateName(FlipName(name), 3)].Add(new Module(RotateName(FlipName(name), 3), mesh, 3, true));
                    }
                }
            }
        }
    }

    private string RotateName(string name, int count)
    {
        string result = name;
        for (int i = 0; i < count; i++)
        {
            result = result[3] + result.Substring(0, 3) + result[7] + result.Substring(4, 3);
        }

        return result;
    }

    private string FlipName(string name)
    {
        return name[3].ToString() + name[2] + name[1] + name[0] + name[7] + name[6] + name[5] + name[4];
    }

    public bool RotationEqualCheck(string name)
    {
        return name[0] == name[1] && name[1] == name[2] && name[2] == name[3] && name[4] == name[5] && name[5] == name[6] && name[6] == name[7];
    }


    public bool RotationTwiceEqualCheck(string name)
    {
        return name[0] == name[2] && name[1] == name[3] && name[4] == name[6] && name[5] == name[7];
    }

    public bool FlipRotationEqualCheck(string name)
    {
        string symmetry_vertical = name[3].ToString() + name[2] + name[1] + name[0] + name[7] + name[6] + name[5] + name[4];
        string symmetry_horizontal = name[1].ToString() + name[0] + name[3] + name[2] + name[5] + name[4] + name[7] + name[6];
        string symmetry_02 = name[0].ToString() + name[3] + name[2] + name[1] + name[4] + name[7] + name[6] + name[5];
        string symmetry_13 = name[2].ToString() + name[1] + name[0] + name[3] + name[6] + name[5] + name[4] + name[7];
        return name == symmetry_horizontal || name == symmetry_vertical || name == symmetry_02 || name == symmetry_13;
    }

    public List<Module> GetModules(string name)
    {
        return moduleLibrary.GetValueOrDefault(name);
    }
}