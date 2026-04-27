using UnityEngine;

public class TargetManager : MonoBehaviour
{

    [SerializeField] private GameObject startModel;
    private int modelCount;
    private int indexCurrenmodel;

    void Start()
    {
        modelCount = transform.childCount;
        indexCurrenmodel = startModel.transform.GetSiblingIndex();
    }

    public void ChangeModel (int index)
    {
        transform.GetChild(indexCurrenmodel).gameObject.SetActive(false);
        int NewIndex = indexCurrenmodel + index;
        if (NewIndex < 0)
        {
            NewIndex = modelCount - 1;

        }
        else if (NewIndex > modelCount - 1)
        {
            NewIndex = 0; 
        }

        GameObject newModel = transform.GetChild(NewIndex).gameObject;
        newModel.SetActive(true);
        indexCurrenmodel = newModel.transform.GetSiblingIndex();
    }
}
