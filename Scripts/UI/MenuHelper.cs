using UnityEngine;
using UnityEngine.EventSystems;

public class MenuHelper : MonoBehaviour
{
    public static MenuHelper Instance{get; private set;}
    [SerializeField] private GameObject firstButton;
    private GameObject lastSelectedButton;
    private ActiveDevice activeDevice;

    void Awake()
    {
        AwakingController();
    }

    void OnEnable()
    {
        MainMenuController.OnFirstButtonChanged += FirstButtonInformation;
        PauseMenuController.OnFirstButtonChanged += FirstButtonInformation;
        UnSuccessfullFinish.OnFirstButtonChanged += FirstButtonInformation;
        FinalResults.OnFirstButtonChanged += FirstButtonInformation;
        InputManager.OnActiveDeviceChanged += SetActiveDevice;

    }
    void OnDisable()
    {
        MainMenuController.OnFirstButtonChanged -= FirstButtonInformation;
        PauseMenuController.OnFirstButtonChanged -= FirstButtonInformation;
        UnSuccessfullFinish.OnFirstButtonChanged -= FirstButtonInformation;
        FinalResults.OnFirstButtonChanged -= FirstButtonInformation;
        InputManager.OnActiveDeviceChanged -= SetActiveDevice;
    }

    void AwakingController()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }   
        Instance = this; 
        DontDestroyOnLoad(gameObject);
    }

    void FirstButtonInformation(GameObject firstButton)
    {
        this.firstButton = firstButton;
        lastSelectedButton = null;
        SetFirstButton();
        SetCursorForMenu();
    }
    void SetActiveDevice(ActiveDevice activeDevice)
    {
        this.activeDevice = activeDevice;
        if(!InputManager.Instance.IsMenuMapActive)
        {
            return;
        }

        if(activeDevice == ActiveDevice.Mouse)
        {
            lastSelectedButton = EventSystem.current.currentSelectedGameObject;
        }

        SetFirstButton();
        SetCursorForMenu();
    }

    public void SetCursorForGameplay() // gameplaye geçmeyi sağlayan unity eventlere
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;    
    }
    public void SetCursorForMenu() // menüye geçmeyi sağlayan unity eventlere
    {
        if(activeDevice == ActiveDevice.Mouse)
        {
            Cursor.visible = true;
        }
        else
        {
            Cursor.visible = false;
        }
        Cursor.lockState = CursorLockMode.None;
    }

    public void SetFirstButton()
    {
        if(activeDevice == ActiveDevice.Gamepad)
        {
            GameObject targetButton = null;

            if(lastSelectedButton != null && lastSelectedButton.activeInHierarchy)
            {
                targetButton = lastSelectedButton;
            }
            else if(firstButton != null && firstButton.activeInHierarchy)
            {
                targetButton = firstButton;
            }

            EventSystem.current.SetSelectedGameObject(targetButton);
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
