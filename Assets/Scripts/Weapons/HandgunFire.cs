using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class HandgunFire : MonoBehaviour
{
    [SerializeField] AudioSource gunFire;
    [SerializeField] GameObject handgun;
    [SerializeField] bool canFire = true;
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && canFire == true)
        {
            canFire = false;
            StartCoroutine(FiringGun());
        }
    }

    IEnumerator FiringGun()
    {
        gunFire.Play();
        handgun.GetComponent<Animator>().Play("HandgunFire");
        yield return new WaitForSeconds(0.2f);
        handgun.GetComponent<Animator>().Play("New State");
        canFire = true;
    }
}
