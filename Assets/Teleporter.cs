using UnityEngine;

public class Teleporter : MonoBehaviour
{
   [Tooltip("Drugi teleporter z pary: tam trafia gracz.")]
    public Teleporter partner;
    private bool ignorePlayer;       //true, gdy gracz właśnie tu przybył i jeszcze nie wyszedł
    
    // Gdy gracz wejdzie w teleporter: przenosi go do partnera, chyba że właśnie tu przybył
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (ignorePlayer || partner == null) return;
        if (!other.TryGetComponent(out PlayerMotor _)) return;

        partner.ignorePlayer = true;        // partner nie odeśle gracza od razu z powrotem
        
        Rigidbody2D body = other.attachedRigidbody;
        body.position = partner.transform.position;
        body.linearVelocity = Vector2.zero;
    }

    private void OnTriggerExit2D(Collider2D other)      // Gdy gracz wyjdzie z teleportera: od teraz znowu może nim podróżować
    {
        if (other.TryGetComponent(out PlayerMotor _))
        {
            ignorePlayer = false;
        }
    }

}
