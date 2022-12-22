using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomCam : MonoBehaviour
{
    //Other Scripts
    [Header("Scripts")]
    public UI_PlayRecord showPanelUI;
    public UI_ShowtapeManager manager;
    public UI_SidePanel sidepanel;



    //Cams
    public CamsGroups[] camList;
    public int camNum = 0;
    public bool camOnToggle = false;

    //Start panel with cams off, but allow toggle
    public bool panHideStart = false;


    //Player Status Storage
    public bool flashStore;
    public bool panelStore;
    public bool playCamToggle;






    // Start is called before the first frame update
    void Start()
    {
        Player player = GameObject.Find("Player").GetComponent<Player>();
        GameObject flashlight = GameObject.Find("Player/Main Camera/Point Light");
        AudioListener audiolisten = GameObject.Find("Player/Main Camera").GetComponent<AudioListener>();
        GameObject playermodel = GameObject.Find("Player/PlayerModel");
    }

                        // Update is called once per frame
    void Update()
    {
        //Check if Player was found on scene load.
        if (player != null)
        {
            //Not Recording Check
            if (!manager.recordMovements)
            {
                //Should Camera be On?
                if (Input.GetKeyDown(keyBinder[camNum].cams[0].keyPress) | Input.GetKeyDown(keyBinder[camNum].cams[1].keyPress))
                {
                    camOnToggle = false;
                    playCamToggle = false;
                }
                else if (Input.GetKeyDown(keyBinder[camNum].cams[2].keyPress)
                {
                    if (playCamToggle = false)
                    {
                        //Store Player Status
                        flashStore = flashlight.activeSelf;
                        panelStore = sidepanel.hidepanels;
                        playCamToggle = true;
                    }
                    camOnToggle = true;
                }
            }
            //Recording check also turns off cams
            else
            {
                camOnToggle = false;
            }

            //Freeze and Hide Player/Panels when on Cams
            flashlight.SetActive(camOnToggle);
            player.enableFlashlight = camOnToggle;
            audiolisten.enabled = camOnToggle;
            playermodel.SetActive(camOnToggle);
            if (camOnToggle = true)
            {
                if (panHideStart = false)
                {
                    sidepanel.hidepanels = true;
                    panHideStart = true;
                }
                player.playerState = Player.PlayerState.frozenAllUnlock;
            }
            else
            {
                player.playerState = Player.PlayerState.normal;
                sidepanel.hidepanels = panelStore;
                panHideStart = false;
            }
        }
    }




    //Repeat. If key code set in menu is pressed, set all cameras to false set new cam to true. Last cam is empty so when last is pressed no cams are active.
    //Add a check for if it's actually playing? If no auto turn all off so player doesn't accidently do it.
    //Make using a cam, freeze the player (Reference menu code), hide player, and hide flashlight. Hide live player. (Can still be toggled on with tabb so you can check timeline)
    //Make into it's own script. Attach this to cam holder object?

    //(Currently just toggles show selector visability. I need to store it like the flashlight and set it once it's back.)

    //Add another player freeze state for cams that doesn't show cursor instead of frozenAllUnlock


    [System.Serializable]
    public class CamsGroups
    {
        public string camGroup;
        public Cams[] cams;
    }

    [System.Serializable]
    public class Cams
    {
        public GameObject camHolder;
        public string camName;
        public KeyCode keyPress;
        public Vector3 Position;
        public Vector3 Rotation;
        public Vector3 Scale;
        public int FOV;
    }
}