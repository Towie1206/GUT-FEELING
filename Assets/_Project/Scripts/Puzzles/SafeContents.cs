using System;
using UnityEngine;

public class SafeContents : MonoBehaviour
{
    [SerializeField] private GameObject[] itemsInsideSafe;
    [SerializeField] private SafeKeypadPuzzle safeKeypadPuzzle;

    private void OnEnable()
    {
        safeKeypadPuzzle.OnPuzzleSolved += HandlePuzzleSolved;
    }

    private void OnDisable()
    {
        safeKeypadPuzzle.OnPuzzleSolved -= HandlePuzzleSolved;
    }

    private void HandlePuzzleSolved(IPuzzle puzzle)
    {
        foreach (var item in itemsInsideSafe)
        {
            item.SetActive(true);
        }
    }

    private void Start()
    {
        foreach (var item in itemsInsideSafe)
        {
            item.SetActive(false);
        }
    }
}
