using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class MenuManager : MonoBehaviour
{

    public SerializedDictionary<MENUS, GameObject> menuRepresentationMap;

    private MENUS activeMenu;
    
    public enum MENUS
    {
        NONE, CHARACTER, INVENTORY, SETTINGS, STATS
    }

    public void SetMenu(MENUS newMenu)
    {
        if (activeMenu != MENUS.NONE)
        {
            menuRepresentationMap[activeMenu].SetActive(false);
        }
        activeMenu = newMenu;
        menuRepresentationMap[activeMenu].SetActive(true);
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
