using UnityEngine;

//Parent class for all menu classes. Each menu is a panel GameObject; opening or closing a menu just turns its panel on or off.
//Based on the menu setup in 2DTankGame-SurvivorsLike. When there are several menus that open each other, add static references
//to them here (e.g. public static BiomeSettingsMenu biomeSettingsMenu;) and a MenuManager that fills them in on Awake.
public class MenuParent : MonoBehaviour
{
    public void Activate()
    {
        gameObject.SetActive(true);
    }
    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
