
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth => GameData.Current.player.maxHealth;
    public int currentHealth;
    public TMP_Text healthText;
    private PlayerStats Stats => GameData.Current.player;

    private bool invincible = false;
    private SpriteRenderer sprite;

    void Start()
    {
        currentHealth = maxHealth;
        sprite = GetComponent<SpriteRenderer>();

        UpdateHealthText();
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = Language.T("HP:")+" " + currentHealth + "/" + maxHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        if (invincible || currentHealth<=0) return;

        AdventureAudio.Play(SoundEvent.Hit);
        JuiceEffects.Hit(gameObject,true);
        currentHealth -= damage;
        UpdateHealthText();

        Debug.Log("HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            AdventureAudio.Play(SoundEvent.Death);
            AdventureAudio.Play(SoundEvent.Lose);
            invincible=true;
            string scene=SceneManager.GetActiveScene().name;
            if(!JuiceEffects.DeathTransition(gameObject,()=>SceneManager.LoadScene(scene)))SceneManager.LoadScene(scene);
        }
        else
        {
            StartCoroutine(DamageEffect());
        }
    }

    IEnumerator DamageEffect()
    {
        invincible = true;

        for (int i = 0; i < Stats.blinkCount; i++)
        {
            if (sprite != null && (!JuiceEffects.Active || i > 0))
            {
                sprite.enabled = !sprite.enabled;
            }

            yield return new WaitForSeconds(Stats.invincibleTime / Stats.blinkCount);
        }

        if (sprite != null)
        {
            sprite.enabled = true;
        }

        invincible = false;
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth
        );

        UpdateHealthText();
    }
}
