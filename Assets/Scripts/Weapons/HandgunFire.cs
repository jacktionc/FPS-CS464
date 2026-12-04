using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class HandgunFire : MonoBehaviour
{
    [SerializeField] AudioSource gunFire;
    [SerializeField] GameObject handgun;
    [SerializeField] bool canFire = true;
    [SerializeField] private Camera aimCamera;
    void Update()
    {
        bool mousePressed = Mouse.current?.leftButton.wasPressedThisFrame == true;
        bool triggerPressed = Gamepad.current?.rightTrigger.wasPressedThisFrame == true;

        if (canFire && (mousePressed || triggerPressed))
        {
            canFire = false;
            StartCoroutine(FiringGun());
        }
    }

    IEnumerator FiringGun()
    {
        gunFire.Play();
        handgun.GetComponent<Animator>().Play("HandgunFire");

        Ray shotRay = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(shotRay, out RaycastHit hit)){
            ShootableTarget target = hit.collider.GetComponentInParent<ShootableTarget>();
            if (target != null){
                target.Damage(1);
            }
        }
        yield return new WaitForSeconds(0.2f);
        handgun.GetComponent<Animator>().Play("New State");
        canFire = true;
    }
}
