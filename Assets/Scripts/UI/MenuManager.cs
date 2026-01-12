using System;
using System.Collections;
using System.Collections.Generic;
using Character.NPC;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace UI
{
    public class MenuManager : MonoBehaviour
    {

        public GameObject characterMenu;
        // public GameObject inventoryMenu, settingsMenu, statsMenu;
        private GameObject currentMenu;

        private InputAction openMenuAction;

        private bool canToggleMenu = true;
        
        [SerializeField]
        private GameObject menu;
        private const float MENU_TOGGLE_CD = 0.3f;

        public static MenuManager instance { get; private set;}


        public bool isMenuActive()
        {
            return menu.activeInHierarchy || DialogueManager.instance.dialogueMenu.activeInHierarchy;
        }
        
        
        private void Awake()
        {
            if (instance != null)
            {
                Destroy(this);
            }
            else
            {
                instance = this;
                DontDestroyOnLoad(this);
            }
        }
        public void SetMenu(string newMenuString)
        {
            if (currentMenu)
            {
                if (currentMenu.activeInHierarchy)
                {
                    currentMenu.SetActive(false);
                    return;
                }
            }
            MenuOptions newMenu = Enum.Parse<MenuOptions>(newMenuString);
            switch (newMenu)
            {
                case MenuOptions.NONE:
                    break;
                case MenuOptions.CHARACTER:
                    currentMenu = characterMenu;
                    currentMenu.SetActive(true);

                    break;
                // case MenuOptions.INVENTORY:
                //     currentMenu = inventoryMenu;
                //     currentMenu.SetActive(true);
                //
                //     break;
                // case MenuOptions.SETTINGS:
                //     currentMenu = settingsMenu;
                //     currentMenu.SetActive(true);
                //
                //     break;
                // case MenuOptions.STATS:
                //     currentMenu = statsMenu;
                //     currentMenu.SetActive(true);
                //
                //     break;
            }
            
        }

        void Start()
        {
            openMenuAction = InputSystem.actions.FindAction("Menu");
        }

        void Update()
        {
            if (canToggleMenu && openMenuAction.IsPressed())
            {
                bool shouldOpenMenu = !menu.activeInHierarchy;
                menu.SetActive(shouldOpenMenu);
                if (shouldOpenMenu)
                {
                    Time.timeScale = 0;
                }
                else
                {
                    Time.timeScale = 1;
                    Cursor.lockState = CursorLockMode.Locked;

                }
                
                canToggleMenu = false;
                StartCoroutine("enableCanToggleMenu");
            }

            if (isMenuActive())
            {
                Cursor.lockState = CursorLockMode.Confined;
            }
        }

        private IEnumerator enableCanToggleMenu()
        {
            yield return new WaitForSecondsRealtime(MENU_TOGGLE_CD);
            canToggleMenu = true;
        }
        
        
    }
}
