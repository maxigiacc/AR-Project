using UnityEngine;
using TMPro;

public class AssemblyUIManager : MonoBehaviour
{
    public GameObject buttonAgain;
    public GameObject buttonNext;
    public GameObject buttonPrevious;
    public GameObject InfoUI;
    public GameObject buttonStart;

    private AssemblyState currentMobile;

    private TextMeshProUGUI text;
    void Start()
    {
        buttonAgain.SetActive(false);
        buttonNext.SetActive(false);
        buttonPrevious.SetActive(false);
        buttonStart.SetActive(false);
        InfoUI.SetActive(true);
        text = InfoUI.GetComponentInChildren<TextMeshProUGUI>();
        text.text = "Scan the marker";
    }

    public void RegisterMobile(AssemblyState mobile)
    {
        if (currentMobile == mobile)
            return;

        currentMobile = mobile;

        text.text = "Click the button to start the construction";
        buttonStart.SetActive(true);

        mobile.onMobileSelected.AddListener(OnMobileSelected);
        mobile.onMobileDeselected.AddListener(OnMobileDeselected);
        mobile.onAssemblyFinished.AddListener(OnAssemblyFinished);
    }

    void OnAssemblyFinished()
    {
        text.text = "Finished!";
    
        buttonNext.SetActive(false);
        buttonPrevious.SetActive(false);
        buttonAgain.SetActive(true);

        //Invoke(nameof(HideUI), 2f);
    }
    // void HideUI()
    // {
    //     InfoUI.SetActive(false);
    // }


    void OnMobileSelected()
    {
        
    }

    void OnMobileDeselected()
    {
        
    }

    public void OnNextStep()
    {
        currentMobile?.NextStep();
    }

    public void OnRestart()
    {
        text.text = "Click the button for going around steps of construction";
        buttonNext.SetActive(false);
        buttonPrevious.SetActive(true);
        currentMobile?.Again();

    }

    public void onPreviousStep()
    {
        currentMobile?.PreviousStep();
    }

    public void onBegin()
    {
        buttonAgain.SetActive(true);
        buttonNext.SetActive(true);
        buttonPrevious.SetActive(true);
        buttonStart.SetActive(false);
        text.text = "Click the button for going around steps of construction";
        currentMobile?.BeginAssembly();

    }

}


