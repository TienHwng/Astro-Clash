using UnityEngine;

// Các âm thanh của item. Host phát và gửi cho client để mọi người cùng nghe.
public enum ItemSfx : byte
{
    Missile,
    Heal,
    Shield,
    Laser,
    Clone,
    PickUp,
    BombExplode,
    MissileExplode,
    Shockwave,
    SpreadShot,
    BlackHole
}

public class AudioManager : MonoBehaviour
{
public static AudioManager Instance;

    [Header("--- Audio Source ---")]    public AudioSource sfxSource;   // Dùng phát tiếng thắng, thua (2D)
    public AudioSource musicSource;// Dùng riêng cho nhạc nền (MỚI)

    [Header("--- Audio Clips ---")]
    public AudioClip backgroundMusic; // File nhạc nền ngắn của bạn (MỚI)
    public AudioClip menuMusic; // Nhạc cho màn hình chính và lobby; để trống thì dùng nhạc nền ở âm lượng nhỏ hơn
    public AudioClip fireClip;
    public AudioClip explosionClip;
    public AudioClip victoryClip;
    public AudioClip defeatClip; // File thua cuộc khi hết thời gian round (MỚI)

    [Header("--- Item Clips ---")]
    public AudioClip missileClip;
    public AudioClip healClip;
    public AudioClip shieldClip;
    public AudioClip laserClip;
    public AudioClip cloneClip;
    public AudioClip pickUpClip;
    public AudioClip bombBeepClip; // Tiếng beep lặp suốt thời gian bom tồn tại
    public AudioClip bombExplodeClip;
    public AudioClip missileExplodeClip; // Tiếng nổ của tên lửa (rocket) khi trúng mục tiêu

    [Header("--- 3D SFX (tiếng bắn, tiếng nổ, item) ---")]
    [SerializeField] private int maxVoices = 16; // Số tiếng 3D tối đa phát cùng lúc, tránh ồn ào khi nhiều người chơi
    [SerializeField] private float minDistance = 12f; // Trong khoảng này âm lượng tối đa (tính cả độ lệch Z của camera, thường là -10)
    [SerializeField] private float maxDistance = 45f; // Ngoài khoảng này âm lượng giữ ở mức minVolume
    [SerializeField, Range(0f, 1f)] private float minVolume = 0.15f; // Âm lượng tối thiểu để tiếng ở xa vẫn nghe được

    private AnimationCurve rolloff;
    private AudioSource[] voices;
    private int nextVoice;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CreateVoices();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private float musicVolume = 1f;   // the music source's volume set in the Inspector
    private float sceneMusicFactor = 1f; // softer when the battle track stands in for the menu music

    private void Start()
    {
        if (musicSource != null) musicVolume = musicSource.volume;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        GameSettings.Changed += ApplyVolumes;
        PlayMusicForScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        ApplyVolumes();
    }

