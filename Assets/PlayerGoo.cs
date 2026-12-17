using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerGoo : MonoBehaviour
{
        [Tooltip("Prędkość poruszania się wzdłuż przyklejonej powierzchni.")]
    public float crawlSpeed = 3f;
    [Tooltip("Po ilu sekundach bez ruchu gracz sam się odkleja.")]
    public float detachTime = 3f;
    [Tooltip("Prędkość, z jaką gracz odpada od bloku przy odklejeniu.")]
    public float detachPush = 2f;
    [Tooltip("Przez ile sekund po odklejeniu gracz nie przykleja się z powrotem.")]
    public float ignoreAfterDetach = 0.3f;
    private Rigidbody2D body;
    private PlayerHealth health;
    private float normalGravity;   // Gravity Scale gracza, przywracany po odklejeniu
    private Vector2 input;         // ostatni kierunek z WASD
    private Vector2 surfaceNormal; // kierunek od powierzchni bloku do gracza
    private float stillTimer;      // ile sekund gracz stoi w miejscu na bloku
    private float ignoreUntil;     // do kiedy (Time.time) gracz się nie przykleja

    public bool IsStuck { get; private set; } // true, gdy gracz jest przyklejony do boku albo spodu bloku
    
    
    public bool OnTop { get; private set; }     // true, gdy gracz stoi na wierzchu bloku
    
    public bool BlocksJump => IsStuck || OnTop; // true, gdy PlayerMotor nie powinien pozwolić na skok
    
    private void Awake()    // Na starcie pobiera komponenty i zapamiętuje normalną grawitację gracza
    {

        body = GetComponent<Rigidbody2D>();
        health = GetComponent<PlayerHealth>();
        normalGravity = body.gravityScale;
    }

     
    private void OnEnable() // Zapisuje się na zmianę sceny i na śmierć gracza: w obu przypadkach gracz ma się odkleić
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        if (health != null) health.Death += Unstick;
    }
    
    // Wypisuje się z eventów, żeby nie zostawić martwych subskrypcji
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (health != null) health.Death -= Unstick;
    }
    
    // Wywoływana po wczytaniu nowego poziomu: bloki z poprzedniego poziomu już nie istnieją
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Unstick();
        OnTop = false;
    }
    
    private void OnMove(InputValue value)   // Wywoływana przez Player Input przy zmianie WASD: zapamiętuje kierunek
    {
        input = value.Get<Vector2>();
    }
       private void FixedUpdate()    // Co krok fizyki: przyklejonego gracza przesuwa wzdłuż powierzchni i liczy czas bez ruchu

    {
        if (!IsStuck) return;   // Kierunek wzdłuż powierzchni: normalna obrócona o 90 stopni
        
        Vector2 along = new Vector2(-surfaceNormal.y, surfaceNormal.x);
        float move = Vector2.Dot(input, along);
        // Ruch tylko wzdłuż powierzchni i lekkie dociskanie do bloku, żeby kontakt się nie zerwał
        body.linearVelocity = along * move * crawlSpeed - surfaceNormal * 0.5f;
        if (Mathf.Abs(move) < 0.1f)
        {
            stillTimer += Time.fixedDeltaTime;
            if (stillTimer >= detachTime) Detach();
        }
        else
        {
            stillTimer = 0f;
        }
    }
    // Co krok fizyki, gdy gracz dotyka jakiegoś collidera: na Goo Blocku decyduje, czy stoi, czy się przykleja

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.TryGetComponent(out GooBlock _)) return;
        if (collision.contactCount == 0) return;
        Vector2 normal = collision.GetContact(0).normal;
        if (normal.y > 0.5f)   // gracz stoi na wierzchu bloku
        {
            OnTop = true;
            if (IsStuck) Unstick();
            return;
        }
        if (!IsStuck && Time.time >= ignoreUntil)
        {
            Stick(normal);
        }
    }
    // Gdy gracz przestaje dotykać Goo Blocka (np. zszedł za krawędź): przestaje być przyklejony
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.collider.TryGetComponent(out GooBlock _)) return;
        OnTop = false;
        if (IsStuck) Unstick();
    }
    // Przykleja gracza do powierzchni: wyłącza grawitację i zatrzymuje go
    private void Stick(Vector2 normal)
    {
        IsStuck = true;
        surfaceNormal = normal;
        stillTimer = 0f;
        body.gravityScale = 0f;
        body.linearVelocity = Vector2.zero;
    }
    // Kończy przyklejenie: przywraca grawitację
    private void Unstick()
    {
        IsStuck = false;
        body.gravityScale = normalGravity;
    }
    // Odkleja gracza po czasie bez ruchu: przywraca grawitację, odpycha go od bloku i na chwilę  blokuje ponowne przyklejenie
   
    private void Detach()
    {
        Unstick();
        body.linearVelocity = surfaceNormal * detachPush;
        ignoreUntil = Time.time + ignoreAfterDetach;
    }
}

