using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialText : MonoBehaviour
{
    [SerializeField] private ObjectOptions oo;
    private TMP_Text textMesh;
    private string[] tutorialText = {
        "Welcome to the tutorial! Please follow the steps below to complete the assembly process: \n" +
        "1. Turn off the switch.",
        "2. Untight the tension bolts.",
        "2. Remove the bearing's bolts.",
        "3. Remove the set screw with Allen Wrench.",
        "4. Remove the housing with Gear Puller.",
        "5. Spray the rings with the Loosening Spray",
        "5. Remove the rings with the Angle Grinder.",
        "Once all parts are removed, you will be able to proceed with the replacement." };

    private string[] replacementText =
    {
        "Welcome to the replacement tutorial! Please follow the steps below to complete the assembly process: \n" +
        "1. Replace the housing.",
        "2. Replace the bearing's bolts.",
        "3. Turn on the switch.",
        "Once all parts are replaced, you will have successfully completed the assembly process." };


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textMesh = GetComponent<TMP_Text>();
        StartCoroutine(StartCheck());
    }

    // Update is called once per frame
    IEnumerator StartCheck()
    {
        while (true)
        {
            print(oo.NextStep);
            if(!oo.AllowReplacement) textMesh.text = $"Next Step: {oo.NextStep + 1} \n {tutorialText[oo.NextStep]}";
            else textMesh.text = $"Next Step: {oo.NextStepReplacement + 1} \n {replacementText[oo.NextStepReplacement]}";
            yield return new WaitForSeconds(1.5f);
        }
    }
}
