using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.AR;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;

public class AssemblyState : MonoBehaviour
{
    [System.Serializable]
    public class Step
    {
        public List<GameObject> pieces;
    }

    [Header("Pieces for step")]
    public List<Step> steps = new List<Step>();

    [Header("Settings")]
    public bool keepSelectionDuringAssembly = true;
    public UnityEvent onMobileSelected = new UnityEvent();
    public UnityEvent onMobileDeselected = new UnityEvent();
    public UnityEvent onAssemblyFinished = new UnityEvent();
    [Header("Ghost settings")]
    public Material ghostMaterial;
    public float ghostDuration = 0.7f;



    private int currentStep = 0;
    private ARSelectionInteractable interactable;
    private bool isSelected = false;
    private bool isAssembling = false; // Flag per sapere se stiamo assemblando

    void Awake()
    {
        interactable = GetComponent<ARSelectionInteractable>();

        // Eventi selezione AR
        interactable.selectEntered.AddListener(_ => OnSelected());
        interactable.selectExited.AddListener(_ => OnDeselected());

        // Show all furniture
        foreach (var step in steps)
            foreach (var piece in step.pieces)
                if (piece != null)
                    piece.SetActive(true);
    }

    private void OnSelected()
    {
        isSelected = true;
        onMobileSelected.Invoke();
        Debug.Log("Mobile selezionato");
    }
    
    private void OnDeselected()
    {
        if (isAssembling && keepSelectionDuringAssembly)
        {
            Debug.Log("Forzando ri-selezione...");
            
            isSelected = true; // Mantieni lo stato selezionato
            return;
        }

        isSelected = false;
        onMobileDeselected.Invoke();
        Debug.Log("Mobile deselezionato");
    }

    private System.Collections.IEnumerator ReSelectAfterFrame()
    {
        yield return null; // Aspetta un frame
        
        // Mantieni i button visibili
        if (isSelected)
        {
            onMobileSelected.Invoke();
        }
    }

    public void NextStep()
    {
        if (currentStep >= steps.Count)
        {
            Debug.Log("Assemblaggio completato!");
            onAssemblyFinished.Invoke();
            return;
        }

        isAssembling = true;

        foreach (var piece in steps[currentStep].pieces)
        {
            if (piece != null)
            {
                piece.SetActive(true);
                StartCoroutine(GhostAssemble(piece));
            }
        }

        currentStep++;

        if (currentStep >= steps.Count)
        {
            Debug.Log("Ultimo Step completato");
            onAssemblyFinished.Invoke();
        }

        StartCoroutine(EndAssemblyDelay());
    }


    private System.Collections.IEnumerator EndAssemblyDelay()
    {
        yield return new WaitForSeconds(0.5f); // Aspetta mezzo secondo
        isAssembling = false;
    }

    public void Again()
    {
        currentStep = 0;
        isAssembling = true;

        Debug.Log("Ricomincia assemblaggio");

        foreach (var step in steps)
            foreach (var piece in step.pieces)
                if (piece != null)
                    piece.SetActive(false);

        StartCoroutine(EndAssemblyDelay());
    }

    public void PreviousStep()
    {
        if (currentStep <= 0)
        {
            Debug.Log("Sei già all'inizio!");
            return;
        }

        isAssembling = true;
        
        // Torna indietro di un Step
        currentStep--;
        
        Debug.Log($"Torno al Step {currentStep}/{steps.Count}");

        // Disattiva i pieces del Step corrente (quello a cui sei tornato indietro)
        foreach (var piece in steps[currentStep].pieces)
            if (piece != null)
            {
                piece.SetActive(false);
                Debug.Log($"Disattivato: {piece.name}");
            }

        // Fine assemblaggio dopo un breve delay
        StartCoroutine(EndAssemblyDelay());
    }

    public void BeginAssembly()
    {
        currentStep = 0;
        // Disable all pieces for the construction of furniture
        Debug.Log("Sono qui");
        foreach (var step in steps)
            foreach (var piece in step.pieces)
                if (piece != null)
                    piece.SetActive(false);
    }


    private IEnumerator HighlightPiece(GameObject piece)
    {
        var renderer = piece.GetComponentInChildren<Renderer>();
        if (renderer == null) yield break;

        Material mat = renderer.material;

        // Salva emission originale
        Color originalEmission = mat.GetColor("_EmissionColor");

        // Attiva emission
        mat.EnableKeyword("_EMISSION");
        Color orange = new Color(1f, 0.647f, 0f); // Arancione
        mat.SetColor("_EmissionColor", orange * 2f);

        yield return new WaitForSeconds(0.6f);

        // Ripristina
        mat.SetColor("_EmissionColor", originalEmission);
    }

    private IEnumerator ScaleIn(GameObject piece)
    {
        Vector3 target = piece.transform.localScale;
        piece.transform.localScale = Vector3.zero;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 4;
            piece.transform.localScale = Vector3.Lerp(Vector3.zero, target, t);
            yield return null;
        }
    }

    private IEnumerator GhostAssemble(GameObject piece)
    {
        var renderers = piece.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) yield break;

        // Salva materiali originali
        Dictionary<Renderer, Material[]> originalMats = new Dictionary<Renderer, Material[]>();

        foreach (var r in renderers)
        {
            originalMats[r] = r.materials;

            Material[] ghostMats = new Material[r.materials.Length];
            for (int i = 0; i < ghostMats.Length; i++)
                ghostMats[i] = ghostMaterial;

            r.materials = ghostMats;
        }

        // Piccola animazione di ingresso
        Vector3 startOffset = Vector3.up * 0.15f;
        Transform t = piece.transform;
        Vector3 finalPos = t.localPosition;

        t.localPosition += startOffset;
        float t01 = 0;

        while (t01 < 1)
        {
            t01 += Time.deltaTime * 2f;
            t.localPosition = Vector3.Lerp(t.localPosition, finalPos, t01);
            yield return null;
        }

        yield return new WaitForSeconds(ghostDuration);

        // Ripristina materiali originali
        foreach (var kvp in originalMats)
            kvp.Key.materials = kvp.Value;

        // Evidenzia finale
        StartCoroutine(HighlightPiece(piece));
    }


}