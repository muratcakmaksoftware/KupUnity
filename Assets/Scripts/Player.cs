using StarterAssets;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public HealthBar HealthBar;

    private FirstPersonController fpc;

    private float fallStartY;
    private bool wasGrounded = true;

    [Header("Fall Damage Settings")]
    public float minFallDistance = 2f;   // Bu mesafeden düşükse hasar vermez
    public float damageMultiplier = 15f; // 1 birim düşüş için ne kadar hasar?
    public float health = 100f;

    //Climbing
    private bool climbing = false;
    private float climbSpeed = 0.005f;

    [Header("Ladder Sound")]
    private AudioSource ladderAudioSource;
    private AudioClip ladderClip;
    private bool wasMovingOnLadder = false;

    [Header("Walking Sound")]
    private AudioSource walkAudioSource;
    private AudioClip walkClip;
    private bool wasWalking = false;

    [Header("Hurt Sound")]
    private AudioSource hurtAudioSource;
    private AudioClip hurtClip;
    public bool playHurtSound = true; // Bu status true olduğunda hasar sesi çalar
    private float lastDamageTime = 0f; // Son hasar alınma zamanı
    private float hurtSoundDuration = 1f; // Hasar sesi kaç saniye çalsın
    private bool isPlayingHurtSound = false; // Hasar sesi şu an çalıyor mu?

    [Header("Environment Sound")]
    private AudioSource environmentAudioSource;
    private AudioClip environmentMainClip;
    private AudioClip environment2Clip;
    private bool isDead = false; // Oyuncu öldü mü?

    [Header("Jump Sound")]
    private AudioSource jumpAudioSource;
    private AudioClip jumpClip;
    private int currentJumpIndex = 0; // Hangi sesin sırada olduğunu takip eder
    private bool wasJumping = false; // Önceki frame'de zıplıyor muydu?
    private bool isJumpSoundPlaying = false; // Zıplama sesi şu an çalıyor mu?
    private float jumpSoundInterval = 1f; // Her sesin süresi (1 saniye)
    private int totalJumpSounds = 4; // Toplam kaç farklı zıplama sesi var (ayarlayabilirsin)

    void Start()
    {
        fpc = GetComponent<FirstPersonController>();

        HealthBar.SetMaxHealth(health);
        HealthBar.SetHealth(health);

        // AudioSource component'ini al veya ekle
        ladderAudioSource = GetComponent<AudioSource>();
        if (ladderAudioSource == null)
        {
            ladderAudioSource = gameObject.AddComponent<AudioSource>();
        }

        // İkinci AudioSource'u yürüme sesi için ekle
        walkAudioSource = gameObject.AddComponent<AudioSource>();

        // Üçüncü AudioSource'u hasar sesi için ekle
        hurtAudioSource = gameObject.AddComponent<AudioSource>();

        // Dördüncü AudioSource'u çevre sesi için ekle
        environmentAudioSource = gameObject.AddComponent<AudioSource>();

        // Beşinci AudioSource'u zıplama sesi için ekle
        jumpAudioSource = gameObject.AddComponent<AudioSource>();

        // Ladder ses dosyasını yükle
        ladderClip = Resources.Load<AudioClip>("SoundEffects/ladder");
        if (ladderClip != null)
        {
            ladderAudioSource.clip = ladderClip;
            ladderAudioSource.loop = true; // Ses döngüde çalsın
            ladderAudioSource.volume = 1.0f; // Ses seviyesi maksimum
            ladderAudioSource.pitch = 1.5f; // Ses hızı %50 daha hızlı
        }
        else
        {
            Debug.LogWarning("Ladder sound effect not found at SoundEffects/ladder");
        }

        // Yürüme ses dosyasını yükle
        walkClip = Resources.Load<AudioClip>("SoundEffects/walk");
        if (walkClip != null)
        {
            walkAudioSource.clip = walkClip;
            walkAudioSource.loop = true; // Ses döngüde çalsın
            walkAudioSource.volume = 0.7f; // Ses seviyesi
            walkAudioSource.pitch = 1.0f; // Normal ses hızı
        }
        else
        {
            Debug.LogWarning("Walk sound effect not found at SoundEffects/walk");
        }

        // Hasar ses dosyasını yükle
        hurtClip = Resources.Load<AudioClip>("SoundEffects/hurt");
        if (hurtClip != null)
        {
            hurtAudioSource.clip = hurtClip;
            hurtAudioSource.loop = true; // Döngüde çalsın (sürekli hasar için)
            hurtAudioSource.volume = 0.8f; // Ses seviyesi
            hurtAudioSource.pitch = 1.0f; // Normal ses hızı
        }
        else
        {
            Debug.LogWarning("Hurt sound effect not found at SoundEffects/hurt");
        }

        // Çevre ses dosyalarını yükle
        environmentMainClip = Resources.Load<AudioClip>("SoundEffects/environment-main");
        environment2Clip = Resources.Load<AudioClip>("SoundEffects/environment2");

        if (environmentMainClip != null)
        {
            environmentAudioSource.clip = environmentMainClip;
            environmentAudioSource.loop = true; // Sürekli tekrar et
            environmentAudioSource.volume = 0.35f; // Arka plan için düşük ses
            environmentAudioSource.pitch = 1.0f; // Normal ses hızı
            environmentAudioSource.Play(); // Oyun başladığında çalmaya başla
        }
        else
        {
            Debug.LogWarning("Environment main sound effect not found at SoundEffects/environment-main");
        }

        if (environment2Clip == null)
        {
            Debug.LogWarning("Environment 2 sound effect not found at SoundEffects/environment2");
        }

        // Zıplama ses dosyasını yükle
        jumpClip = Resources.Load<AudioClip>("SoundEffects/jumps");
        if (jumpClip != null)
        {
            jumpAudioSource.clip = jumpClip;
            jumpAudioSource.loop = false; // Tek seferlik çalar
            jumpAudioSource.volume = 0.7f; // Ses seviyesi
            jumpAudioSource.pitch = 1.2f; // Ses hızı %20 daha hızlı

            Debug.Log("Jump sound loaded successfully");
        }
        else
        {
            Debug.LogWarning("Jump sound effect not found at SoundEffects/jumps");
        }
    }

    void Update()
    {
        CheckFallDamage();
        MoveLadder();
        CheckWalkingSound();
        CheckHurtSoundTimer();
        CheckJumpSound();
    }

    private void CheckFallDamage()
    {
        if (fpc == null) return;

        // Düşüş başlıyor
        if (!fpc.Grounded && wasGrounded)
        {
            fallStartY = transform.position.y;
        }

        // Düşüş bitiyor
        if (fpc.Grounded && !wasGrounded)
        {
            float fallDistance = fallStartY - transform.position.y;

            if (fallDistance > minFallDistance)
            {
                float damage = (fallDistance - minFallDistance) * damageMultiplier;
                TakeDamage(damage);
            }
        }

        wasGrounded = fpc.Grounded;
    }

    void TakeDamage(float damage)
    {
        health -= damage;
        if (health < 0)
        {
            health = 0;
        }

        HealthBar.SetHealth(health);

        // Hasar alma sesi çal
        PlayHurtSound();

        // Son hasar zamanını güncelle
        lastDamageTime = Time.time;

        // Can 0 olduğunda çevre sesini değiştir
        if (health <= 0 && !isDead)
        {
            SwitchToDeathEnvironmentSound();
        }
    }

    public void PlayHurtSound()
    {
        if (playHurtSound && hurtClip != null && hurtAudioSource != null)
        {
            // Eğer ses çalmıyorsa başlat
            if (!isPlayingHurtSound)
            {
                hurtAudioSource.Play();
                isPlayingHurtSound = true;
            }

            // Son hasar zamanını güncelle
            lastDamageTime = Time.time;
        }
    }

    private void CheckHurtSoundTimer()
    {
        if (isPlayingHurtSound && hurtAudioSource != null)
        {
            // Son hasardan 1 saniye geçtiyse sesi durdur
            if (Time.time - lastDamageTime >= hurtSoundDuration)
            {
                hurtAudioSource.Stop();
                isPlayingHurtSound = false;
            }
        }
    }

    private void SwitchToDeathEnvironmentSound()
    {
        if (environment2Clip != null && environmentAudioSource != null)
        {
            isDead = true;
            environmentAudioSource.Stop();
            environmentAudioSource.clip = environment2Clip;
            environmentAudioSource.volume = 0.6f; // Ölüm sesi biraz daha yüksek
            environmentAudioSource.loop = true;
            environmentAudioSource.Play();
        }
    }

    // Can yenilenmesi durumunda normal çevre sesine dönmek için public method
    public void RestoreHealth(float amount)
    {
        health += amount;
        if (health > 100f)
        {
            health = 100f;
        }

        HealthBar.SetHealth(health);

        // Eğer öldüyse ve can 0'dan büyükse normal çevre sesine dön
        if (isDead && health > 0)
        {
            RestoreNormalEnvironmentSound();
        }
    }

    private void RestoreNormalEnvironmentSound()
    {
        if (environmentMainClip != null && environmentAudioSource != null)
        {
            isDead = false;
            environmentAudioSource.Stop();
            environmentAudioSource.clip = environmentMainClip;
            environmentAudioSource.volume = 0.5f;
            environmentAudioSource.loop = true;
            environmentAudioSource.Play();
        }
    }

    private void CheckWalkingSound()
    {
        if (fpc == null || walkClip == null || climbing) return;

        // Oyuncu yerde mi ve hareket ediyor mu kontrol et
        bool isWalking = fpc.Grounded &&
                        (Keyboard.current.wKey.isPressed ||
                         Keyboard.current.sKey.isPressed ||
                         Keyboard.current.aKey.isPressed ||
                         Keyboard.current.dKey.isPressed);

        // Yürüme durumu değiştiyse ses kontrolü yap
        if (isWalking && !wasWalking)
        {
            // Yürüme başladı, ses çalmaya başla
            if (!walkAudioSource.isPlaying)
            {
                walkAudioSource.Play();
            }
        }
        else if (!isWalking && wasWalking)
        {
            // Yürüme durdu, sesi durdur
            if (walkAudioSource.isPlaying)
            {
                walkAudioSource.Stop();
            }
        }

        wasWalking = isWalking;
    }

    private void CheckJumpSound()
    {
        if (fpc == null || jumpClip == null || climbing) return;

        // Zıplama tuşuna basıldı mı ve yerdeyken mi kontrol et
        bool isJumpPressed = Keyboard.current.spaceKey.isPressed;
        bool isGrounded = fpc.Grounded;

        // Zıplama anını yakala: yerdeyken space tuşuna basıldıysa ve önceki frame'de basmıyorduysa
        // VE şu anda zıplama sesi çalmıyorsa
        if (isJumpPressed && isGrounded && !wasJumping && !isJumpSoundPlaying)
        {
            PlayNextJumpSound();
        }

        wasJumping = isJumpPressed;
    }

    private void PlayNextJumpSound()
    {
        if (jumpAudioSource != null && jumpClip != null && !isJumpSoundPlaying)
        {
            // Önce index'i artır (0'dan başlayacak, sonra 1,2,3,0,1,2,3...)
            currentJumpIndex = (currentJumpIndex + 1) % totalJumpSounds;

            // Bu index'in başlangıç saniyesini hesapla (1. ses = 1 saniye, 2. ses = 2 saniye, vs.)
            float startTime = (currentJumpIndex + 1) * jumpSoundInterval;

            // Ses dosyasının süresini kontrol et
            if (startTime < jumpClip.length)
            {
                jumpAudioSource.time = startTime;
                jumpAudioSource.Play();
                isJumpSoundPlaying = true;

                StartCoroutine(StopJumpSoundAfterDelay(jumpSoundInterval));
            }
        }
    }

    private System.Collections.IEnumerator StopJumpSoundAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (jumpAudioSource != null && jumpAudioSource.isPlaying)
        {
            jumpAudioSource.Stop();
        }

        isJumpSoundPlaying = false;
    }

    // Rastgele zıplama sesi çalmak için alternatif method
    private void PlayRandomJumpSound()
    {
        if (jumpAudioSource != null && jumpClip != null && !isJumpSoundPlaying)
        {
            // Rastgele bir ses seç (1-5 arası)
            int randomIndex = UnityEngine.Random.Range(0, totalJumpSounds);
            float startTime = (randomIndex + 1) * jumpSoundInterval;

            // Ses dosyasının süresini kontrol et
            if (startTime < jumpClip.length)
            {
                // Ses çalmaya başla
                jumpAudioSource.time = startTime;
                jumpAudioSource.Play();
                isJumpSoundPlaying = true;

                // Ses bitene kadar bekle (1 saniye sonra durdur)
                StartCoroutine(StopJumpSoundAfterDelay(jumpSoundInterval));

                Debug.Log($"Playing random jump sound {randomIndex + 1}/{totalJumpSounds} starting at {startTime}s");
            }
            else
            {
                Debug.LogWarning("Jump sound start time exceeds clip length");
            }
        }
    }

    private void OnTriggerStay(Collider colider)
    {
        if (colider.CompareTag("Ladder") && Keyboard.current.wKey.isPressed)
        {
            StartLadder();
        }
    }

    private void OnTriggerEnter(Collider colider)
    {
        if (colider.CompareTag("Ladder") && Keyboard.current.wKey.isPressed)
        {
            StartLadder();
        }
    }

    private void OnTriggerExit(Collider colider)
    {
        if (colider.CompareTag("Ladder"))
        {
            StopLadder();
        }
    }

    private void MoveLadder()
    {
        if (climbing)
        {
            // Kamera rotasyonunu al (Y ekseni için yatay döndürme)
            float cameraRotationY = fpc._mainCamera.transform.eulerAngles.y;

            // Kamera X rotasyonu (yukarı-aşağı bakma)
            float cameraRotationX = fpc._mainCamera.transform.eulerAngles.x;

            // Unity'de euler angles 0-360 arası döner, -90 ile +90 arasına çevir
            if (cameraRotationX > 180f)
                cameraRotationX -= 360f;

            // Normalize et (-1 ile 1 arasında)
            float verticalDirection = -cameraRotationX / 90f;
            verticalDirection = Mathf.Clamp(verticalDirection, -1f, 1f);

            // Kamera yönüne göre sağ ve ileri vektörlerini hesapla
            Vector3 cameraForward = fpc._mainCamera.transform.forward;
            Vector3 cameraRight = fpc._mainCamera.transform.right;

            // Hareket kontrolü
            bool isMoving = false;

            if (Keyboard.current.wKey.isPressed)
            {
                isMoving = true;
                // Kamera yönüne göre hareket
                float verticalMovement = climbSpeed * verticalDirection;
                Vector3 newPosition = new Vector3(
                    fpc.transform.position.x,
                    fpc.transform.position.y + verticalMovement,
                    fpc.transform.position.z
                );

                // Aşağı hareket ediyorsa zemin kontrolü yap
                if (verticalMovement < 0)
                {
                    fpc.transform.position = newPosition;

                    // Eğer hareket sonrası zemine değiyorsa tırmanmayı durdur
                    if (fpc.Grounded)
                    {
                        StopLadder();
                        return;
                    }
                }
                else
                {
                    fpc.transform.position = newPosition;
                }
            }

            if (Keyboard.current.sKey.isPressed)
            {
                isMoving = true;
                // S tuşu W'nin tersine hareket eder
                float verticalMovement = -climbSpeed * verticalDirection;
                Vector3 newPosition = new Vector3(
                    fpc.transform.position.x,
                    fpc.transform.position.y + verticalMovement,
                    fpc.transform.position.z
                );

                // Aşağı hareket ediyorsa zemin kontrolü yap
                if (verticalMovement < 0)
                {
                    fpc.transform.position = newPosition;

                    // Eğer hareket sonrası zemine değiyorsa tırmanmayı durdur
                    if (fpc.Grounded)
                    {
                        StopLadder();
                        return;
                    }
                }
                else
                {
                    fpc.transform.position = newPosition;
                }
            }

            if (Keyboard.current.aKey.isPressed)
            {
                isMoving = true;
                // Kamera yönüne göre sol hareket (kameranın soluna)
                Vector3 leftMovement = -cameraRight * climbSpeed;
                fpc.transform.position += new Vector3(leftMovement.x, 0, leftMovement.z);
            }

            if (Keyboard.current.dKey.isPressed)
            {
                isMoving = true;
                // Kamera yönüne göre sağ hareket (kameranın sağına)
                Vector3 rightMovement = cameraRight * climbSpeed;
                fpc.transform.position += new Vector3(rightMovement.x, 0, rightMovement.z);
            }

            // Ses kontrolü
            HandleLadderSound(isMoving);

            if (Keyboard.current.spaceKey.isPressed)
            {
                StopLadder();
            }
        }
    }

    private void HandleLadderSound(bool isMoving)
    {
        if (ladderClip == null) return;

        // Hareket durumu değiştiyse ses kontrolü yap
        if (isMoving && !wasMovingOnLadder)
        {
            // Hareket başladı, ses çalmaya başla
            if (!ladderAudioSource.isPlaying)
            {
                ladderAudioSource.Play();
            }
        }
        else if (!isMoving && wasMovingOnLadder)
        {
            // Hareket durdu, sesi durdur
            if (ladderAudioSource.isPlaying)
            {
                ladderAudioSource.Stop();
            }
        }

        wasMovingOnLadder = isMoving;
    }

    private void StartLadder()
    {
        fpc.playerMovementStatus = false;
        climbing = true;

        // Merdivene çıkarken yürüme sesini durdur
        if (walkAudioSource != null && walkAudioSource.isPlaying)
        {
            walkAudioSource.Stop();
        }
        wasWalking = false;
    }

    private void StopLadder()
    {
        climbing = false;
        fpc.playerMovementStatus = true;
        wasMovingOnLadder = false;

        // Merdivenden ayrılırken sesi durdur
        if (ladderAudioSource != null && ladderAudioSource.isPlaying)
        {
            ladderAudioSource.Stop();
        }
    }
}