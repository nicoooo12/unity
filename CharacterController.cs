using UnityEngine;

public class character : MonoBehaviour 
{
  private RoundManager roundManager;
  private int direction = 0;
  private Vector2 vectorDeMovimiento = new Vector2(1.0f, 0.0f);

  public enum characterType {Player, Enemy};
  [Header("Type of Character")]
  public characterType currentCharacter;

  [Header("Estadasticas Base")]
  public int health = 3;
  public int attackDamage = 1;

  [HideInInspector] public bool isFighting = false;

  [Header("Velocidad de Movimiento")]
  public float speed = 2f;

  void Start () 
  {
    roundManager = FindFirstObjectByType<RoundManager>();
    if (roundManager == null) 
    {
      Debug.LogError("Error al encontrar roundManager");
    }
    if (currentCharacter == characterType.Player)
    {
      direction = 1;
    }
    else 
    {
      direction = -1;
    }

  }

  void FixedUpdate() 
  {
    if (roundManager == null || !roundManager.isCombatPhase)
    {
      return;
    }

    if (direction != 0)
    {
      transform.Translate(vectorDeMovimiento * direction * speed * Time.deltaTime);
    }
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    character otherCharacter = other.GetComponentInParent<character>();

    if (otherCharacter == null || currentCharacter == otherCharacter.currentCharacter ) 
    {
      return;
    }

    if (!IsEnemy())
    {
      Fight(otherCharacter);
    }

  }

  public bool IsEnemy() {
    if (currentCharacter == characterType.Enemy) 
    {
      return true;
    }
    else 
    {
      return false;
    }
  }

  public void StopMovement() {
    direction = 0;
  }

  public void StartMovement() {
    if (currentCharacter == characterType.Player) 
    {
      direction = 1;
    } 
    else
    {
      direction = -1;
    }
  }

  private void Fight(character target) 
  {
    isFighting = true;
    target.isFighting = true;

    StopMovement();
    target.StopMovement();

    Attack(target);
  }

  private void Attack(character target) {
    if (target != null) 
    {
      target.TakeDamage(attackDamage);
      TakeDamage(target.attackDamage);

      // gana enemigo
      if (target.health > 0 && health <= 0) 
      {
        target.isFighting = false;
        target.StartMovement();
        Die();
      }
      // gana player
      else if (health > 0 && target.health <= 0) 
      {
        target.Die();
        isFighting = false;
        StartMovement();
      } 
      // ambos muren
      else if (target.health <= 0 && health <= 0)
      {
        target.Die();
        Die();
      }
       // siguen vivos los dos.
      else if (target.health > 0 && health > 0)
      {
        Attack(target);
      }
      // control de error
      else 
      {
        Debug.LogError("Algo salio mal en lógica de Attack");
      }

    }
  }

  public void TakeDamage(int damage) 
  {
    health -= damage;
  }

  private void Die()
  {
    Destroy(gameObject);
  }
}