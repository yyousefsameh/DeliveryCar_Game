using UnityEngine;

public class Delivery : MonoBehaviour
{
    bool hasPackage;



    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Package") && !hasPackage)
        {
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject);

        }
        if (collision.CompareTag("Customer") && hasPackage)
        {

            GetComponent<ParticleSystem>().Stop();
            hasPackage = false;
            Destroy(collision.gameObject);
        }
    }

}
