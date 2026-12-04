using UnityEngine;
using System.Collections;

public class ShootableTarget : MonoBehaviour
{
    public int currentHealth = 1;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Material hitMaterial;
    private bool hasBeenHit = false;

    public void Damage(int dmgAmount){
        if (hasBeenHit == true){
            return;
        }
        currentHealth -= dmgAmount;

        if (currentHealth <= 0){
            hasBeenHit = true;
            StartCoroutine(ShowHitAndHide());
        }
    }

    private IEnumerator ShowHitAndHide(){
        targetRenderer.sharedMaterial = hitMaterial;
        yield return new WaitForSeconds(0.02f);
        gameObject.SetActive(false);
    }
}