    private void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        GameSettings.Changed -= ApplyVolumes;
    }

    // MUSIC and SOUND FX sliders in Settings.
    private void ApplyVolumes()
    {
        if (musicSource != null) musicSource.volume = musicVolume * sceneMusicFactor * GameSettings.MusicVolume;
        if (sfxSource != null) sfxSource.volume = GameSettings.SfxVolume;
        if (voices == null) return;
        foreach (AudioSource voice in voices)
        {
            if (voice != null) voice.volume = GameSettings.SfxVolume;
        }
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (Instance == this) PlayMusicForScene(scene.name);
    }

    // Menu music in the lobby, the battle track in matches. Without a menu track, the battle track plays softer in the menu.
    private void PlayMusicForScene(string sceneName)
    {
        if (musicSource == null) return;
        bool menu = sceneName == SceneName.LobbyScene.ToString();
        AudioClip clip = menu && menuMusic != null ? menuMusic : backgroundMusic;
        sceneMusicFactor = menu && menuMusic == null ? 0.5f : 1f;
        ApplyVolumes();
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        PlayBackgroundMusic(clip);
    }

    // Hàm dùng để phát nhạc nền lặp đi lặp lại
    public void PlayBackgroundMusic(AudioClip clip)
    {
        if (clip != null && musicSource != null)
        {
            musicSource.clip = clip;
            musicSource.loop = true; // Đảm bảo nhạc luôn lặp lại
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // Phát tiếng 3D tại vị trí, càng xa người nghe thì càng nhỏ
    public void PlaySFXAt(AudioClip clip, Vector3 position)
    {
        if (clip == null || voices == null) return;

        AudioSource voice = GetVoice();
        voice.transform.position = position;
        voice.clip = clip;
        voice.Play();
    }

    // Gọi khi súng bắn, truyền vị trí đầu súng
    public void PlayFire(Vector3 position)
    {
        PlaySFXAt(fireClip, position);
    }

    // Gọi khi đạn trúng xe (bị bắn trúng), truyền vị trí xe bị trúng
    public void PlayHit(Vector3 position)
    {
        PlaySFXAt(explosionClip, position);
    }

    // Gọi khi hết thời gian round và xe của mình thắng
    public void PlayVictory()
    {
        PlaySFX(victoryClip);
    }

    // Gọi khi hết thời gian round và xe của mình thua
    public void PlayDefeat()
    {
        PlaySFX(defeatClip);
    }

    // Phát tiếng của item tại vị trí. Host gọi hàm này rồi gửi cho client.
    public void PlayItemSound(ItemSfx sfx, Vector3 position)
    {
        PlaySFXAt(GetItemClip(sfx), position);
    }

    // Tiếng beep lặp suốt thời gian bom tồn tại. Gắn vào object của bom nên tự dừng khi object bị hủy.
    public void StartBombBeep(Transform bomb)
    {
        if (bombBeepClip == null || bomb == null) return;

        AudioSource beep = bomb.gameObject.AddComponent<AudioSource>();
        ConfigureSpatial(beep);
        beep.clip = bombBeepClip;
        beep.volume = GameSettings.SfxVolume;
        beep.loop = true;
        beep.Play();
    }

    private AudioClip GetItemClip(ItemSfx sfx)
    {
        switch (sfx)
        {
            case ItemSfx.Missile: return missileClip;
            case ItemSfx.Heal: return healClip;
            case ItemSfx.Shield: return shieldClip;
            case ItemSfx.Laser: return laserClip;
            case ItemSfx.Clone: return cloneClip;
            case ItemSfx.PickUp: return pickUpClip;
            case ItemSfx.BombExplode: return bombExplodeClip;
            case ItemSfx.MissileExplode: return missileExplodeClip;
            // Các vật phẩm mới tạm dùng lại âm thanh có sẵn.
            case ItemSfx.Shockwave: return bombExplodeClip;
            case ItemSfx.SpreadShot: return fireClip;
            case ItemSfx.BlackHole: return missileExplodeClip;
            default: return null;
        }
    }

    // Tạo sẵn các nguồn âm 3D, mỗi nguồn nằm ở GameObject riêng để đặt được vị trí
    private void CreateVoices()
    {
        // Đường cong giảm âm lượng: đầy đủ trong minDistance, giảm dần đến minVolume ở maxDistance
        rolloff = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(minDistance / maxDistance, 1f),
            new Keyframe(1f, minVolume));

        voices = new AudioSource[maxVoices];
        for (int i = 0; i < maxVoices; i++)
        {
            GameObject voiceObject = new GameObject("SFX Voice " + i);
            voiceObject.transform.SetParent(transform);

            AudioSource voice = voiceObject.AddComponent<AudioSource>();
            ConfigureSpatial(voice);
            voices[i] = voice;
        }
    }

    // Cấu hình nguồn âm 3D: âm lượng giảm theo khoảng cách
    private void ConfigureSpatial(AudioSource source)
    {
        source.playOnAwake = false;
        source.spatialBlend = 1f; // 3D
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Custom;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, rolloff);
    }

    // Lấy một nguồn đang rảnh, nếu tất cả đều bận thì cắt tiếng cũ nhất
    private AudioSource GetVoice()
    {
        for (int i = 0; i < voices.Length; i++)
        {
            int index = (nextVoice + i) % voices.Length;
            if (!voices[index].isPlaying)
            {
                nextVoice = (index + 1) % voices.Length;
                return voices[index];
            }
        }

        AudioSource oldest = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;
        return oldest;
    }
}
