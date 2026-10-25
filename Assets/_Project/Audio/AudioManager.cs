using UnityEngine;

public class AudioManager : MonoBehaviour
{
public static AudioManager Instance;

    [Header("--- Audio Source ---")]    public AudioSource sfxSource;   // Dùng phát tiếng thắng, thua (2D)
    public AudioSource musicSource;// Dùng riêng cho nhạc nền (MỚI)

    [Header("--- Audio Clips ---")]
    public AudioClip backgroundMusic; // File nhạc nền ngắn của bạn (MỚI)
    public AudioClip fireClip;
    public AudioClip explosionClip;
    public AudioClip victoryClip;
    public AudioClip defeatClip; // File thua cuộc khi hết thời gian round (MỚI)

    [Header("--- 3D SFX (tiếng bắn, tiếng nổ) ---")]
    [SerializeField] private int maxVoices = 16; // Số tiếng 3D tối đa phát cùng lúc, tránh ồn ào khi nhiều người chơi
    [SerializeField] private float minDistance = 12f; // Trong khoảng này âm lượng tối đa (tính cả độ lệch Z của camera, thường là -10)
    [SerializeField] private float maxDistance = 45f; // Ngoài khoảng này âm lượng giữ ở mức minVolume
    [SerializeField, Range(0f, 1f)] private float minVolume = 0.15f; // Âm lượng tối thiểu để tiếng ở xa vẫn nghe được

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

    private void Start()
    {
        // Tự động phát nhạc nền ngay khi game bắt đầu
        PlayBackgroundMusic(backgroundMusic);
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

    // Tạo sẵn các nguồn âm 3D, mỗi nguồn nằm ở GameObject riêng để đặt được vị trí
    private void CreateVoices()
    {
        // Đường cong giảm âm lượng: đầy đủ trong minDistance, giảm dần đến minVolume ở maxDistance
        AnimationCurve rolloff = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(minDistance / maxDistance, 1f),
            new Keyframe(1f, minVolume));

        voices = new AudioSource[maxVoices];
        for (int i = 0; i < maxVoices; i++)
        {
            GameObject voiceObject = new GameObject("SFX Voice " + i);
            voiceObject.transform.SetParent(transform);

            AudioSource voice = voiceObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.spatialBlend = 1f; // 3D
            voice.dopplerLevel = 0f;
            voice.rolloffMode = AudioRolloffMode.Custom;
            voice.minDistance = minDistance;
            voice.maxDistance = maxDistance;
            voice.SetCustomCurve(AudioSourceCurveType.CustomRolloff, rolloff);
            voices[i] = voice;
        }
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
