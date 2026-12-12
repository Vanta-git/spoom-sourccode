using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Spoom;

public class DoomGame : MonoBehaviour
{
    private const float ArenaW = 1520f;
    private const float ArenaH = 860f;
    private const float MaxHeat = 18f;
    private const float HeatStepSeconds = 10f;
    private const float MaxHeatSeconds = (MaxHeat - 1f) * HeatStepSeconds;
    private const int StartLives = 2;
    private const int LifeSlots = 5;
    private const int ExtraLifeEvery = 5000;
    private const float PlayerSpeed = 430f;

    private const float BombCarrySpeed = 0.94f;
    private const float Accel = 2800f;
    private const float Decel = 3400f;
    private const float DashSpeed = 1560f;
    private const float DashTime = 0.18f;
    private const int MaxDashCharges = 2;
    private const float ChargeRefill = 1.15f;
    private const float SlideSpeed = 960f;
    private const float SlideTime = 0.3f;
    private const float SlideCooldown = 0.7f;
    private const float SandDuration = 0.45f;
    private const float SandTimeScale = 0.22f;
    private const float FireGap = 0.115f;
    private const float BulletSpeed = 1150f;

    private const float ReticleUnits = 54f;
    private const float PlayerRadius = 30f;
    private const float MusicVolume = 0.32f;
    private const float ComboWindow = 3.4f;
    private const int ComboStep = 3;
    private const int MaxComboTier = 4;
    private const float HoverBandInset = 14f;
    private const float HoverBandInsetSmall = 10f;
    private const float BombGap = 0.80f;
    private const float BombBlast = 138f;
    private const float FoeBombBlast = 108f;
    private const float FoeBombGap = 12f;
    private const int MaxPlayerBombs = 3;
    private const int BombUnlockScore = 10000;
    private const int BossEveryScore = 10000;
    private const float BossScale = 1.9f;
    private const float BossBarWidth = 300f;
    private const float BossBarPad = 3f;
    private const float IntroFrameTime = 0.08f;
    private const float IntroHoldTime = 2.2f;
    private static readonly string BombLockShort = "BOMB AT " + FormatScore(BombUnlockScore);
    private static readonly string BombLockLong = "BOMB UNLOCKS AT " + FormatScore(BombUnlockScore);

    private const float BombHandX = -31.35f;
    private const float BombHandY = 11.98f;

    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    private static readonly Color Ink = new Color(0.03f, 0.035f, 0.045f, 1f);
    private static readonly Color Paper = new Color(0.92f, 0.89f, 0.82f, 1f);
    private static readonly Color Faded = new Color(0.50f, 0.51f, 0.54f, 1f);
    private static readonly Color Accent = new Color(0.78f, 0.27f, 0.22f, 1f);
    private static readonly Color Steel = new Color(0.55f, 0.60f, 0.68f, 1f);
    private static readonly Color BombInk = new Color(1f, 0.72f, 0.35f, 1f);

    private static readonly Color FoeRed = new Color(1f, 0.9f, 0.88f, 1f);
    private static readonly Color FoeWarm = new Color(1f, 0.96f, 0.78f, 1f);
    private static readonly Color FoeCool = new Color(0.9f, 0.9f, 1f, 1f);
    private static readonly Color FoeViol = new Color(1f, 0.97f, 1f, 1f);
    private static readonly Color FoeLive = new Color(1f, 0.9f, 0.86f, 1f);

    private enum GameState { Intro, Title, Playing, Dead }
    private enum Weapon { Gun, Bomb }

    private class Actor
    {
        public Image img;
        public RectTransform rt;
        public Vector2 pos;
        public float radius;
        public int hp;
        public int maxHp;
        public int kind;
        public float fire;
        public float state;
        public float timer;
        public float flash;
        public float spawn;
        public float bossAttack;
        public float dashHit;
        public Vector2 charge;
        public Vector2 vel;
        public bool alive;
        public bool boss;
        public float flip;
        public float flipTimer;
    }

    private class Shot
    {
        public Image img;
        public RectTransform rt;
        public Vector2 pos;
        public Vector2 vel;
        public float life;
        public float radius;
        public bool enemy;
        public bool alive;
    }

    private class Fx
    {
        public Image img;
        public RectTransform rt;
        public Vector2 pos;
        public Vector2 vel;
        public float life;
        public float max;
        public float size;
        public float drag;
        public float grow;
        public Color color;
        public bool stepped;
        public bool round;
        public bool alive;
    }

    private class Bomb
    {
        public Image body;
        public Image ring;
        public Image shadow;
        public RectTransform bodyRt;
        public RectTransform ringRt;
        public RectTransform shadowRt;
        public Vector2 pos;
        public Vector2 vel;
        public float fuse;
        public float blast;
        public float wobble;
        public float spark;
        public float age;
        public bool alive;
        public bool friendly;
        public Vector2 from;
        public Vector2 to;
        public float flight;
        public float flightMax;
        public float arc;
        public float bodySize;
    }

    private class HitButton
    {
        public RectTransform root;
        public Image frame;
        public Image fill;
        public Image swipe;
        public PixelLabel label;
        public Vector2 center;
        public Vector2 size;
        public bool over;
        public float hover;
        public float press;
    }

    private Canvas canvas;
    private RectTransform canvasRect;
    private RectTransform fieldRect;
    private RectTransform hudRoot;
    private Image reticle;
    private Image playerImg;
    private Image flashImg;
    private Image bombAimRing;
    private Image weaponIcon;
    private PixelLabel weaponLabel;

    private PixelLabel scoreValue;
    private PixelLabel clockValue;
    private PixelLabel lifeNext;

    private PixelLabel warnLabel;
    private readonly List<Image> lifePips = new List<Image>();
    private readonly List<Image> dashPlates = new List<Image>();

    private Image titleRoot;
    private Image deathRoot;
    private Image pauseRoot;
    private Image bannerRoot;
    private PixelLabel bannerLabel;
    private Image bossBar;
    private Image bossBarFill;
    private PixelLabel deadScore;
    private PixelLabel deadBestTime;
    private PixelLabel deadNewBest;
    private PixelLabel deadPrompt;
    private RectTransform deathContent;
    private float bannerTimer;
    private Color bannerInk = Paper;

    private Sprite guySprite;
    private Sprite guyBombSprite;
    private Sprite guyHudSprite;
    private Sprite guyBombHudSprite;
    private Sprite monsterSprite;
    private Sprite bruteSprite;
    private Sprite bulletSprite;
    private Sprite enemyBulletSprite;
    private Sprite particleSprite;
    private Sprite sparkSprite;
    private Sprite reticleSprite;
    private Sprite bombSprite;
    private Sprite bombSteelSprite;
    private Sprite bombAimSprite;
    private Sprite ringSprite;
    private Sprite blastRingSprite;
    private Sprite bombShadowSprite;
    private Sprite chevronSprite;

    private readonly List<Actor> enemies = new List<Actor>();
    private readonly List<Shot> shots = new List<Shot>();
    private readonly List<Fx> fx = new List<Fx>();
    private readonly List<Fx> fxTop = new List<Fx>();
    private readonly List<Fx> fxRing = new List<Fx>();
    private readonly List<Bomb> bombs = new List<Bomb>();
    private readonly List<HitButton> buttons = new List<HitButton>();

    private GameState state = GameState.Title;
    private Weapon weapon = Weapon.Gun;
    private float weaponFlash;
    private bool scrollLatch;
    private float poseDeg;
    private Vector2 playerPos;
    private Vector2 playerVel;
    private Vector2 aimDir = Vector2.up;
    private Vector2 dashDir;
    private Vector2 slideDir;
    private float fireTimer;
    private float dashTimer;
    private int dashCharges;
    private float chargeTimer;
    private float slideTimer;
    private float slideCd;
    private float dustTimer;
    private float invuln;
    private float recoil;
    private float shake;
    private int lives;
    private int score;
    private int combo;
    private float comboTimer;
    private float lifeFlash;
    private int lifeFlashIndex = -1;
    private bool lifeFlashGained;
    private int nextLife = ExtraLifeEvery;
    private int hudScore = -1;
    private int hudClock = -1;
    private int hudLives = -1;
    private int hudNextLife = -1;
    private int best;
    private int bossTier;
    private int nextBoss;
    private Actor bossActor;
    private float heat;
    private float runTime;
    private float spawnTimer;
    private float bruteIntro = 16f;
    private bool bruteIntroSpawned;
    private bool bombUnlockAnnounced;
    private bool bombUnlocked;
    private float deadTimer;
    private float sandTimer;
    private float ghostTimer;
    private float bombTimer;
    private float foeBombTimer;
    private float nextWarn;
    private float warnActive;
    private int warnSide = 1;

    private AudioSource sfx;
    private AudioSource music;
    private AudioClip clipShoot;
    private AudioClip clipThrow;
    private AudioClip clipHit;
    private AudioClip clipKill;
    private AudioClip clipHurt;
    private AudioClip clipDash;
    private AudioClip clipSlide;
    private AudioClip clipLife;
    private AudioClip clipWarn;
    private AudioClip clipOver;
    private AudioClip clipBomb;
    private AudioClip clipPop;
    private AudioClip clipHover;

    private void Awake()
    {
        Application.targetFrameRate = 60;
#if UNITY_STANDALONE

        if (!Application.isEditor)
        {
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
#endif

        masterVolume = Mathf.Clamp01(PlayerPrefs.GetInt("CrankVolume", 100) / 100f);
        aimSensitivity = Mathf.Clamp(PlayerPrefs.GetInt("CrankSens", 100) / 100f, 0.2f, 1f);
        shakeLevel = Mathf.Clamp01(PlayerPrefs.GetInt("CrankShake", 100) / 100f);

        AudioSettings.SetDSPBufferSize(256, 2);
        BuildCanvas();
        BuildArt();
        BuildAudio();
        BuildField();
        BuildHud();
        BuildTitle();
        BuildDeath();
        BuildSettings();
        BuildPause();
        BuildIntro();
        best = PlayerPrefs.GetInt("CrankBest", 0);
        bombUnlocked = PlayerPrefs.GetInt("CrankBomb", 0) == 1 || best >= BombUnlockScore;
        if (bombUnlocked)
            PlayerPrefs.SetInt("CrankBomb", 1);
        ResetRun();
        hudRoot.gameObject.SetActive(false);
        if (introFrames.Count > 0)
        {
            state = GameState.Intro;
            introRoot.gameObject.SetActive(true);
            titleRoot.gameObject.SetActive(false);
        }
        else
        {
            state = GameState.Title;
            titleRoot.gameObject.SetActive(true);
        }
    }

    private void BuildCanvas()
    {
        GameObject go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(transform, false);
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor = 1f;
        canvasRect = go.GetComponent<RectTransform>();
    }

    private void BuildArt()
    {
        particleSprite = PixelArt.Solid(PixelArt.C32(255, 255, 255));
        sparkSprite = PixelArt.Spark();
        bulletSprite = PixelArt.Tracer();
        enemyBulletSprite = PixelArt.Pip(15, PixelArt.C32(226, 86, 68), PixelArt.C32(10, 10, 12),
            PixelArt.C32(255, 250, 240));
        reticleSprite = PixelArt.Crosshair(39, PixelArt.C32(255, 255, 253), PixelArt.C32(8, 8, 10));
        bombSprite = Resources.Load<Sprite>("Doom/bomb");
        if (bombSprite == null)
            bombSprite = PixelArt.Disc(26, PixelArt.C32(22, 20, 20), PixelArt.C32(210, 78, 58));

        bombSteelSprite = Resources.Load<Sprite>("Doom/bomb_steel");
        if (bombSteelSprite == null)
        {
            Debug.LogWarning("Doom: missing Resources/Doom/bomb_steel, using the black bomb.");
            bombSteelSprite = bombSprite;
        }
        bombAimSprite = PixelArt.Ring(96, PixelArt.C32(255, 255, 255), 1.6f);
        ringSprite = PixelArt.Ring(96, PixelArt.C32(214, 66, 50), 4f);

        blastRingSprite = PixelArt.Ring(96, PixelArt.C32(255, 255, 255), 4f);
        bombShadowSprite = PixelArt.Disc(64, PixelArt.C32(0, 0, 0), PixelArt.C32(0, 0, 0));
        chevronSprite = PixelArt.Chevron(PixelArt.C32(255, 253, 246));

        guySprite = Resources.Load<Sprite>("Doom/hero");
        if (guySprite == null)
            guySprite = PixelArt.Square(32, PixelArt.C32(238, 236, 226), PixelArt.C32(30, 28, 26));

        guyBombSprite = Resources.Load<Sprite>("Doom/hero_bomb");
        if (guyBombSprite == null)
        {
            Debug.LogWarning("Doom: missing Resources/Doom/hero_bomb, using the gun pose.");
            guyBombSprite = guySprite;
        }

        guyHudSprite = CropSprite(guySprite, new Rect(90f, 39f, 93f, 201f));
        guyBombHudSprite = CropSprite(guyBombSprite, new Rect(72f, 81f, 132f, 117f));
        monsterSprite = Resources.Load<Sprite>("Doom/monster");
        if (monsterSprite == null)
            monsterSprite = PixelArt.Square(32, PixelArt.C32(210, 56, 48), PixelArt.C32(40, 10, 10));
        bruteSprite = Resources.Load<Sprite>("Doom/brute");
        if (bruteSprite == null)
            bruteSprite = monsterSprite;
    }

    private void BuildField()
    {
        GameObject fgo = new GameObject("Field", typeof(RectTransform));
        fieldRect = fgo.GetComponent<RectTransform>();
        fieldRect.SetParent(canvasRect, false);
        fieldRect.anchorMin = new Vector2(0.5f, 0.5f);
        fieldRect.anchorMax = new Vector2(0.5f, 0.5f);
        fieldRect.pivot = new Vector2(0.5f, 0.5f);
        fieldRect.sizeDelta = new Vector2(ArenaW, ArenaH);

        GameObject ggo = new GameObject("Ground", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        RawImage ground = ggo.GetComponent<RawImage>();
        ground.rectTransform.SetParent(fieldRect, false);
        PixelUi.Stretch(ground.rectTransform);
        ground.raycastTarget = false;
        Texture2D grass = Resources.Load<Texture2D>("Doom/grass");
        if (grass != null)
        {
            grass.wrapMode = TextureWrapMode.Repeat;
            grass.filterMode = FilterMode.Point;
            ground.texture = grass;

            ground.uvRect = new Rect(0f, 0f, ArenaW / (grass.width * 7f), ArenaH / (grass.height * 7f));
        }
        else
        {
            ground.texture = Texture2D.whiteTexture;
            ground.color = new Color32(96, 158, 62, 255);
        }

        GameObject play = new GameObject("Play", typeof(RectTransform), typeof(RectMask2D));
        RectTransform playRect = play.GetComponent<RectTransform>();
        playRect.SetParent(fieldRect, false);
        PixelUi.Stretch(playRect);

        for (int i = 0; i < 260; i++)
        {
            Image img = PixelUi.NewImage("Fx" + i, playRect, particleSprite, Color.white);
            img.gameObject.SetActive(false);
            Fx f = new Fx();
            f.img = img;
            f.rt = img.rectTransform;
            fx.Add(f);
        }

        for (int i = 0; i < 36; i++)
        {
            Image img = PixelUi.NewImage("Enemy" + i, playRect, monsterSprite, Color.white);
            img.preserveAspect = true;
            img.gameObject.SetActive(false);
            Actor a = new Actor();
            a.img = img;
            a.rt = img.rectTransform;
            enemies.Add(a);
        }

        for (int i = 0; i < 170; i++)
        {
            Image img = PixelUi.NewImage("Shot" + i, playRect, bulletSprite, Color.white);
            img.gameObject.SetActive(false);
            Shot s = new Shot();
            s.img = img;
            s.rt = img.rectTransform;
            shots.Add(s);
        }

        playerImg = PixelUi.NewImage("Player", playRect, guySprite, Color.white);
        playerImg.preserveAspect = true;
        playerImg.rectTransform.sizeDelta = new Vector2(160f, 160f);

        reticle = PixelUi.NewImage("Reticle", fieldRect, reticleSprite, Color.white);
        reticle.rectTransform.sizeDelta = new Vector2(ReticleUnits, ReticleUnits);

        for (int i = 0; i < 14; i++)
        {
            Image shadow = PixelUi.NewImage("BombShadow" + i, playRect, bombShadowSprite,
                new Color(0.05f, 0.07f, 0.05f, 0.38f));
            shadow.rectTransform.sizeDelta = new Vector2(126f, 34f);
            shadow.gameObject.SetActive(false);
            Image ring = PixelUi.NewImage("BombRing" + i, playRect, blastRingSprite, new Color(0.84f, 0.26f, 0.20f, 0f));
            ring.gameObject.SetActive(false);
            Image body = PixelUi.NewImage("Bomb" + i, playRect, bombSprite, Color.white);
            body.preserveAspect = true;
            body.gameObject.SetActive(false);
            Bomb b = new Bomb();
            b.shadow = shadow;
            b.shadowRt = shadow.rectTransform;
            b.ring = ring;
            b.ringRt = ring.rectTransform;
            b.body = body;
            b.bodyRt = body.rectTransform;
            bombs.Add(b);
        }

        for (int i = 0; i < 96; i++)
        {
            Image img = PixelUi.NewImage("TopFx" + i, playRect, particleSprite, Color.white);
            img.gameObject.SetActive(false);
            Fx f = new Fx();
            f.img = img;
            f.rt = img.rectTransform;
            fxTop.Add(f);
        }

        for (int i = 0; i < 40; i++)
        {
            Image img = PixelUi.NewImage("BlastRing" + i, playRect, blastRingSprite, Color.white);
            img.gameObject.SetActive(false);
            Fx f = new Fx();
            f.img = img;
            f.rt = img.rectTransform;
            fxRing.Add(f);
        }

        bombAimRing = PixelUi.NewImage("BombAim", playRect, bombAimSprite, new Color(1f, 0.74f, 0.36f, 0f));
        bombAimRing.rectTransform.sizeDelta = new Vector2(BombBlast * 2f, BombBlast * 2f);
        bombAimRing.gameObject.SetActive(false);

        bossBar = PixelUi.NewImage("BossBar", fieldRect, null, new Color(0.03f, 0.035f, 0.045f, 0.85f));
        bossBar.rectTransform.sizeDelta = new Vector2(BossBarWidth, 16f);
        bossBarFill = PixelUi.NewImage("BossBarFill", bossBar.transform, null, Accent);
        PixelUi.Place(bossBarFill.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(BossBarPad, 0f), new Vector2(BossBarWidth - BossBarPad * 2f, 10f));
        bossBar.gameObject.SetActive(false);

        float hx = ArenaW * 0.5f;
        float hy = ArenaH * 0.5f;
        FrameBand("FrameTop", new Vector2(0f, hy - 2f), new Vector2(ArenaW, 4f), Paper);
        FrameBand("FrameBottom", new Vector2(0f, -hy + 2f), new Vector2(ArenaW, 4f), Paper);
        FrameBand("FrameLeft", new Vector2(-hx + 2f, 0f), new Vector2(4f, ArenaH), Paper);
        FrameBand("FrameRight", new Vector2(hx - 2f, 0f), new Vector2(4f, ArenaH), Paper);

        reticle.rectTransform.SetAsLastSibling();
    }

    private void BuildHud()
    {
        GameObject hgo = new GameObject("Hud", typeof(RectTransform));
        hudRoot = hgo.GetComponent<RectTransform>();
        hudRoot.SetParent(canvasRect, false);
        PixelUi.Stretch(hudRoot);

        PixelLabel scoreCaption = new PixelLabel("ScoreCaption", hudRoot, 2f, Faded);
        PixelUi.Place(scoreCaption.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -20f), Vector2.zero);
        scoreCaption.Set("SCORE");

        scoreValue = new PixelLabel("Score", hudRoot, 5f, Paper);
        scoreValue.maxWidth = 300f;
        PixelUi.Place(scoreValue.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -44f), Vector2.zero);
        scoreValue.Set("0");

        PixelLabel timeCaption = new PixelLabel("TimeCaption", hudRoot, 2f, Faded);
        PixelUi.Place(timeCaption.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), Vector2.zero);
        timeCaption.Set("TIME");

        clockValue = new PixelLabel("Clock", hudRoot, 5f, Paper);
        clockValue.maxWidth = 420f;
        PixelUi.Place(clockValue.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -44f), Vector2.zero);
        clockValue.Set("0:00");

        PixelLabel livesCaption = new PixelLabel("Lives", hudRoot, 2f, Faded);
        PixelUi.Place(livesCaption.rect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-28f, -20f), Vector2.zero);
        livesCaption.Set("LIVES");

        for (int i = 0; i < LifeSlots; i++)
        {
            Image pip = PixelUi.NewImage("Life" + i, hudRoot, null, Paper);
            PixelUi.Place(pip.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-28f - (LifeSlots - 1 - i) * 24f, -48f), new Vector2(20f, 20f));
            lifePips.Add(pip);
        }

        lifeNext = new PixelLabel("LifeNext", hudRoot, 2f, Faded);
        PixelUi.Place(lifeNext.rect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-28f, -74f), Vector2.zero);
        lifeNext.Set("");

        flashImg = PixelUi.NewImage("WarnFlash", canvasRect, null, new Color(0.55f, 0.03f, 0.03f, 0f));
        PixelUi.Stretch(flashImg.rectTransform);
        flashImg.gameObject.SetActive(false);

        warnLabel = new PixelLabel("Warn", canvasRect, 22f, Accent);
        PixelUi.Place(warnLabel.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        warnLabel.Set("");

        for (int i = 0; i < MaxDashCharges; i++)
        {
            Image plate = PixelUi.NewImage("Dash" + i, hudRoot, chevronSprite, Paper);
            PixelUi.Place(plate.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(i == 0 ? -13f : 13f, i == 0 ? 37f : 35f), new Vector2(13f, 11f));
            dashPlates.Add(plate);
        }

        weaponIcon = PixelUi.NewImage("WeaponIcon", hudRoot, guyHudSprite, Color.white);
        weaponIcon.preserveAspect = true;
        PixelUi.Place(weaponIcon.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(24f, 10f), new Vector2(64f, 64f));

        weaponLabel = new PixelLabel("WeaponLabel", hudRoot, 2f, Paper);
        PixelUi.Place(weaponLabel.rect, new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(96f, 44f), Vector2.zero);

        weaponHint = new PixelLabel("WeaponHint", hudRoot, 2f, Accent);
        PixelUi.Place(weaponHint.rect, new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(96f, 22f), Vector2.zero);
        weaponHint.Set(BombLockShort);

        bannerRoot = PixelUi.NewImage("Banner", canvasRect, null, new Color(0f, 0f, 0f, 0f));
        PixelUi.Stretch(bannerRoot.rectTransform);
        bannerLabel = new PixelLabel("BannerText", bannerRoot.transform, 9f, Paper);
        PixelUi.Place(bannerLabel.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 150f), Vector2.zero);
        bannerLabel.Set("GO");
        bannerRoot.gameObject.SetActive(false);
        ApplyWeaponVisuals();
    }

    private void ApplyWeaponVisuals()
    {
        bool bomb = weapon == Weapon.Bomb;
        if (playerImg != null)
            playerImg.sprite = bomb ? guyBombSprite : guySprite;
        if (weaponLabel != null)
        {
            weaponLabel.Set(bomb ? "BOMB" : "SHOOT");
            weaponLabel.SetColor(bomb ? BombInk : Paper);
        }
        if (weaponIcon != null)
        {
            weaponIcon.sprite = bomb ? guyBombHudSprite : guyHudSprite;
            weaponIcon.preserveAspect = true;
            weaponIcon.color = Color.white;
        }
    }

    private void SwitchWeapon()
    {
        if (weapon == Weapon.Gun && !BombUnlocked)
        {
            ShowBanner(BombLockShort, new Color(Accent.r, Accent.g, Accent.b, 0.95f));
            Play(clipPop, 0.35f);
            return;
        }

        weapon = weapon == Weapon.Gun ? Weapon.Bomb : Weapon.Gun;
        weaponFlash = 0.45f;
        ApplyWeaponVisuals();
        Play(clipPop, 0.4f);
    }

    private void FrameBand(string name, Vector2 offset, Vector2 size, Color color)
    {
        Image img = PixelUi.NewImage(name, fieldRect, null, color);
        PixelUi.Place(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), offset, size);
    }

    private void BuildTitle()
    {
        titleRoot = PixelUi.NewImage("Title", canvasRect, null, Color.black);
        PixelUi.Stretch(titleRoot.rectTransform);

        GameObject content = new GameObject("TitleContent", typeof(RectTransform), typeof(CanvasGroup));
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.SetParent(titleRoot.transform, false);
        contentRect.anchorMin = Center;
        contentRect.anchorMax = Center;
        contentRect.pivot = Center;
        contentRect.sizeDelta = new Vector2(1280f, 720f);
        contentRect.anchoredPosition = Vector2.zero;
        titleContent = contentRect;
        titleGroup = content.GetComponent<CanvasGroup>();

        titleBig = new PixelLabel("TitleBig", titleContent, 18f, Paper);
        titleBig.maxWidth = 900f;
        PixelUi.Place(titleBig.rect, Center, Center, new Vector2(0f, 150f), Vector2.zero);
        titleBig.Set("SPOOM");
        titleBig.SetJitter(titleWave);

        Image rule = PixelUi.NewImage("TitleRule", titleContent, PixelArt.Stroke(380, 4),
            new Color(Accent.r, Accent.g, Accent.b, 0.9f));
        PixelUi.Place(rule.rectTransform, Center, Center, new Vector2(0f, 46f), new Vector2(380f, 4f));

        playButton = MakeButton(titleContent, "PlayButton", new Vector2(-210f, -26f), new Vector2(190f, 54f), "PLAY", 3f);
        settingsButton = MakeButton(titleContent, "SettingsButton", new Vector2(0f, -26f), new Vector2(190f, 54f), "SETTINGS", 3f);
        quitButton = MakeButton(titleContent, "QuitButton", new Vector2(210f, -26f), new Vector2(190f, 54f), "QUIT", 3f);

        PixelLabel keys = new PixelLabel("TitleKeys", titleContent, 2f, new Color(Faded.r, Faded.g, Faded.b, 0.9f));
        PixelUi.Place(keys.rect, Center, Center, new Vector2(0f, -108f), Vector2.zero);
        keys.Set("WASD MOVE   CLICK SHOOT   SHIFT DASH   CTRL SLIDE");

        PixelLabel weaponKeys = new PixelLabel("TitleWeaponKeys", titleContent, 2f, new Color(Faded.r, Faded.g, Faded.b, 0.78f));
        PixelUi.Place(weaponKeys.rect, Center, Center, new Vector2(0f, -136f), Vector2.zero);
        weaponKeys.Set("SCROLL SWAP WEAPON   ESC PAUSE");

        titleBest = new PixelLabel("TitleBest", titleContent, 2f, Faded);
        PixelUi.Place(titleBest.rect, Center, Center, new Vector2(0f, -204f), Vector2.zero);
        titleBest.Set("BEST 0");

        titleLock = new PixelLabel("TitleLock", titleContent, 2f,
            new Color(Accent.r, Accent.g, Accent.b, 0.9f));
        PixelUi.Place(titleLock.rect, Center, Center, new Vector2(0f, -236f), Vector2.zero);
        titleLock.Set(BombLockLong);
        titleLock.gameObject.SetActive(false);
    }

    private void BuildIntro()
    {
        introRoot = PixelUi.NewImage("Intro", canvasRect, null, Color.black);
        PixelUi.Stretch(introRoot.rectTransform);

        GameObject content = new GameObject("IntroContent", typeof(RectTransform), typeof(CanvasGroup));
        RectTransform rect = content.GetComponent<RectTransform>();
        rect.SetParent(introRoot.transform, false);
        rect.anchorMin = Center;
        rect.anchorMax = Center;
        rect.pivot = Center;
        rect.sizeDelta = new Vector2(1280f, 720f);
        rect.anchoredPosition = Vector2.zero;
        introGroup = content.GetComponent<CanvasGroup>();

        for (int i = 0; i < 40; i++)
        {
            Sprite frame = Resources.Load<Sprite>("Doom/intro/intro_" + i.ToString("00"));
            if (frame == null)
                break;
            introFrames.Add(frame);
        }
        if (introFrames.Count == 0)
            Debug.LogWarning("Doom: missing Resources/Doom/intro frames, skipping the opening.");

        introLogo = PixelUi.NewImage("IntroLogo", rect,
            introFrames.Count > 0 ? introFrames[0] : null, Color.white);
        introLogo.preserveAspect = true;
        PixelUi.Place(introLogo.rectTransform, Center, Center, new Vector2(0f, 82f), new Vector2(276f, 276f));

        Image rule = PixelUi.NewImage("IntroRule", rect, PixelArt.Stroke(74, 4),
            new Color(Accent.r, Accent.g, Accent.b, 0.9f));
        PixelUi.Place(rule.rectTransform, Center, Center, new Vector2(0f, -94f), new Vector2(74f, 4f));

        PixelLabel credit = new PixelLabel("IntroCredit", rect, 3f, Paper);
        PixelUi.Place(credit.rect, Center, Center, new Vector2(0f, -144f), Vector2.zero);
        credit.Set("MR COFFEE GAMES PRESENTS");

        introGroup.alpha = 0f;
        introRoot.gameObject.SetActive(false);
    }

    private void TickIntro(float dt)
    {
        introTime += dt;
        int frame = Mathf.Clamp((int)(introTime / IntroFrameTime), 0, introFrames.Count - 1);
        if (frame != introFrame)
        {
            introFrame = frame;
            introLogo.sprite = introFrames[frame];
        }

        float end = introFrames.Count * IntroFrameTime + IntroHoldTime;
        introGroup.alpha = Mathf.Min(Mathf.Clamp01(introTime / 0.3f),
            Mathf.Clamp01((end - introTime) / 0.4f));

        if (introTime > 0.4f && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)
            || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
            || Input.GetKeyDown(KeyCode.Escape)))
        {
            CloseIntro();
            return;
        }

        if (introTime >= end)
            CloseIntro();
    }

    private void CloseIntro()
    {
        introRoot.gameObject.SetActive(false);
        titleTime = 0f;
        if (titleGroup != null)
            titleGroup.alpha = 0f;
        state = GameState.Title;
        titleRoot.gameObject.SetActive(true);
    }

    private void TickTitle(float dt)
    {
        titleTime += dt;
        if (titleGroup != null)
            titleGroup.alpha = Mathf.Clamp01(titleTime / 0.22f);

        for (int i = 0; i < titleWave.Length; i++)
            titleWave[i] = Mathf.Sin(Time.time * 2.4f + i * 0.75f) * 7f;
        if (titleBig != null)
            titleBig.SetJitter(titleWave);
    }

    private HitButton MakeButton(Transform parent, string name, Vector2 center, Vector2 size, string text, float scale)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        PixelUi.Place(rt, Center, Center, center, size);

        HitButton b = new HitButton();
        b.center = center;
        b.size = size;
        b.root = rt;
        b.frame = PixelUi.NewImage(name + "Frame", rt, null, Paper);
        PixelUi.Place(b.frame.rectTransform, Center, Center, Vector2.zero, size);
        b.fill = PixelUi.NewImage(name + "Fill", rt, null, Ink);
        PixelUi.Place(b.fill.rectTransform, Center, Center, Vector2.zero, size - new Vector2(6f, 6f));

        b.swipe = PixelUi.NewImage(name + "Swipe", rt, null, Accent);
        PixelUi.Place(b.swipe.rectTransform, Center, Center, Vector2.zero, Vector2.zero);
        b.label = new PixelLabel(name + "Text", rt, scale, Paper);
        PixelUi.Place(b.label.rect, Center, Center, Vector2.zero, Vector2.zero);
        b.label.Set(text);
        buttons.Add(b);
        return b;
    }

    private static bool OverButton(HitButton b, Vector2 p)
    {
        return b != null
            && Mathf.Abs(p.x - b.center.x) <= b.size.x * 0.5f
            && Mathf.Abs(p.y - b.center.y) <= b.size.y * 0.5f;
    }

    private void StyleButton(HitButton b, bool hover)
    {
        if (b == null)
            return;

        if (hover && !b.over)
            Play(clipHover, 0.24f);
        b.over = hover;
    }

    private void KickButton(HitButton b)
    {
        if (b != null)
            b.press = 1f;
    }

    private void AnimateButton(HitButton b, float dt)
    {
        if (b == null)
            return;

        b.hover = Mathf.MoveTowards(b.hover, b.over ? 1f : 0f, dt * 9f);
        if (b.press > 0f)
            b.press = Mathf.MoveTowards(b.press, 0f, dt * 8f);

        float e = b.hover * b.hover * (3f - 2f * b.hover);
        float markW, markH;
        if (b.size.y <= 40f)
        {
            markW = Mathf.Max(0f, b.size.x - HoverBandInsetSmall);
            markH = Mathf.Max(0f, b.size.y - HoverBandInsetSmall);
        }
        else
        {
            markW = Mathf.Max(0f, b.size.x - HoverBandInset);
            markH = Mathf.Min(b.size.y - HoverBandInset, b.label.rect.sizeDelta.y + 12f);
        }
        b.swipe.rectTransform.sizeDelta = new Vector2(markW * e, markH * e);

        if (b.root != null)
        {
            float pressScale = 1f - 0.035f * b.press;
            b.root.localScale = new Vector3(pressScale, pressScale, 1f);
        }
    }

    private void AnimateButtons(float dt)
    {
        for (int i = 0; i < buttons.Count; i++)
            AnimateButton(buttons[i], dt);
    }

    private static Vector2 ContentMouse(Transform content)
    {
        RectTransform rt = content as RectTransform;
        Vector2 local;
        if (rt != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, Input.mousePosition, null, out local))
            return local;
        return Vector2.zero;
    }

    private void BuildSettings()
    {
        settingsRoot = PixelUi.NewImage("Settings", canvasRect, null, new Color(0.012f, 0.015f, 0.018f, 0.97f));
        PixelUi.Stretch(settingsRoot.rectTransform);

        GameObject content = new GameObject("SettingsContent", typeof(RectTransform));
        settingsContent = content.GetComponent<RectTransform>();
        settingsContent.SetParent(settingsRoot.transform, false);
        settingsContent.anchorMin = Center;
        settingsContent.anchorMax = Center;
        settingsContent.pivot = Center;
        settingsContent.sizeDelta = new Vector2(1280f, 720f);
        settingsContent.anchoredPosition = Vector2.zero;

        PixelLabel header = new PixelLabel("SettingsHeader", settingsContent, 8f, Paper);
        PixelUi.Place(header.rect, Center, Center, new Vector2(0f, 250f), Vector2.zero);
        header.Set("SETTINGS");

        Image rule = PixelUi.NewImage("SettingsRule", settingsContent, PixelArt.Stroke(320, 4),
            new Color(Accent.r, Accent.g, Accent.b, 0.9f));
        PixelUi.Place(rule.rectTransform, Center, Center, new Vector2(0f, 182f), new Vector2(320f, 4f));

        volumeValue = MakeSettingRow("VOLUME", 96f, ref volumeDown, ref volumeUp);
        sensValue = MakeSettingRow("MOUSE SENSITIVITY", 18f, ref sensDown, ref sensUp);
        shakeValue = MakeSettingRow("SCREEN SHAKE", -60f, ref shakeDown, ref shakeUp);

        backButton = MakeButton(settingsContent, "SettingsBack", new Vector2(0f, -164f), new Vector2(200f, 50f), "BACK", 3f);

        PixelLabel hint = new PixelLabel("SettingsHint", settingsContent, 2f, Faded);
        PixelUi.Place(hint.rect, Center, Center, new Vector2(0f, -222f), Vector2.zero);
        hint.Set("CLICK - OR +   ESC TO BACK");

        PixelLabel note = new PixelLabel("SettingsNote", settingsContent, 2f,
            new Color(Faded.r, Faded.g, Faded.b, 0.8f));
        PixelUi.Place(note.rect, Center, Center, new Vector2(0f, -252f), Vector2.zero);
        note.Set("MOUSE 100% IS INSTANT AIM");

        settingsRoot.gameObject.SetActive(false);
        RefreshSettings();
    }

    private PixelLabel MakeSettingRow(string name, float y, ref HitButton minus, ref HitButton plus)
    {
        PixelLabel caption = new PixelLabel(name + "Caption", settingsContent, 2f, Faded);
        PixelUi.Place(caption.rect, Center, new Vector2(0f, 0.5f), new Vector2(-330f, y), Vector2.zero);
        caption.Set(name);

        minus = MakeButton(settingsContent, name + "Minus", new Vector2(30f, y), new Vector2(36f, 36f), "-", 3f);
        plus = MakeButton(settingsContent, name + "Plus", new Vector2(250f, y), new Vector2(36f, 36f), "+", 3f);

        PixelLabel value = new PixelLabel(name + "Value", settingsContent, 3f, Paper);
        PixelUi.Place(value.rect, Center, Center, new Vector2(140f, y), Vector2.zero);
        value.Set("100%");
        return value;
    }

    private void TickSettings()
    {
        Vector2 p = ContentMouse(settingsContent);
        StyleButton(backButton, OverButton(backButton, p));
        StyleButton(volumeDown, OverButton(volumeDown, p));
        StyleButton(volumeUp, OverButton(volumeUp, p));
        StyleButton(sensDown, OverButton(sensDown, p));
        StyleButton(sensUp, OverButton(sensUp, p));
        StyleButton(shakeDown, OverButton(shakeDown, p));
        StyleButton(shakeUp, OverButton(shakeUp, p));

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseSettings();
            return;
        }
        if (!Input.GetMouseButtonDown(0))
            return;

        if (OverButton(backButton, p)) { CloseSettings(); return; }
        if (OverButton(volumeDown, p)) { KickButton(volumeDown); ChangeOption(0, -10); }
        else if (OverButton(volumeUp, p)) { KickButton(volumeUp); ChangeOption(0, 10); }
        else if (OverButton(sensDown, p)) { KickButton(sensDown); ChangeOption(1, -10); }
        else if (OverButton(sensUp, p)) { KickButton(sensUp); ChangeOption(1, 10); }
        else if (OverButton(shakeDown, p)) { KickButton(shakeDown); ChangeOption(2, -10); }
        else if (OverButton(shakeUp, p)) { KickButton(shakeUp); ChangeOption(2, 10); }
    }

    private void ChangeOption(int row, int step)
    {
        if (row == 0)
            masterVolume = Mathf.Clamp01(masterVolume + step / 100f);
        else if (row == 1)
            aimSensitivity = Mathf.Clamp(aimSensitivity + step / 100f, 0.2f, 1f);
        else
            shakeLevel = Mathf.Clamp01(shakeLevel + step / 100f);

        ApplyAudioVolume();
        RefreshSettings();
        SaveSettings();
        Play(clipPop, 0.32f);
    }

    private void RefreshSettings()
    {
        if (volumeValue != null)
            volumeValue.Set(Mathf.RoundToInt(masterVolume * 100f) + "%");
        if (sensValue != null)
            sensValue.Set(Mathf.RoundToInt(aimSensitivity * 100f) + "%");
        if (shakeValue != null)
            shakeValue.Set(Mathf.RoundToInt(shakeLevel * 100f) + "%");
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetInt("CrankVolume", Mathf.RoundToInt(masterVolume * 100f));
        PlayerPrefs.SetInt("CrankSens", Mathf.RoundToInt(aimSensitivity * 100f));
        PlayerPrefs.SetInt("CrankShake", Mathf.RoundToInt(shakeLevel * 100f));
        PlayerPrefs.Save();
    }

    private void ApplyAudioVolume()
    {
        if (music != null)
            music.volume = (paused ? 0.12f : MusicVolume) * masterVolume;
        if (sfx != null)
            sfx.volume = 0.5f * masterVolume;
    }

    private void OpenSettings()
    {
        settingsOpen = true;
        RestSettingsButtons();
        settingsRoot.gameObject.SetActive(true);
        RefreshSettings();
        StyleButton(playButton, false);
        StyleButton(settingsButton, false);
        Play(clipPop, 0.4f);
    }

    private void CloseSettings()
    {
        settingsOpen = false;
        RestSettingsButtons();
        settingsRoot.gameObject.SetActive(false);
        SaveSettings();
        Play(clipPop, 0.32f);
    }

    private void RestSettingsButtons()
    {
        RestButton(backButton);
        RestButton(volumeDown);
        RestButton(volumeUp);
        RestButton(sensDown);
        RestButton(sensUp);
        RestButton(shakeDown);
        RestButton(shakeUp);
    }

    private static void RestButton(HitButton b)
    {
        if (b == null)
            return;
        b.over = false;
        b.hover = 0f;
        b.press = 0f;
    }

    private PixelLabel titleBest;
    private PixelLabel titleLock;
    private PixelLabel titleBig;
    private CanvasGroup titleGroup;
    private RectTransform titleContent;
    private float titleTime;
    private readonly float[] titleWave = new float[5];

    private Image introRoot;
    private Image introLogo;
    private CanvasGroup introGroup;
    private readonly List<Sprite> introFrames = new List<Sprite>();
    private float introTime;
    private int introFrame = -1;

    private Image settingsRoot;
    private RectTransform settingsContent;
    private bool settingsOpen;
    private HitButton playButton;
    private HitButton settingsButton;
    private HitButton quitButton;
    private HitButton backButton;
    private HitButton volumeDown, volumeUp, sensDown, sensUp, shakeDown, shakeUp;
    private PixelLabel volumeValue, sensValue, shakeValue;
    private PixelLabel weaponHint;

    private float masterVolume = 1f;
    private float aimSensitivity = 1f;
    private float shakeLevel = 1f;
    private Vector2 aimPoint;
    private bool hudBombUnlocked;
    private bool paused;
    private PixelLabel pausePrompt;

    private void BuildDeath()
    {
        deathRoot = PixelUi.NewImage("Death", canvasRect, null, Color.black);
        PixelUi.Stretch(deathRoot.rectTransform);

        GameObject content = new GameObject("DeathContent", typeof(RectTransform));
        deathContent = content.GetComponent<RectTransform>();
        deathContent.SetParent(deathRoot.transform, false);
        deathContent.anchorMin = Center;
        deathContent.anchorMax = Center;
        deathContent.pivot = Center;
        deathContent.sizeDelta = new Vector2(1280f, 720f);
        deathContent.anchoredPosition = Vector2.zero;

        PixelLabel header = new PixelLabel("DeadHeader", deathContent, 6f, Accent);
        PixelUi.Place(header.rect, Center, Center, new Vector2(0f, 190f), Vector2.zero);
        header.Set("GAME OVER");

        Image rule = PixelUi.NewImage("DeadRule", deathContent, PixelArt.Stroke(300, 4),
            new Color(Accent.r, Accent.g, Accent.b, 0.85f));
        PixelUi.Place(rule.rectTransform, Center, Center, new Vector2(0f, 128f), new Vector2(300f, 4f));

        PixelLabel scoreCaption = new PixelLabel("DeadScoreCaption", deathContent, 2f, Faded);
        PixelUi.Place(scoreCaption.rect, Center, Center, new Vector2(0f, 82f), Vector2.zero);
        scoreCaption.Set("SCORE");

        deadScore = new PixelLabel("DeadScore", deathContent, 16f, Paper);
        deadScore.maxWidth = 1000f;
        PixelUi.Place(deadScore.rect, Center, Center, new Vector2(0f, -12f), Vector2.zero);
        deadScore.Set("0");

        deadBestTime = new PixelLabel("DeadBestTime", deathContent, 2f, Faded);
        PixelUi.Place(deadBestTime.rect, Center, Center, new Vector2(0f, -112f), Vector2.zero);
        deadBestTime.Set("BEST 0   TIME 0:00");

        deadNewBest = new PixelLabel("DeadNewBest", deathContent, 2f, Accent);
        PixelUi.Place(deadNewBest.rect, Center, Center, new Vector2(0f, -156f), Vector2.zero);
        deadNewBest.Set("NEW BEST");

        deadPrompt = new PixelLabel("DeadPrompt", deathContent, 3f, new Color(Paper.r, Paper.g, Paper.b, 0.86f));
        PixelUi.Place(deadPrompt.rect, Center, Center, new Vector2(0f, -248f), Vector2.zero);
        deadPrompt.Set("CLICK TO RETURN");

        deathRoot.gameObject.SetActive(false);
        deadNewBest.gameObject.SetActive(false);
    }

    private void BuildPause()
    {
        pauseRoot = PixelUi.NewImage("Pause", canvasRect, null, new Color(0.02f, 0.025f, 0.03f, 0.86f));
        PixelUi.Stretch(pauseRoot.rectTransform);

        PixelLabel word = new PixelLabel("PauseWord", pauseRoot.transform, 7f, Paper);
        PixelUi.Place(word.rect, Center, Center, new Vector2(0f, 40f), Vector2.zero);
        word.Set("PAUSED");

        Image underline = PixelUi.NewImage("PauseUnderline", pauseRoot.transform, PixelArt.Stroke(300, 6),
            new Color(Accent.r, Accent.g, Accent.b, 0.8f));
        PixelUi.Place(underline.rectTransform, Center, Center, new Vector2(0f, 0f), new Vector2(300f, 6f));

        pausePrompt = new PixelLabel("PausePrompt", pauseRoot.transform, 3f, Faded);
        PixelUi.Place(pausePrompt.rect, Center, Center, new Vector2(0f, -60f), Vector2.zero);
        pausePrompt.Set("ESC TO RESUME");

        pauseRoot.gameObject.SetActive(false);
    }

    private void SetPaused(bool value)
    {
        if (state != GameState.Playing || paused == value)
            return;

        paused = value;
        pauseRoot.gameObject.SetActive(paused);
        ApplyAudioVolume();
        reticle.gameObject.SetActive(!paused);
        if (bombAimRing != null)
            bombAimRing.gameObject.SetActive(!paused && weapon == Weapon.Bomb);
        if (paused)
            shake = 0f;
    }

    private void BuildAudio()
    {
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.spatialBlend = 0f;
        sfx.volume = 0.5f * masterVolume;

        clipShoot = TrimSilence(Resources.Load<AudioClip>("Sfx/shoot"));
        if (clipShoot == null)
            clipShoot = MakeClip("shoot", 0.12f, t =>
            {
                float env = Mathf.Exp(-t * 38f);
                float noise = UnityEngine.Random.value * 2f - 1f;
                return (noise * 0.8f + Mathf.Sin(t * 2f * Mathf.PI * 320f) * 0.5f) * env * 0.8f;
            });

        clipThrow = MakeClip("throw", 0.2f, t =>
        {
            float env = Mathf.Exp(-t * 12f) * Mathf.Clamp01(t * 26f);
            float noise = UnityEngine.Random.value * 2f - 1f;
            float sweep = Mathf.Sin(t * 2f * Mathf.PI * (620f - 1200f * t)) * 0.3f;
            return (noise * 0.5f + sweep) * env * 0.75f;
        });

        clipHit = MakeClip("hit", 0.1f, t =>
        {
            float env = Mathf.Exp(-t * 40f);
            return (Mathf.Sin(t * 2f * Mathf.PI * 620f) * 0.5f + (UnityEngine.Random.value * 2f - 1f) * 0.4f) * env;
        });

        clipKill = MakeClip("kill", 0.26f, t =>
        {
            float phase = 2f * Mathf.PI * (200f - 120f * t);
            float noise = UnityEngine.Random.value * 2f - 1f;
            return (Square(phase) * 0.45f + noise * 0.5f) * Mathf.Exp(-t * 11f);
        });

        clipBomb = TrimSilence(Resources.Load<AudioClip>("Sfx/explode"));
        if (clipBomb == null)
            clipBomb = clipKill;

        clipPop = TrimSilence(Resources.Load<AudioClip>("Sfx/pop"));
        if (clipPop == null)
            clipPop = clipHit;

        clipHover = MakeClip("hover", 0.05f, t =>
        {
            float env = Mathf.Exp(-t * 55f) * Mathf.Clamp01(t * 240f);
            float tone = Mathf.Sin(t * 2f * Mathf.PI * 1240f) * 0.45f
                + Mathf.Sin(t * 2f * Mathf.PI * 1860f) * 0.18f;
            return tone * env;
        });

        clipHurt = MakeClip("hurt", 0.45f, t =>
        {
            float phase = 2f * Mathf.PI * (150f - 90f * t);
            float noise = UnityEngine.Random.value * 2f - 1f;
            return (Mathf.Sin(phase) * 0.7f + noise * 0.4f) * Mathf.Exp(-t * 7f);
        });

        clipDash = TrimSilence(Resources.Load<AudioClip>("Sfx/dash"));
        if (clipDash == null)
            clipDash = MakeClip("dash", 0.24f, t =>
            {
                float noise = UnityEngine.Random.value * 2f - 1f;
                float sweep = Mathf.Sin(t * 2f * Mathf.PI * (260f + 820f * t));
                return (noise * 0.5f + sweep * 0.35f) * Mathf.Exp(-t * 8f);
            });

        clipSlide = MakeClip("slide", 0.34f, t =>
        {
            float noise = UnityEngine.Random.value * 2f - 1f;
            float grit = Mathf.Sin(t * 2f * Mathf.PI * 120f) * 0.3f;
            return (noise * 0.55f + grit) * Mathf.Exp(-t * 5f) * Mathf.Clamp01(t * 10f);
        });

        clipLife = MakeClip("life", 0.7f, t =>
        {
            float f = t < 0.14f ? 523f : t < 0.28f ? 659f : t < 0.44f ? 784f : 1046f;
            return Square(t * 2f * Mathf.PI * f) * 0.3f * Mathf.Exp(-t * 3.4f);
        });

        clipWarn = MakeClip("warn", 0.55f, t =>
        {
            float f = 760f - 360f * t;
            float wobble = Square(t * 2f * Mathf.PI * 9f);
            return Square(t * 2f * Mathf.PI * f) * 0.24f * (0.6f + 0.4f * wobble) * Mathf.Exp(-t * 2.2f);
        });

        clipOver = MakeClip("over", 1.1f, t =>
        {
            float phase = 2f * Mathf.PI * (180f * t - 60f * t * t);
            float noise = UnityEngine.Random.value * 2f - 1f;
            return (Mathf.Sin(phase) * 0.5f + Mathf.Sin(phase * 0.5f) * 0.3f + noise * 0.15f) * Mathf.Exp(-t * 2.4f);
        });

        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.spatialBlend = 0f;
        music.clip = Resources.Load<AudioClip>("Music/battle");
        if (music.clip == null)
            music.clip = BuildMusicClip();
        music.Play();
        ApplyAudioVolume();
    }

    private AudioClip BuildMusicClip()
    {
        const int rate = 22050;
        const float bpm = 152f;
        float beat = 60f / bpm;
        int bars = 8;
        int total = Mathf.RoundToInt(bars * 4f * beat * rate);
        float[] buf = new float[total];

        int[] roots = { 45, 41, 48, 43, 45, 41, 43, 44 };
        int[] arp = { 12, 19, 24, 19, 16, 19, 12, 15 };

        for (int b = 0; b < bars; b++)
        {
            float t0 = b * 4f * beat;
            int root = roots[b];

            for (int e = 0; e < 8; e++)
            {
                float st = t0 + e * beat * 0.5f;
                int semi = root - 12 + (e % 2 == 1 ? 12 : 0);
                AddTone(buf, rate, st, beat * 0.45f, NoteFreq(semi), 0.30f, true);
            }

            AddKick(buf, rate, t0, 0.26f);
            AddKick(buf, rate, t0 + 2f * beat, 0.26f);
            AddHat(buf, rate, t0 + beat, 0.10f);
            AddHat(buf, rate, t0 + 3f * beat, 0.10f);
            for (int e = 0; e < 8; e++)
                AddHat(buf, rate, t0 + e * beat * 0.5f, 0.05f);

            for (int e = 0; e < 8; e++)
            {
                float st = t0 + e * beat * 0.5f;
                int semi = root + arp[e] + (b >= 4 ? 12 : 0);
                AddTone(buf, rate, st, beat * 0.42f, NoteFreq(semi), 0.16f, false);
            }
        }

        for (int i = 0; i < total; i++)
            buf[i] = Mathf.Clamp(buf[i], -0.9f, 0.9f);

        AudioClip clip = AudioClip.Create("chibattle", total, 1, rate, false);
        clip.SetData(buf, 0);
        return clip;
    }

    private static float NoteFreq(int midi)
    {
        return 440f * Mathf.Pow(2f, (midi - 69f) / 12f);
    }

    private static void AddTone(float[] buf, int rate, float start, float dur, float freq, float gain, bool pulse)
    {
        int i0 = Mathf.RoundToInt(start * rate);
        int n = Mathf.RoundToInt(dur * rate);
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)rate;
            float duty = pulse ? 0.25f : 0.5f;
            float phase = Mathf.Repeat(t * freq, 1f);
            float s = phase < duty ? 1f : -1f;
            float env = Mathf.Min(1f, t * 240f) * Mathf.Pow(1f - i / (float)n, 1.6f);
            buf[(i0 + i) % buf.Length] += s * gain * env;
        }
    }

    private static void AddKick(float[] buf, int rate, float start, float gain)
    {
        int i0 = Mathf.RoundToInt(start * rate);
        int n = Mathf.RoundToInt(0.2f * rate);
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)rate;
            float f = 120f * Mathf.Exp(-t * 26f) + 42f;
            buf[(i0 + i) % buf.Length] += Mathf.Sin(t * 2f * Mathf.PI * f) * gain * Mathf.Exp(-t * 22f);
        }
    }

    private static void AddHat(float[] buf, int rate, float start, float gain)
    {
        int i0 = Mathf.RoundToInt(start * rate);
        int n = Mathf.RoundToInt(0.04f * rate);
        System.Random rng = new System.Random(i0);
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)rate;
            float noise = (float)rng.NextDouble() * 2f - 1f;
            buf[(i0 + i) % buf.Length] += noise * gain * Mathf.Exp(-t * 90f);
        }
    }

    private static AudioClip MakeClip(string name, float seconds, Func<float, float> gen)
    {
        int rate = 22050;
        int samples = Mathf.Max(1, (int)(seconds * rate));
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float v = gen(i / (float)rate);
            data[i] = Mathf.Clamp(v, -1f, 1f);
            if (i == 0 || i == samples - 1)
                data[i] *= 0.2f;
        }
        AudioClip clip = AudioClip.Create(name, samples, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static float Square(float phase)
    {
        return Mathf.Sin(phase) >= 0f ? 1f : -1f;
    }

    private void Play(AudioClip clip, float volume = 1f)
    {
        if (clip != null && sfx != null)
            sfx.PlayOneShot(clip, volume);
    }

    private static AudioClip TrimSilence(AudioClip src, float threshold = 0.02f)
    {
        if (src == null)
            return null;

        int ch = src.channels;
        int frames = src.samples;
        if (frames <= 0 || ch <= 0)
            return src;

        float[] data = new float[frames * ch];
        if (!src.GetData(data, 0))
            return src;

        int first = 0;
        while (first < frames)
        {
            float peak = 0f;
            for (int c = 0; c < ch; c++)
                peak = Mathf.Max(peak, Mathf.Abs(data[first * ch + c]));
            if (peak > threshold)
                break;
            first++;
        }

        if (first <= 0 || first >= frames || first > src.frequency * 0.05f)
            return src;

        int count = frames - first;
        float[] cut = new float[count * ch];
        System.Array.Copy(data, first * ch, cut, 0, cut.Length);

        int ramp = Mathf.Min(count, Mathf.Max(8, src.frequency / 1000));
        for (int i = 0; i < ramp; i++)
        {
            float k = i / (float)ramp;
            for (int c = 0; c < ch; c++)
                cut[i * ch + c] *= k;
        }

        AudioClip clip = AudioClip.Create(src.name + "_cut", count, ch, src.frequency, false);
        clip.SetData(cut, 0);
        return clip;
    }

    private float Overtime { get { return Mathf.Max(0f, runTime - MaxHeatSeconds); } }
    private float ChaserSpeed { get { return 128f + heat * 28f; } }
    private float ShooterSpeed { get { return 90f + heat * 13f; } }
    private float EnemyBulletSpeed { get { return 260f + heat * 29f + Mathf.Min(180f, Overtime * 1.1f); } }
    private float EnemyFireGap { get { return Mathf.Max(0.5f, Mathf.Max(0.55f, 2.1f - heat * 0.15f) - Overtime * 0.006f); } }
    private int MaxAlive { get { return 5 + Mathf.FloorToInt(heat * 1.5f); } }
    private float SpawnGap { get { return Mathf.Max(0.17f, Mathf.Max(0.22f, 1.0f - heat * 0.08f) - Overtime * 0.006f); } }
    private float ShooterChance { get { return Mathf.Clamp01((heat - 1.5f) / 8f) * 0.38f; } }
    private float DasherChance { get { return Mathf.Clamp01((heat - 4f) / 6f) * 0.20f; } }
    private float BruteChance { get { return 0.06f + Mathf.Clamp01((heat - 2f) / 9f) * 0.24f + Mathf.Clamp01(Overtime / 60f) * 0.05f; } }
    private float BruteSpeed { get { return 64f + heat * 10f; } }
    private float FoeBombSpeed { get { return 150f + heat * 12f; } }

    private static string Clock(float t)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(t));
        return (total / 60) + ":" + (total % 60).ToString("00");
    }

    private static string FormatScore(int value)
    {
        return value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
    }

    private static Sprite CropSprite(Sprite source, Rect rect)
    {
        if (source == null || source.texture == null)
            return source;
        Texture2D tex = source.texture;
        if (rect.x < 0f || rect.y < 0f || rect.xMax > tex.width || rect.yMax > tex.height)
            return source;
        Sprite cropped = Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        cropped.name = source.name + "_hud";
        return cropped;
    }

    private void ClearRunActors()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            enemies[i].alive = false;
            enemies[i].img.gameObject.SetActive(false);
        }
        for (int i = 0; i < shots.Count; i++)
        {
            shots[i].alive = false;
            shots[i].img.gameObject.SetActive(false);
        }
        for (int i = 0; i < fx.Count; i++)
        {
            fx[i].alive = false;
            fx[i].img.gameObject.SetActive(false);
        }
        for (int i = 0; i < fxTop.Count; i++)
        {
            fxTop[i].alive = false;
            fxTop[i].img.gameObject.SetActive(false);
        }
        for (int i = 0; i < fxRing.Count; i++)
        {
            fxRing[i].alive = false;
            fxRing[i].img.gameObject.SetActive(false);
        }
    }

    private void ResetRun()
    {
        lives = StartLives;
        score = 0;
        nextLife = ExtraLifeEvery;
        combo = 0;
        comboTimer = 0f;
        lifeFlash = 0f;
        lifeFlashIndex = -1;
        lifeFlashGained = false;
        hudScore = -1;
        hudClock = -1;
        hudLives = -1;
        hudNextLife = -1;
        heat = 1f;
        runTime = 0f;
        spawnTimer = 0.5f;
        bruteIntro = 12f;
        bruteIntroSpawned = false;
        bombUnlockAnnounced = false;
        bossActor = null;
        bossTier = 0;
        nextBoss = BossEveryScore;
        playerPos = Vector2.zero;
        playerVel = Vector2.zero;
        playerImg.rectTransform.anchoredPosition = playerPos;
        playerImg.rectTransform.localRotation = Quaternion.identity;
        playerImg.rectTransform.localScale = Vector3.one;
        poseDeg = 0f;
        aimDir = Vector2.up;
        dashDir = Vector2.zero;
        slideDir = Vector2.zero;
        dashTimer = 0f;
        dashCharges = MaxDashCharges;
        chargeTimer = 0f;
        slideTimer = 0f;
        slideCd = 0f;
        dustTimer = 0f;
        invuln = 1f;
        fireTimer = 0f;
        recoil = 0f;
        weaponFlash = 0f;
        scrollLatch = false;
        shake = 0f;
        deadTimer = 0f;
        bannerTimer = 0f;
        sandTimer = 0f;
        ghostTimer = 0f;
        bombTimer = 2.6f;
        foeBombTimer = 8f;
        warnActive = 0f;
        nextWarn = UnityEngine.Random.Range(6f, 10f);
        if (flashImg != null)
            flashImg.gameObject.SetActive(false);
        if (warnLabel != null)
            warnLabel.Set("");
        for (int i = 0; i < bombs.Count; i++)
        {
            bombs[i].alive = false;
            bombs[i].body.gameObject.SetActive(false);
            bombs[i].ring.gameObject.SetActive(false);
            bombs[i].shadow.gameObject.SetActive(false);
        }
        if (bossBar != null)
            bossBar.gameObject.SetActive(false);

        ClearRunActors();

        deathRoot.gameObject.SetActive(false);
        titleRoot.gameObject.SetActive(false);
        bannerRoot.gameObject.SetActive(false);
        hudRoot.gameObject.SetActive(true);
        paused = false;
        if (pauseRoot != null)
            pauseRoot.gameObject.SetActive(false);
        ApplyAudioVolume();
        aimPoint = Vector2.zero;
        if (bombAimRing != null)
            bombAimRing.gameObject.SetActive(false);
        UpdateHud();
        ApplyWeaponVisuals();
    }

    private void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        LayoutField();

        bool showCursor = state != GameState.Playing || paused || !Application.isFocused;
        if (Cursor.visible != showCursor)
            Cursor.visible = showCursor;

        if (state == GameState.Intro)
        {
            TickIntro(dt);
            return;
        }

        if (state == GameState.Title)
        {
            bannerRoot.gameObject.SetActive(false);
            hudRoot.gameObject.SetActive(false);
            reticle.gameObject.SetActive(false);
            playerImg.gameObject.SetActive(false);
            if (bombAimRing != null)
                bombAimRing.gameObject.SetActive(false);
            titleBest.Set("BEST " + FormatScore(best));
            titleLock.gameObject.SetActive(!BombUnlocked);
            TickTitle(dt);
            AnimateButtons(dt);

            if (settingsOpen)
            {
                TickSettings();
                return;
            }

            Vector2 p = ContentMouse(titleContent);
            bool overPlay = OverButton(playButton, p);
            bool overSettings = OverButton(settingsButton, p);
            bool overQuit = OverButton(quitButton, p);
            StyleButton(playButton, overPlay);
            StyleButton(settingsButton, overSettings);
            StyleButton(quitButton, overQuit);
            if (titleTime > 0.24f && Input.GetMouseButtonDown(0))
            {
                if (overPlay)
                {
                    StartRun();
                    return;
                }
                if (overSettings)
                {
                    OpenSettings();
                    return;
                }
                if (overQuit)
                {
                    QuitGame();
                    return;
                }
            }
            if (titleTime > 0.24f && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
                StartRun();
            return;
        }

        if (state == GameState.Dead)
        {
            deadTimer += dt;
            UpdateFx(dt);
            if (bombAimRing != null)
                bombAimRing.gameObject.SetActive(false);
            if (bossBar != null)
                bossBar.gameObject.SetActive(false);
            if ((deadTimer > 0.6f && Input.GetMouseButtonDown(0)) || deadTimer > 4.5f)
            {
                GoHome();
                return;
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
            SetPaused(!paused);

        if (paused)
            return;

        StepGame(dt);
    }

    private void StartRun()
    {
        ResetRun();
        state = GameState.Playing;
        ShowPlayer();
        ShowBanner("GO", Paper);
    }

    private void GoHome()
    {
        deathRoot.gameObject.SetActive(false);
        titleTime = 0f;
        state = GameState.Title;
        titleRoot.gameObject.SetActive(true);
        Play(clipPop, 0.3f);
    }

    private static void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowBanner(string text, Color ink)
    {
        bannerInk = ink;
        bannerLabel.SetColor(ink);
        bannerLabel.Set(text);
        bannerTimer = 1.1f;
        bannerRoot.gameObject.SetActive(true);
    }

    private void AddScore(int amount)
    {
        score += amount;

        if (!bombUnlocked && score >= BombUnlockScore)
        {
            bombUnlocked = true;
            PlayerPrefs.SetInt("CrankBomb", 1);
            PlayerPrefs.Save();
        }
        while (score >= nextLife)
        {
            nextLife += ExtraLifeEvery;
            if (GrantLife())
                ShowBanner("EXTRA LIFE", Paper);
        }

        while (score >= nextBoss && bossActor == null)
        {
            if (!SpawnBoss())
                break;
            nextBoss += BossEveryScore;
        }
    }

    private bool GrantLife()
    {
        if (lives >= LifeSlots)
            return false;
        lives++;
        lifeFlashIndex = lives - 1;
        lifeFlash = 0.6f;
        lifeFlashGained = true;
        Play(clipLife, 0.45f);
        return true;
    }

    private void ShowPlayer()
    {
        playerImg.gameObject.SetActive(true);
        reticle.gameObject.SetActive(true);
    }

    private void LayoutField()
    {
        float w = canvasRect.rect.width;
        float h = canvasRect.rect.height;
        if (w < 1f || h < 1f)
            return;

        float s = Mathf.Min((w - 48f) / ArenaW, (h - 240f) / ArenaH);
        s = Mathf.Max(0.2f, s);

        fieldRect.localScale = new Vector3(s, s, 1f);

        float ts = Mathf.Min(w / 1280f, h / 720f);
        if (titleContent != null)
            titleContent.localScale = new Vector3(ts, ts, 1f);
        if (deathContent != null)
            deathContent.localScale = new Vector3(ts, ts, 1f);
        if (settingsContent != null)
            settingsContent.localScale = new Vector3(ts, ts, 1f);

        Vector2 jitter = Vector2.zero;
        if (!paused && shake > 0.1f)
        {
            float amp = shake * shakeLevel;
            jitter = new Vector2(UnityEngine.Random.Range(-amp, amp), UnityEngine.Random.Range(-amp, amp));
            shake *= 0.86f;
        }
        fieldRect.anchoredPosition = jitter;
    }

    private void StepGame(float dt)
    {
        fireTimer -= dt;
        weaponFlash = Mathf.Max(0f, weaponFlash - dt);
        invuln = Mathf.Max(0f, invuln - dt);
        recoil = Mathf.Max(0f, recoil - dt * 6f);
        slideCd = Mathf.Max(0f, slideCd - dt);
        if (lifeFlash > 0f)
        {
            lifeFlash -= dt;
            if (lifeFlash <= 0f)
                lifeFlashGained = false;
        }
        if (comboTimer > 0f)
        {
            comboTimer -= dt;
            if (comboTimer <= 0f)
                combo = 0;
        }

        runTime += dt;

        heat = Mathf.Min(MaxHeat, 1f + runTime / HeatStepSeconds);

        if (dashCharges < MaxDashCharges)
        {
            chargeTimer += dt;
            if (chargeTimer >= ChargeRefill)
            {
                chargeTimer = 0f;
                dashCharges++;
            }
        }
        float sandScale = sandTimer > 0f ? SandTimeScale : 1f;
        sandTimer = Mathf.Max(0f, sandTimer - dt);

        Vector2 mouse = MouseField();

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) <= 0.01f)
            scrollLatch = false;
        else if (!scrollLatch)
        {
            scrollLatch = true;
            SwitchWeapon();
        }

        float lag = (1f - aimSensitivity) * 0.11f;
        aimPoint = lag <= 0.001f ? mouse : Vector2.Lerp(aimPoint, mouse, 1f - Mathf.Exp(-dt / lag));

        Vector2 toMouse = aimPoint - playerPos;
        if (toMouse.sqrMagnitude > 4f)
            aimDir = toMouse.normalized;

        Vector2 move = Vector2.zero;
        if (Input.GetKey(KeyCode.A)) move.x -= 1f;
        if (Input.GetKey(KeyCode.D)) move.x += 1f;
        if (Input.GetKey(KeyCode.W)) move.y += 1f;
        if (Input.GetKey(KeyCode.S)) move.y -= 1f;
        if (move.sqrMagnitude > 1f)
            move.Normalize();

        if (dashTimer > 0f)
            dashTimer -= dt;

        bool dashPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
        bool slidePressed = Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl);

        if (slidePressed && slideTimer <= 0f && slideCd <= 0f && dashTimer <= 0f)
        {
            slideTimer = SlideTime;
            slideCd = SlideCooldown;
            slideDir = move.sqrMagnitude > 0.01f ? move : (playerVel.sqrMagnitude > 40f ? playerVel.normalized : aimDir);
            playerVel = slideDir * SlideSpeed;
            Play(clipSlide);
            SpawnDust(10, slideDir);
        }

        if (dashPressed && dashCharges > 0 && dashTimer <= 0f)
        {
            dashTimer = DashTime;
            dashCharges--;
            dashDir = move.sqrMagnitude > 0.01f ? move : aimDir;
            playerVel = dashDir * DashSpeed;
            invuln = Mathf.Max(invuln, DashTime + 0.14f);
            sandTimer = SandDuration;
            Play(clipDash);
            shake = Mathf.Max(shake, 5f);

            SpawnDust(14, dashDir);
            SpawnDashMarks(dashDir, 7);
        }

        if (dashTimer > 0f)
        {
            playerVel = dashDir * DashSpeed;
        }
        else if (slideTimer > 0f)
        {
            slideTimer -= dt;
            playerVel = Vector2.Lerp(playerVel, slideDir * SlideSpeed * 0.5f, Mathf.Clamp01(dt * 4f));
        }
        else
        {
            float speed = weapon == Weapon.Bomb ? PlayerSpeed * BombCarrySpeed : PlayerSpeed;
            Vector2 targetVel = move * speed;
            float rate = targetVel.sqrMagnitude > playerVel.sqrMagnitude ? Accel : Decel;
            playerVel = Vector2.MoveTowards(playerVel, targetVel, rate * dt);
        }

        playerPos += playerVel * dt;

        float sidePad = weapon == Weapon.Bomb ? 18f : 4f;
        float rimW = ArenaW * 0.5f - (PlayerRadius + sidePad);

        float rimH = ArenaH * 0.5f - (PlayerRadius + 44f);
        bool bounced = false;
        if (playerPos.x < -rimW) { playerPos.x = -rimW; playerVel.x = Mathf.Abs(playerVel.x) * 0.62f; bounced = true; }
        if (playerPos.x > rimW) { playerPos.x = rimW; playerVel.x = -Mathf.Abs(playerVel.x) * 0.62f; bounced = true; }
        if (playerPos.y < -rimH) { playerPos.y = -rimH; playerVel.y = Mathf.Abs(playerVel.y) * 0.62f; bounced = true; }
        if (playerPos.y > rimH) { playerPos.y = rimH; playerVel.y = -Mathf.Abs(playerVel.y) * 0.62f; bounced = true; }

        if (bounced && playerVel.magnitude > 520f)
        {
            bool dashedIn = dashTimer > 0f;
            dashTimer = 0f;
            slideTimer = 0f;
            if (dashedIn)
            {
                SpawnBurst(playerPos, new Color(Paper.r, Paper.g, Paper.b, 0.9f), 9, 380f, 6f);
            }
            else
            {
                Fx ring = SpawnFx(playerPos, Vector2.zero, 0.26f, 130f, new Color(0.92f, 0.89f, 0.82f, 0.7f), 0f);
                if (ring != null)
                {
                    ring.img.sprite = ringSprite;
                    ring.grow = 1f;
                    ring.round = true;
                }
            }
            shake = Mathf.Max(shake, 6f);
            Play(clipPop, 0.9f);
            for (int i = 0; i < enemies.Count; i++)
            {
                Actor e = enemies[i];
                if (e.alive && e.spawn <= 0f && (e.pos - playerPos).magnitude < 155f)
                    HitEnemy(e);
            }
        }

        if (dashTimer > 0f)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Actor e = enemies[i];
                if (!e.alive || e.spawn > 0f)
                    continue;
                if ((e.pos - playerPos).magnitude < e.radius + PlayerRadius + 6f)
                {
                    if (e.kind == 3 || e.boss)
                    {
                        if (e.dashHit > 0f)
                            continue;
                        e.dashHit = 0.35f;
                    }
                    SpawnBurst(e.pos, new Color(0.92f, 0.89f, 0.82f, 1f), 6, 320f, 8f);
                    HitEnemy(e);
                }
            }
        }

        dustTimer -= dt;
        if (dustTimer <= 0f && playerVel.magnitude > 70f)
        {
            dustTimer = Mathf.Lerp(0.13f, 0.04f, Mathf.InverseLerp(70f, 900f, playerVel.magnitude));
            SpawnDust(1, playerVel.normalized);
        }

        float aimDeg = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        float faceDeg = dashTimer > 0f ? Mathf.Atan2(dashDir.y, dashDir.x) * Mathf.Rad2Deg : aimDeg;
        poseDeg = faceDeg - 90f;

        if (Input.GetMouseButton(0) && fireTimer <= 0f)
        {
            if (weapon == Weapon.Bomb)
            {
                if (ThrowBomb(aimPoint))
                {
                    fireTimer = BombGap;
                    recoil = 1f;
                    Play(clipThrow, 0.55f);
                }
                else
                {
                    fireTimer = 0.12f;
                }
            }
            else
            {
                fireTimer = FireGap;
                Vector2 spread = Rotate(aimDir, UnityEngine.Random.Range(-2.4f, 2.4f));
                SpawnShot(playerPos + spread * 34f, spread * BulletSpeed, false);
                recoil = 1f;
                Play(clipShoot, 0.55f);
            }
        }

        UpdateEnemies(dt * sandScale);
        UpdateShots(dt * sandScale);
        UpdateFx(dt);
        UpdateSpawns(dt * sandScale);
        UpdateBombs(dt * sandScale);
        UpdateWarnings(dt);
        UpdateGhosts(dt);

        bool blink = dashTimer <= 0f && invuln > 0.4f && Mathf.Repeat(Time.time * 18f, 1f) < 0.5f;
        playerImg.color = blink ? new Color(1f, 0.62f, 0.55f, 0.75f) : Color.white;

        float playerSize = weapon == Weapon.Bomb ? 190f : 160f;
        playerImg.rectTransform.sizeDelta = new Vector2(playerSize, playerSize);
        playerImg.rectTransform.anchoredPosition = playerPos;

        playerImg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, poseDeg);

        float facing = 1f;
        if (dashTimer > 0f)
        {
            float k = Mathf.Round(Mathf.Clamp01(dashTimer / DashTime) * 4f) / 4f;
            playerImg.rectTransform.localScale = new Vector3(facing * (1f - 0.1f * k), 1f + 0.18f * k, 1f);
        }
        else
        {
            Vector3 targetScale = new Vector3(facing, 1f, 1f);
            playerImg.rectTransform.localScale = Vector3.Lerp(playerImg.rectTransform.localScale, targetScale, 1f - Mathf.Exp(-dt * 45f));
        }

        reticle.gameObject.SetActive(true);
        Vector2 ret = ClampToBounds(aimPoint, 0f);
        reticle.rectTransform.anchoredPosition = ret;
        reticle.rectTransform.sizeDelta = new Vector2(ReticleUnits + recoil * 10f, ReticleUnits + recoil * 10f);

        if (bombAimRing != null)
        {
            bool showRing = weapon == Weapon.Bomb;
            if (bombAimRing.gameObject.activeSelf != showRing)
                bombAimRing.gameObject.SetActive(showRing);
            if (showRing)
            {
                bombAimRing.rectTransform.anchoredPosition = BombTarget(aimPoint);
                float breathe = 0.5f + 0.5f * Mathf.Sin(Time.time * 3.2f);
                bombAimRing.color = new Color(1f, 0.74f, 0.36f, 0.15f + 0.05f * breathe);
            }
        }

        if (bannerTimer > 0f)
        {
            bannerTimer -= dt;
            float a = Mathf.Clamp01(bannerTimer * 2.2f);
            bannerLabel.SetColor(new Color(bannerInk.r, bannerInk.g, bannerInk.b, a));
            if (bannerTimer <= 0f)
                bannerRoot.gameObject.SetActive(false);
        }

        UpdateHud();
    }

    private void UpdateHud()
    {
        if (BombUnlocked != hudBombUnlocked)
        {
            hudBombUnlocked = BombUnlocked;
            weaponHint.Set(BombUnlocked ? "SCROLL" : BombLockShort);
            weaponHint.SetColor(BombUnlocked ? Faded : new Color(Accent.r, Accent.g, Accent.b, 0.9f));
        }

        if (!bombUnlockAnnounced && best < BombUnlockScore && BombUnlocked && bannerTimer <= 0f)
        {
            bombUnlockAnnounced = true;
            ShowBanner("BOMB UNLOCKED", BombInk);
        }

        if (score != hudScore)
        {
            hudScore = score;
            scoreValue.Set(FormatScore(score));
        }

        int seconds = Mathf.FloorToInt(runTime);
        if (seconds != hudClock)
        {
            hudClock = seconds;
            clockValue.Set(Clock(runTime));
        }

        Color empty = new Color(0.92f, 0.89f, 0.82f, 0.16f);

        for (int i = 0; i < lifePips.Count; i++)
        {
            bool full = i < lives;
            Color c = !full ? empty : lives == 1 ? Accent : Paper;

            if (i == lifeFlashIndex && lifeFlash > 0f && Mathf.Repeat(lifeFlash, 0.2f) < 0.1f)
                c = lifeFlashGained ? Steel : Paper;
            lifePips[i].color = c;
        }

        if (lives != hudLives || nextLife != hudNextLife)
        {
            hudLives = lives;
            hudNextLife = nextLife;
            lifeNext.Set(lives >= LifeSlots ? "MAX" : "NEXT " + FormatScore(nextLife));
        }

        for (int i = 0; i < dashPlates.Count; i++)
            dashPlates[i].color = i < dashCharges ? Paper : empty;

        if (weaponLabel != null)
        {
            Color ink = weapon == Weapon.Bomb ? BombInk : Paper;
            if (weaponFlash > 0f)
                ink = Color.Lerp(ink, Color.white, Mathf.Clamp01(weaponFlash / 0.45f));
            weaponLabel.SetColor(ink);
        }
    }

    private bool BombUnlocked
    {
        get { return bombUnlocked || Mathf.Max(best, score) >= BombUnlockScore; }
    }

    private int ComboMultiplier
    {
        get { return 1 + Mathf.Min(MaxComboTier - 1, combo / ComboStep); }
    }

    private void UpdateGhosts(float dt)
    {
        bool dashing = dashTimer > 0f;
        if (!dashing && sandTimer <= 0f && playerVel.magnitude < 620f)
            return;

        Vector2 dir = playerVel.sqrMagnitude > 60f ? playerVel.normalized : (dashing ? dashDir : aimDir);
        ghostTimer -= dt;
        if (ghostTimer > 0f)
            return;
        ghostTimer = dashing ? 0.055f : 0.06f;

        Color ghost = dashing
            ? new Color(Paper.r, Paper.g, Paper.b, 0.24f)
            : new Color(Steel.r, Steel.g, Steel.b, 0.16f);
        SpawnGhost(playerPos - dir * 14f, dir, ghost, dashing ? 0.2f : 0.24f);

        if (!dashing)
            return;

        SpawnMark(playerPos - dir * UnityEngine.Random.Range(18f, 38f), dir,
            UnityEngine.Random.Range(0.18f, 0.36f));
        if (UnityEngine.Random.value < 0.6f)
            SpawnDust(1, dir);
    }

    private void SpawnGhost(Vector2 pos, Vector2 dir, Color color, float life)
    {
        Fx f = SpawnFx(pos, -dir * 20f, life, 160f, color, 0f);
        if (f == null)
            return;
        f.img.sprite = weapon == Weapon.Bomb ? guyBombSprite : guySprite;
        f.img.preserveAspect = true;
        float ghostSize = weapon == Weapon.Bomb ? 190f : 160f;
        f.rt.sizeDelta = new Vector2(ghostSize, ghostSize);
        if (weapon == Weapon.Bomb)
        {
            f.rt.localRotation = Quaternion.Euler(0f, 0f, poseDeg);
            f.rt.localScale = Vector3.one;
        }
        else
        {
            f.rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
        }
        f.stepped = true;
    }

    private void SpawnMark(Vector2 pos, Vector2 dir, float alpha)
    {
        if (dir.sqrMagnitude < 0.01f)
            return;
        Fx f = SpawnFx(pos, -dir.normalized * 120f, 0.16f, 5f,
            new Color(Paper.r, Paper.g, Paper.b, alpha), 0f);
        if (f == null)
            return;
        f.rt.sizeDelta = new Vector2(UnityEngine.Random.Range(8f, 24f), UnityEngine.Random.Range(2f, 6f));
    }

    private void SpawnDashMarks(Vector2 dir, int count)
    {
        if (dir.sqrMagnitude < 0.01f)
            return;
        dir.Normalize();
        Vector2 side = new Vector2(-dir.y, dir.x);

        for (int i = 0; i < count; i++)
        {
            Vector2 p = playerPos - dir * UnityEngine.Random.Range(10f, 44f)
                + side * UnityEngine.Random.Range(-20f, 20f);
            SpawnMark(p, Rotate(dir, UnityEngine.Random.Range(-6f, 6f)), UnityEngine.Random.Range(0.18f, 0.4f));
        }
    }

    private void SpawnDust(int count, Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.01f)
            dir = Vector2.up;
        dir.Normalize();

        for (int i = 0; i < count; i++)
        {
            Vector2 side = new Vector2(-dir.y, dir.x) * UnityEngine.Random.Range(-1f, 1f) * 30f;
            float size = UnityEngine.Random.Range(3f, 9f);
            Fx f = SpawnFx(playerPos - dir * UnityEngine.Random.Range(8f, 30f) + side,
                -dir * UnityEngine.Random.Range(30f, 110f), UnityEngine.Random.Range(0.16f, 0.32f),
                size, new Color(Steel.r, Steel.g, Steel.b, 0.4f), 2.4f);
            if (f != null)
            {
                f.img.sprite = particleSprite;
                f.rt.sizeDelta = new Vector2(size, size);
            }
        }
    }

    private void UpdateWarnings(float dt)
    {
        if (warnActive > 0f)
        {
            warnActive -= dt;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 4f);
            flashImg.gameObject.SetActive(true);
            flashImg.color = new Color(0.55f, 0.03f, 0.03f, 0.05f + 0.10f * pulse);
            warnLabel.Set("!");
            warnLabel.SetColor(new Color(Accent.r, Accent.g, Accent.b, 0.92f));
            warnLabel.rect.anchoredPosition = new Vector2(warnSide * (canvasRect.rect.width * 0.5f - 92f), 0f);
            if (warnActive <= 0f)
                FireVolley();
            return;
        }

        flashImg.gameObject.SetActive(false);
        warnLabel.Set("");

        nextWarn -= dt;
        if (nextWarn <= 0f)
        {
            warnSide = UnityEngine.Random.value < 0.5f ? -1 : 1;
            warnActive = 1.0f;
            Play(clipWarn);
        }
    }

    private void FireVolley()
    {
        warnActive = 0f;
        flashImg.gameObject.SetActive(false);
        warnLabel.Set("");
        nextWarn = Mathf.Max(2.2f, 10f - heat * 0.5f - Overtime * 0.04f) * UnityEngine.Random.Range(0.8f, 1.3f);

        int count = 2 + Mathf.FloorToInt(heat / 3f) + Mathf.Min(2, Mathf.FloorToInt(Overtime / 40f));
        for (int i = 0; i < count; i++)
            SpawnSideBomb(warnSide, i, count);

        shake = Mathf.Max(shake, 7f);
    }

    private void UpdateSpawns(float dt)
    {
        if (bossActor != null && bossActor.alive)
            return;

        if (!bruteIntroSpawned)
        {
            bruteIntro -= dt;
            if (bruteIntro <= 0f && CountAlive() < MaxAlive && SpawnEnemy(3) != null)
                bruteIntroSpawned = true;
        }

        foeBombTimer -= dt;
        if (foeBombTimer <= 0f && CountAlive() < MaxAlive + 1)
        {
            int live = 0;
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].alive && enemies[i].kind == 4)
                    live++;
            }
            if (live < 3 && SpawnEnemy(4) != null)
                foeBombTimer = FoeBombGap * UnityEngine.Random.Range(0.85f, 1.25f);
            else
                foeBombTimer = 1.5f;
        }

        spawnTimer -= dt;
        if (spawnTimer <= 0f && CountAlive() < MaxAlive)
        {
            SpawnEnemy();
            spawnTimer = SpawnGap * UnityEngine.Random.Range(0.7f, 1.3f);
        }
    }

    private Actor SpawnEnemy(int forcedKind = -1)
    {
        Actor e = null;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].alive)
            {
                e = enemies[i];
                break;
            }
        }
        if (e == null)
            return null;

        int kind;
        if (forcedKind >= 0)
        {
            kind = forcedKind;
        }
        else
        {
            float roll = UnityEngine.Random.value;
            kind = 0;
            if (roll < BruteChance)
                kind = 3;
            else if (roll < BruteChance + DasherChance)
                kind = 2;
            else if (roll < BruteChance + DasherChance + ShooterChance)
                kind = 1;
        }

        Vector2 pos = SpawnPoint();
        for (int tries = 0; tries < 12 && (pos - playerPos).magnitude < 380f; tries++)
            pos = SpawnPoint();

        e.alive = true;
        e.boss = false;
        e.kind = kind;
        e.pos = pos;
        e.spawn = 0.45f;
        e.flash = 0f;
        e.state = 0f;
        e.fire = EnemyFireGap * UnityEngine.Random.Range(0.4f, 1f);
        e.timer = UnityEngine.Random.Range(0.6f, 1.4f);
        e.vel = Vector2.zero;
        e.charge = Vector2.zero;
        e.flip = 1f;
        e.flipTimer = kind == 3 ? 0.34f : kind == 4 ? 0.3f : 0.2f;
        e.dashHit = 0f;
        e.img.sprite = kind == 3 ? bruteSprite : kind == 4 ? bombSprite : monsterSprite;

        if (kind == 1)
        {
            e.hp = 2 + (heat >= 10f ? 1 : 0);
            e.radius = 31f;
            e.img.color = FoeWarm;
        }
        else if (kind == 2)
        {
            e.hp = 2 + (heat >= 12f ? 1 : 0);
            e.radius = 38f;
            e.img.color = FoeCool;
        }
        else if (kind == 3)
        {
            e.hp = 2 + (heat >= 14f ? 1 : 0);
            e.radius = 52f;
            e.img.color = FoeViol;
        }
        else if (kind == 4)
        {
            e.hp = 1;
            e.radius = 42f;
            e.fire = 0.05f;
            e.img.color = FoeLive;
        }
        else
        {
            e.hp = heat >= 15f ? 2 : 1;
            e.radius = 34f;
            e.img.color = FoeRed;
        }
        e.maxHp = e.hp;
        e.rt.sizeDelta = EnemySize(kind);

        e.rt.anchoredPosition = e.pos;
        e.rt.localScale = Vector3.one;
        e.rt.localRotation = Quaternion.identity;
        e.img.gameObject.SetActive(true);
        return e;
    }

    private bool SpawnBoss()
    {
        Actor e = null;
        for (int i = 0; i < enemies.Count; i++)
        {
            Actor c = enemies[i];
            if (c.alive && !c.boss && c.spawn <= 0f && c.kind != 4)
            {
                e = c;
                break;
            }
        }
        if (e == null)
            e = SpawnEnemy(3);
        if (e == null)
            return false;

        bossTier++;
        bossActor = e;
        e.boss = true;
        e.hp = 32 + bossTier * 15;
        e.maxHp = e.hp;
        e.radius *= BossScale;
        e.rt.sizeDelta = ActorSize(e);
        e.spawn = 0.5f;
        e.bossAttack = 2.0f;

        for (int i = 0; i < enemies.Count; i++)
        {
            Actor other = enemies[i];
            if (!other.alive || other == e)
                continue;
            other.alive = false;
            other.img.gameObject.SetActive(false);
            SpawnBurst(other.pos, Paper, 3, 260f, 6f);
        }
        SpawnBlastRing(e.pos, 420f, 0.5f, new Color(1f, 0.40f, 0.30f, 0.55f));

        ShowBanner("BOSS", Accent);
        Play(clipWarn, 0.8f);
        shake = Mathf.Max(shake, 8f);
        return true;
    }

    private Vector2 SpawnPoint()
    {
        float hw = ArenaW * 0.5f - 60f;
        float hh = ArenaH * 0.5f - 60f;
        int edge = UnityEngine.Random.Range(0, 4);
        switch (edge)
        {
            case 0: return new Vector2(UnityEngine.Random.Range(-hw, hw), hh);
            case 1: return new Vector2(UnityEngine.Random.Range(-hw, hw), -hh);
            case 2: return new Vector2(-hw, UnityEngine.Random.Range(-hh, hh));
            default: return new Vector2(hw, UnityEngine.Random.Range(-hh, hh));
        }
    }

    private void UpdateEnemies(float dt)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            Actor e = enemies[i];
            if (!e.alive)
                continue;

            if (e.dashHit > 0f)
                e.dashHit -= dt;

            if (e.spawn > 0f)
            {
                e.spawn -= dt;
                e.rt.anchoredPosition = e.pos;
                e.img.color = new Color(e.img.color.r, e.img.color.g, e.img.color.b, Mathf.Clamp01(1f - e.spawn * 1.6f));
                continue;
            }

            Vector2 toPlayer = playerPos - e.pos;
            float dist = toPlayer.magnitude;
            Vector2 dir = dist > 0.01f ? toPlayer / dist : Vector2.right;
            float pace = e.boss ? 0.62f : 1f;

            if (e.kind == 0)
            {
                Vector2 arc = dist < 340f
                    ? new Vector2(-dir.y, dir.x) * Mathf.Sin(Time.time * 2.2f + e.timer) * 0.45f
                    : Vector2.zero;
                e.vel = (dir + arc).normalized * (ChaserSpeed * pace);
                if (dist > 56f)
                    e.pos += e.vel * dt;
            }
            else if (e.kind == 1)
            {
                float want = 440f;
                if (dist > want + 70f)
                    e.vel = dir * (ShooterSpeed * pace);
                else if (dist < want - 70f)
                    e.vel = -dir * (ShooterSpeed * pace);
                else
                    e.vel = new Vector2(-dir.y, dir.x) * (ShooterSpeed * 0.9f * pace) * Mathf.Sign(Mathf.Sin(Time.time * 0.9f + e.timer));
                e.pos += e.vel * dt;

                e.fire -= dt;
                if (e.fire <= 0f && dist < 900f)
                {
                    e.fire = EnemyFireGap;
                    Vector2 lead = playerPos + playerVel * (dist / Mathf.Max(1f, EnemyBulletSpeed)) * 0.9f;
                    Vector2 aim = Rotate((lead - e.pos).normalized, UnityEngine.Random.Range(-5f, 5f));
                    SpawnShot(e.pos + aim * (e.radius + 8f), aim * EnemyBulletSpeed, true);
                    e.flash = 0.12f;
                    Play(clipHit);
                }
            }
            else if (e.kind == 2)
            {
                if (e.state == 0f)
                {
                    e.vel = dir * (95f * pace);
                    e.pos += e.vel * dt;
                    e.timer -= dt;
                    if (e.timer <= 0f && dist < 640f)
                    {
                        e.state = 1f;
                        e.timer = 0.34f;
                        e.charge = dir;
                    }
                }
                else if (e.state == 1f)
                {
                    e.timer -= dt;
                    e.charge = Vector2.Lerp(e.charge, dir, dt * 2.5f);
                    e.vel = Vector2.zero;
                    if (e.timer <= 0f)
                    {
                        e.state = 2f;
                        e.timer = 0.4f;
                        e.charge = e.charge.normalized;
                    }
                }
                else
                {
                    e.timer -= dt;
                    e.vel = e.charge * (760f * pace);
                    e.pos += e.vel * dt;
                    if (e.timer <= 0f)
                    {
                        e.state = 0f;
                        e.timer = UnityEngine.Random.Range(1.1f, 1.9f);
                    }
                }
            }
            else if (e.kind == 4)
            {
                e.vel = dir * FoeBombSpeed;
                e.pos += e.vel * dt;

                e.fire -= dt;
                if (e.fire <= 0f)
                {
                    e.fire = UnityEngine.Random.Range(0.09f, 0.16f);
                    SpawnFuseSparkAt(e.pos + new Vector2(30f, 30f), 0.55f);
                }
            }
            else
            {
                e.vel = dir * (BruteSpeed * pace);
                if (dist > e.radius + PlayerRadius * 0.45f)
                    e.pos += e.vel * dt;
            }

            ClampToArena(ref e.pos, e.radius + 16f);

            if (e.boss)
            {
                e.bossAttack -= dt;
                if (e.bossAttack <= 0f)
                {
                    e.bossAttack = Mathf.Max(0.95f, 2.3f - bossTier * 0.16f);
                    BossVolley(e);
                }
            }

            if (e.flash > 0f)
                e.flash -= dt;

            bool hit = e.flash > 0f;
            Color baseColor = e.kind == 0 ? FoeRed
                : e.kind == 1 ? FoeWarm
                : e.kind == 2 ? FoeCool
                : e.kind == 4 ? FoeLive
                : FoeViol;
            if (e.boss)
                baseColor = new Color(1f, 0.62f, 0.54f, 1f);

            if (e.kind == 4 && !hit)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 9f + e.timer);
                baseColor = Color.Lerp(baseColor, new Color(1f, 0.55f, 0.45f), 0.10f + 0.14f * pulse);
            }

            if (e.hp < e.maxHp)
                baseColor = new Color(baseColor.r * 0.55f, baseColor.g * 0.52f, baseColor.b * 0.66f, 1f);
            e.img.color = hit ? new Color(1f, 0.82f, 0.55f) : baseColor;
            e.img.rectTransform.sizeDelta = ActorSize(e);
            e.rt.anchoredPosition = e.kind == 4
                ? e.pos + new Vector2(0f, Mathf.Abs(Mathf.Sin(Time.time * 7f + e.timer)) * 8f)
                : e.pos;

            e.flipTimer -= dt;
            if (e.flipTimer <= 0f)
            {
                e.flip = -e.flip;
                e.flipTimer = e.kind == 3 ? 0.34f : e.kind == 4 ? 0.3f : 0.2f;
            }
            e.rt.localScale = new Vector3(e.kind == 4 ? 1f : e.flip, 1f, 1f);
            e.rt.localRotation = e.kind == 4
                ? Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 6f + e.timer) * 12f)
                : Quaternion.identity;

            if (e.kind == 2 && e.state == 1f)
                e.rt.localScale = new Vector3(e.flip * 1.16f, 0.86f, 1f);

            if (dist < e.radius + PlayerRadius)
            {
                if (e.kind == 4)
                {
                    DetonateFoeBomb(e);
                    HitPlayer();
                    continue;
                }
                HitPlayer();
            }
        }

        SeparateEnemies();
        UpdateBossBar();
    }

    private void UpdateBossBar()
    {
        if (bossActor == null || !bossActor.alive || bossActor.spawn > 0f)
        {
            bossBar.gameObject.SetActive(false);
            return;
        }

        Actor b = bossActor;
        float x = Mathf.Clamp(b.pos.x,
            -ArenaW * 0.5f + BossBarWidth * 0.5f + 6f, ArenaW * 0.5f - BossBarWidth * 0.5f - 6f);
        float y = Mathf.Clamp(b.pos.y + b.radius + 46f,
            -ArenaH * 0.5f + 10f, ArenaH * 0.5f - 10f);
        bossBar.gameObject.SetActive(true);
        bossBar.rectTransform.anchoredPosition = new Vector2(x, y);
        float k = Mathf.Clamp01(b.hp / (float)b.maxHp);
        bossBarFill.rectTransform.sizeDelta = new Vector2((BossBarWidth - BossBarPad * 2f) * k, 10f);
    }

    private void BossVolley(Actor e)
    {
        Vector2 aim = playerPos - e.pos;
        aim = aim.sqrMagnitude > 1f ? aim.normalized : Vector2.up;

        int count = 4 + Mathf.Min(5, bossTier);
        for (int i = 0; i < count; i++)
        {
            float deg = Mathf.Lerp(-34f, 34f, i / (float)(count - 1));
            Vector2 dir = Rotate(aim, deg);
            SpawnShot(e.pos + dir * (e.radius + 12f), dir * EnemyBulletSpeed, true);
        }

        e.flash = 0.12f;
        SpawnBlastRing(e.pos, e.radius * 1.35f, 0.24f, new Color(1f, 0.42f, 0.30f, 0.7f));
        Play(clipThrow, 0.55f);
    }

    private static Vector2 EnemySize(int kind)
    {
        return kind == 1 ? new Vector2(114f, 114f)
            : kind == 2 ? new Vector2(138f, 138f)
            : kind == 3 ? new Vector2(198f, 198f)
            : kind == 4 ? new Vector2(132f, 132f)
            : new Vector2(126f, 126f);
    }

    private static Vector2 ActorSize(Actor e)
    {
        return EnemySize(e.kind) * (e.boss ? BossScale : 1f);
    }

    private void SeparateEnemies()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            Actor a = enemies[i];
            if (!a.alive || a.spawn > 0f)
                continue;
            for (int j = i + 1; j < enemies.Count; j++)
            {
                Actor b = enemies[j];
                if (!b.alive || b.spawn > 0f)
                    continue;
                Vector2 d = b.pos - a.pos;
                float min = a.radius + b.radius;
                float dist = d.magnitude;
                if (dist > 0.01f && dist < min)
                {
                    Vector2 push = d / dist * (min - dist) * 0.5f;
                    a.pos -= push;
                    b.pos += push;
                }
            }
        }
    }

    private void DetonateFoeBomb(Actor e)
    {
        e.alive = false;
        e.img.gameObject.SetActive(false);

        SpawnBlastRing(e.pos, FoeBombBlast * 1.15f, 0.3f, new Color(0.84f, 0.26f, 0.20f, 0.9f));
        SpawnBlastRing(e.pos, FoeBombBlast * 0.7f, 0.2f, new Color(0.96f, 0.90f, 0.78f, 0.95f));
        SpawnBurst(e.pos, new Color(0.95f, 0.60f, 0.28f), 8, 430f, 8f, true);
        SpawnBurst(e.pos, Paper, 5, 240f, 9f, true);
        shake = Mathf.Max(shake, 8f);
        Play(clipBomb, 0.5f);

        for (int i = 0; i < enemies.Count; i++)
        {
            Actor other = enemies[i];
            if (!other.alive || other.spawn > 0f)
                continue;
            Vector2 d = other.pos - e.pos;
            float dist = d.magnitude;
            if (dist > FoeBombBlast + other.radius)
                continue;
            if (dist > 0.1f)
            {
                float push = Mathf.Lerp(44f, 8f, Mathf.Clamp01(dist / FoeBombBlast));
                other.pos += d / dist * push;
                ClampToArena(ref other.pos, other.radius + 16f);
            }
            HitEnemy(other);
        }
    }

    private void HitEnemy(Actor e)
    {
        if (state != GameState.Playing)
            return;

        e.hp--;
        e.flash = e.kind == 3 ? 0.14f : 0.1f;
        if (e.hp > 0)
        {
            bool heavy = e.kind == 3;
            SpawnBurst(e.pos, Paper, heavy ? 5 : 3, heavy ? 300f : 230f, heavy ? 7f : 5f);
            if (heavy)
                shake = Mathf.Max(shake, 3f);
            Play(clipHit);
            return;
        }

        e.alive = false;
        e.img.gameObject.SetActive(false);

        if (e.boss && e == bossActor)
        {
            bossActor = null;
            SpawnBlastRing(e.pos, e.radius * 1.6f, 0.4f, new Color(1f, 0.72f, 0.30f, 0.9f));
            SpawnBurst(e.pos, BombInk, 16, 520f, 10f, true);
            ShowBanner("BOSS DOWN", BombInk);
            shake = Mathf.Max(shake, 14f);
        }

        bool liveBomb = e.kind == 4;
        if (liveBomb)
            DetonateFoeBomb(e);

        combo++;
        comboTimer = ComboWindow;
        int worth;
        if (e.boss)
            worth = 500 + bossTier * 150;
        else
            worth = e.kind == 1 ? 85 : e.kind == 2 ? 110 : e.kind == 3 ? 175 : e.kind == 4 ? 90 : 55;
        AddScore((worth + Mathf.FloorToInt(heat) * 14) * ComboMultiplier);
        GrantLife();
        shake = Mathf.Max(shake, e.kind == 3 ? 9f : 5f);
        if (!liveBomb)
        {
            SpawnBurst(e.pos, Accent, e.kind == 3 ? 15 : 8, e.kind == 3 ? 440f : 340f, e.kind == 3 ? 10f : 8f);
            Play(clipPop, 0.65f);
        }
    }

    private void UpdateBombs(float dt)
    {
        bombTimer -= dt;
        if (bombTimer <= 0f)
        {
            SpawnBomb();
            bombTimer = Mathf.Max(0.55f, Mathf.Max(0.75f, 3.9f - heat * 0.26f) - Overtime * 0.025f) * UnityEngine.Random.Range(0.7f, 1.4f);
        }

        for (int i = 0; i < bombs.Count; i++)
        {
            Bomb b = bombs[i];
            if (!b.alive)
                continue;

            b.age += dt;
            b.fuse -= dt;

            if (b.friendly)
            {
                b.flight += dt;
                float k = Mathf.Clamp01(b.flight / Mathf.Max(0.01f, b.flightMax));
                float ease = k * k * (3f - 2f * k);
                b.pos = Vector2.Lerp(b.from, b.to, ease);

                float air = Mathf.Sin(k * Mathf.PI);
                float rise = air * b.arc;
                b.bodyRt.anchoredPosition = b.pos + new Vector2(0f, rise);
                b.bodyRt.localRotation = Quaternion.Euler(0f, 0f, b.age * 520f);
                float depth = 1f + 0.10f * air;
                b.bodyRt.localScale = new Vector3(depth, depth, 1f);
                b.body.color = Color.white;

                b.shadowRt.anchoredPosition = b.pos + new Vector2(0f, -b.bodySize * 0.20f);
                float airborneShrink = 1f - 0.35f * air;
                b.shadowRt.sizeDelta = new Vector2(b.bodySize * 0.60f * airborneShrink, b.bodySize * 0.16f * airborneShrink);
                b.shadow.color = new Color(0.05f, 0.07f, 0.05f, 0.34f - 0.20f * air);

                b.spark -= dt;
                if (b.spark <= 0f)
                {
                    b.spark = UnityEngine.Random.Range(0.05f, 0.12f);

                    Vector2 fuse = b.bodyRt.anchoredPosition + Rotate(
                        new Vector2(b.bodySize * 0.15f, b.bodySize * 0.10f), b.age * 520f);
                    SpawnFuseSparkAt(fuse, b.bodySize / 210f);
                }

                if (b.fuse <= 0f)
                    ExplodeBomb(b);
                continue;
            }

            b.pos += b.vel * dt;

            float t = b.age + b.wobble;
            float jitter = Mathf.Sin(t * 13.7f) * 0.7f;
            float hop = Mathf.Abs(Mathf.Sin(t * 4.3f)) * 12f;
            b.bodyRt.anchoredPosition = b.pos + new Vector2(0f, hop);
            b.bodyRt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 3.4f) * 10f + jitter);
            float squash = Mathf.Sin(t * 6.1f) * 0.08f;
            b.bodyRt.localScale = new Vector3(1f + squash, 1f - squash, 1f);
            b.body.color = Color.white;

            float lift = hop / 12f;
            float shrink = 1f - 0.22f * lift;
            b.shadowRt.anchoredPosition = b.pos + new Vector2(0f, -b.bodySize * 0.22f);
            b.shadowRt.sizeDelta = new Vector2(b.bodySize * 0.60f * shrink, b.bodySize * 0.16f * shrink);
            b.shadow.color = new Color(0.05f, 0.07f, 0.05f, 0.38f - 0.16f * lift);

            b.ringRt.anchoredPosition = b.pos;
            b.ringRt.sizeDelta = new Vector2(b.blast * 2f, b.blast * 2f);
            float breathe = 0.5f + 0.5f * Mathf.Sin(t * 2.3f);
            b.ring.color = new Color(0.84f, 0.26f, 0.20f, 0.22f + 0.08f * breathe);

            b.spark -= dt;
            if (b.spark <= 0f)
            {
                b.spark = UnityEngine.Random.Range(0.07f, 0.19f);
                SpawnFuseSpark(new Vector2(b.pos.x, b.pos.y + 4f));
            }

            if (b.fuse <= 0f)
                ExplodeBomb(b);
        }
    }

    private void SpawnBomb()
    {
        Bomb b = FreeBomb();
        if (b == null)
            return;

        bool fromLeft = UnityEngine.Random.value < 0.5f;
        float y = UnityEngine.Random.Range(-ArenaH * 0.5f + 110f, ArenaH * 0.5f - 110f);
        float speed = 230f + heat * 16f;

        float travel = UnityEngine.Random.Range(ArenaW * 0.28f, ArenaW * 0.72f);

        b.pos = new Vector2(fromLeft ? -ArenaW * 0.5f - 34f : ArenaW * 0.5f + 34f, y);
        b.vel = new Vector2(fromLeft ? speed : -speed, 0f);
        b.fuse = travel / speed * UnityEngine.Random.Range(0.88f, 1.12f);
        b.blast = 132f;
        b.wobble = UnityEngine.Random.Range(0f, 100f);
        b.spark = 0f;
        b.friendly = false;
        b.bodySize = 210f;
        b.flight = 0f;
        b.flightMax = 0f;
        b.arc = 0f;
        b.from = b.pos;
        b.to = b.pos;
        b.alive = true;
        ActivateBomb(b);
    }

    private void SpawnSideBomb(int side, int index, int count)
    {
        Bomb b = FreeBomb();
        if (b == null)
            return;

        float t = (index + 0.5f) / Mathf.Max(1f, count);
        float y = Mathf.Lerp(-ArenaH * 0.5f + 120f, ArenaH * 0.5f - 120f, t) + UnityEngine.Random.Range(-45f, 45f);

        b.pos = new Vector2(side * (ArenaW * 0.5f + 40f), y);
        b.vel = new Vector2(-side * UnityEngine.Random.Range(360f, 510f), 0f);
        b.fuse = UnityEngine.Random.Range(0.62f, 1.25f);
        b.blast = 132f;
        b.wobble = UnityEngine.Random.Range(0f, 100f);
        b.spark = 0f;
        b.friendly = false;
        b.bodySize = 210f;
        b.flight = 0f;
        b.flightMax = 0f;
        b.arc = 0f;
        b.from = b.pos;
        b.to = b.pos;
        b.alive = true;
        ActivateBomb(b);
    }

    private Bomb FreeBomb()
    {
        for (int i = 0; i < bombs.Count; i++)
        {
            if (!bombs[i].alive)
                return bombs[i];
        }
        return null;
    }

    private bool ThrowBomb(Vector2 target)
    {
        int active = 0;
        for (int i = 0; i < bombs.Count; i++)
        {
            if (bombs[i].alive && bombs[i].friendly)
                active++;
        }
        if (active >= MaxPlayerBombs)
            return false;

        Bomb b = FreeBomb();
        if (b == null)
            return false;

        Vector2 to = BombTarget(target);
        float dist = (to - playerPos).magnitude;

        b.friendly = true;
        b.bodySize = 100f;

        b.from = playerPos + Rotate(new Vector2(BombHandX, BombHandY), poseDeg);
        b.to = to;
        b.pos = b.from;
        b.vel = Vector2.zero;
        b.flight = 0f;
        b.flightMax = Mathf.Lerp(0.34f, 0.62f, Mathf.InverseLerp(90f, 900f, dist));
        b.fuse = b.flightMax;
        b.arc = Mathf.Lerp(62f, 112f, Mathf.InverseLerp(90f, 900f, dist));
        b.blast = BombBlast;
        b.wobble = UnityEngine.Random.Range(0f, 100f);
        b.spark = 0f;
        b.age = 0f;
        b.alive = true;
        ActivateBomb(b);

        SpawnBurst(b.from, new Color(Paper.r, Paper.g, Paper.b, 0.55f), 3, 90f, 4f);
        return true;
    }

    private void ActivateBomb(Bomb b)
    {
        b.body.sprite = b.friendly ? bombSteelSprite : bombSprite;
        b.bodyRt.sizeDelta = new Vector2(b.bodySize, b.bodySize);
        b.bodyRt.anchoredPosition = b.pos;
        b.bodyRt.localRotation = Quaternion.identity;
        b.bodyRt.localScale = Vector3.one;
        b.body.color = Color.white;
        b.spark = UnityEngine.Random.Range(0f, 0.12f);
        b.age = 0f;
        b.flight = 0f;
        b.shadowRt.sizeDelta = new Vector2(b.bodySize * 0.60f, b.bodySize * 0.16f);
        b.shadowRt.anchoredPosition = b.pos + new Vector2(0f, -b.bodySize * 0.22f);
        b.shadow.color = new Color(0.05f, 0.07f, 0.05f, 0.38f);
        b.body.gameObject.SetActive(true);
        b.shadow.gameObject.SetActive(true);
        b.ringRt.sizeDelta = new Vector2(b.blast * 2f, b.blast * 2f);
        b.ringRt.anchoredPosition = b.friendly ? b.to : b.pos;
        b.ring.gameObject.SetActive(!b.friendly);
    }

    private void ExplodeBomb(Bomb b)
    {
        bool friendly = b.friendly;
        b.alive = false;
        b.body.gameObject.SetActive(false);
        b.ring.gameObject.SetActive(false);
        b.shadow.gameObject.SetActive(false);

        Color ringA = friendly ? new Color(1f, 0.72f, 0.30f, 0.9f) : new Color(0.84f, 0.26f, 0.20f, 0.9f);
        SpawnBlastRing(b.pos, b.blast * 1.18f, 0.34f, ringA);
        SpawnBlastRing(b.pos, b.blast * 0.80f, 0.22f, new Color(0.96f, 0.90f, 0.78f, 0.95f));
        SpawnBurst(b.pos, friendly ? new Color(1f, 0.68f, 0.26f) : new Color(0.95f, 0.60f, 0.28f), 9, 500f, 8f, true);
        SpawnBurst(b.pos, Paper, 6, 260f, 9f, true);
        SpawnBurst(b.pos, new Color(0.16f, 0.13f, 0.13f, 0.85f), 4, 150f, 12f, true);
        shake = Mathf.Max(shake, friendly ? 10f : 12f);
        Play(clipBomb, 0.75f);

        if (friendly)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Actor e = enemies[i];
                if (!e.alive || e.spawn > 0f)
                    continue;

                Vector2 d = e.pos - b.pos;
                float dist = d.magnitude;
                if (dist > b.blast + e.radius)
                    continue;

                if (dist > 0.1f)
                {
                    float push = Mathf.Lerp(54f, 10f, Mathf.Clamp01(dist / Mathf.Max(1f, b.blast)));
                    e.pos += d / dist * push;
                    ClampToArena(ref e.pos, e.radius + 16f);
                }
                HitEnemy(e);
            }
        }
        else if ((b.pos - playerPos).magnitude < b.blast + PlayerRadius * 0.5f)
        {
            HitPlayer();
        }
    }

    private void SpawnBlastRing(Vector2 pos, float size, float life, Color color)
    {
        Fx f = SpawnFxIn(fxRing, pos, Vector2.zero, life, size, color, 0f);
        if (f == null)
            return;
        f.img.sprite = blastRingSprite;
        f.img.color = color;
        f.grow = 1f;
        f.round = true;
        f.rt.sizeDelta = new Vector2(size * 0.5f, size * 0.5f);
    }

    private void SpawnFuseSparkAt(Vector2 pos, float scale)
    {
        scale = Mathf.Max(0.45f, scale);
        Fx f = SpawnFxTop(pos, new Vector2(UnityEngine.Random.Range(-40f, 40f) * scale, UnityEngine.Random.Range(30f, 100f) * scale),
            0.18f, UnityEngine.Random.Range(5f, 11f) * Mathf.Max(0.7f, scale),
            new Color(0.98f, 0.72f, 0.30f, 0.95f), 2.4f);
        if (f != null)
            f.rt.sizeDelta = new Vector2(Mathf.Max(2f, 4f * scale), UnityEngine.Random.Range(4f, 8f) * scale);
    }

    private void SpawnFuseSpark(Vector2 pos, float scale = 1f)
    {
        scale = Mathf.Max(0.45f, scale);
        Vector2 p = pos + new Vector2(UnityEngine.Random.Range(24f, 44f) * scale, UnityEngine.Random.Range(44f, 64f) * scale);
        SpawnFuseSparkAt(p, scale);
    }

    private void UpdateShots(float dt)
    {
        for (int i = 0; i < shots.Count; i++)
        {
            Shot s = shots[i];
            if (!s.alive)
                continue;

            s.pos += s.vel * dt;
            s.life -= dt;
            s.rt.anchoredPosition = s.pos;

            if (s.life <= 0f || Mathf.Abs(s.pos.x) > ArenaW * 0.5f || Mathf.Abs(s.pos.y) > ArenaH * 0.5f)
            {
                s.alive = false;
                s.img.gameObject.SetActive(false);
                continue;
            }

            if (s.enemy)
            {
                if ((s.pos - playerPos).magnitude < s.radius + PlayerRadius)
                {
                    s.alive = false;
                    s.img.gameObject.SetActive(false);
                    HitPlayer();
                }
            }
            else
            {
                for (int j = 0; j < enemies.Count; j++)
                {
                    Actor e = enemies[j];
                    if (!e.alive || e.spawn > 0f)
                        continue;
                    if ((s.pos - e.pos).magnitude < s.radius + e.radius)
                    {
                        s.alive = false;
                        s.img.gameObject.SetActive(false);
                        HitEnemy(e);
                        break;
                    }
                }
            }
        }
    }

    private void UpdateFx(float dt)
    {
        UpdateFxPool(fx, dt);
        UpdateFxPool(fxTop, dt);
        UpdateFxPool(fxRing, dt);
    }

    private void UpdateFxPool(List<Fx> pool, float dt)
    {
        for (int i = 0; i < pool.Count; i++)
        {
            Fx f = pool[i];
            if (!f.alive)
                continue;

            f.life -= dt;
            if (f.life <= 0f)
            {
                f.alive = false;
                f.img.gameObject.SetActive(false);
                continue;
            }

            f.pos += f.vel * dt;
            if (f.drag > 0f)
                f.vel *= 1f - Mathf.Clamp01(f.drag * dt);
            f.rt.anchoredPosition = f.pos;

            float k = Mathf.Clamp01(f.life / Mathf.Max(0.001f, f.max));
            if (f.grow > 0f)
            {
                float sc = 0.5f + (1f - k) * 1.2f;
                f.rt.sizeDelta = f.round
                    ? new Vector2(f.size * sc, f.size * sc)
                    : new Vector2(f.size * 0.36f * sc, f.size * sc);
            }
            Color c = f.color;
            c.a *= f.stepped ? Mathf.Ceil(k * 3f) / 3f : k;
            f.img.color = c;
        }
    }

    private void HitPlayer()
    {
        if (state != GameState.Playing || invuln > 0f)
            return;

        lives--;
        combo = 0;
        comboTimer = 0f;
        lifeFlashIndex = lives;
        lifeFlash = 0.5f;
        lifeFlashGained = false;
        invuln = 1.25f;
        shake = 18f;
        Play(clipHurt);
        SpawnBurst(playerPos, Accent, 14, 420f, 8f);

        for (int i = 0; i < enemies.Count; i++)
        {
            Actor e = enemies[i];
            if (!e.alive)
                continue;
            Vector2 d = e.pos - playerPos;
            float dist = d.magnitude;
            if (dist < 360f && dist > 0.01f)
                e.pos += d / dist * (360f - dist) * 0.7f;
        }

        UpdateHud();
        if (lives <= 0)
            Die();
    }

    private void Die()
    {
        state = GameState.Dead;
        deadTimer = 0f;
        bool record = score > best;
        best = Mathf.Max(best, score);
        if (!bombUnlocked && best >= BombUnlockScore)
        {
            bombUnlocked = true;
            PlayerPrefs.SetInt("CrankBomb", 1);
        }
        PlayerPrefs.SetInt("CrankBest", best);
        PlayerPrefs.Save();
        deadScore.Set(FormatScore(score));
        deadBestTime.Set("BEST " + FormatScore(best) + "   TIME " + Clock(runTime));
        deadNewBest.gameObject.SetActive(record);
        if (bombAimRing != null)
            bombAimRing.gameObject.SetActive(false);
        ClearRunActors();
        deathRoot.gameObject.SetActive(true);
        reticle.gameObject.SetActive(false);
        playerImg.gameObject.SetActive(false);
        bannerRoot.gameObject.SetActive(false);
        hudRoot.gameObject.SetActive(false);
        sandTimer = 0f;
        warnActive = 0f;
        shake = 0f;
        flashImg.gameObject.SetActive(false);
        warnLabel.Set("");
        for (int i = 0; i < bombs.Count; i++)
        {
            bombs[i].alive = false;
            bombs[i].body.gameObject.SetActive(false);
            bombs[i].ring.gameObject.SetActive(false);
            bombs[i].shadow.gameObject.SetActive(false);
        }
        bossActor = null;
        if (bossBar != null)
            bossBar.gameObject.SetActive(false);
        Play(clipOver);
    }

    private void SpawnShot(Vector2 pos, Vector2 vel, bool enemy)
    {
        Shot s = null;
        for (int i = 0; i < shots.Count; i++)
        {
            if (!shots[i].alive)
            {
                s = shots[i];
                break;
            }
        }
        if (s == null)
            return;

        s.alive = true;
        s.enemy = enemy;
        s.pos = pos;
        s.vel = vel;
        s.life = enemy ? 4f : 1.4f;
        s.radius = enemy ? 7f : 6f;
        s.img.sprite = enemy ? enemyBulletSprite : bulletSprite;
        s.img.color = Color.white;
        s.rt.sizeDelta = enemy ? new Vector2(15f, 15f) : new Vector2(14f, 38f);
        s.rt.anchoredPosition = pos;
        float deg = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
        s.rt.localRotation = Quaternion.Euler(0f, 0f, deg - 90f);
        s.img.gameObject.SetActive(true);
    }

    private Fx SpawnFx(Vector2 pos, Vector2 vel, float life, float size, Color color, float drag)
    {
        return SpawnFxIn(fx, pos, vel, life, size, color, drag);
    }

    private Fx SpawnFxTop(Vector2 pos, Vector2 vel, float life, float size, Color color, float drag)
    {
        return SpawnFxIn(fxTop, pos, vel, life, size, color, drag);
    }

    private Fx SpawnFxIn(List<Fx> pool, Vector2 pos, Vector2 vel, float life, float size, Color color, float drag)
    {
        for (int i = 0; i < pool.Count; i++)
        {
            Fx f = pool[i];
            if (f.alive)
                continue;
            f.alive = true;
            f.pos = pos;
            f.vel = vel;
            f.life = life;
            f.max = life;
            f.size = size;
            f.drag = drag;
            f.grow = 0f;
            f.round = false;
            f.stepped = false;
            f.color = color;
            f.img.sprite = sparkSprite;
            f.img.preserveAspect = false;
            f.img.color = color;
            f.rt.sizeDelta = new Vector2(Mathf.Max(2f, size * 0.36f), size);
            f.rt.localScale = Vector3.one;
            f.rt.anchoredPosition = pos;

            float deg = vel.sqrMagnitude > 4f ? Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg - 90f : 0f;
            f.rt.localRotation = Quaternion.Euler(0f, 0f, deg);
            f.img.gameObject.SetActive(true);
            return f;
        }
        return null;
    }

    private void SpawnBurst(Vector2 pos, Color color, int count, float speed, float size, bool top = false)
    {
        for (int i = 0; i < count; i++)
        {
            float ang = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            Vector2 vel = dir * speed * UnityEngine.Random.Range(0.4f, 1f);
            float life = UnityEngine.Random.Range(0.18f, 0.42f);
            float fsize = size * UnityEngine.Random.Range(0.5f, 1f);
            if (top)
                SpawnFxTop(pos, vel, life, fsize, color, 3.2f);
            else
                SpawnFx(pos, vel, life, fsize, color, 3.2f);
        }
    }

    private int CountAlive()
    {
        int n = 0;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].alive)
                n++;
        }
        return n;
    }

    private Vector2 MouseField()
    {
        Vector2 local;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(fieldRect, Input.mousePosition, null, out local))
            return local;
        return Vector2.zero;
    }

    private static void ClampToArena(ref Vector2 p, float margin)
    {
        float hw = ArenaW * 0.5f - margin;
        float hh = ArenaH * 0.5f - margin;
        p.x = Mathf.Clamp(p.x, -hw, hw);
        p.y = Mathf.Clamp(p.y, -hh, hh);
    }

    private static Vector2 ClampToBounds(Vector2 p, float margin)
    {
        float hw = ArenaW * 0.5f - margin;
        float hh = ArenaH * 0.5f - margin;
        return new Vector2(Mathf.Clamp(p.x, -hw, hw), Mathf.Clamp(p.y, -hh, hh));
    }

    private static Vector2 BombTarget(Vector2 cursor)
    {
        return ClampToBounds(cursor, 70f);
    }

    private static Vector2 Rotate(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float c = Mathf.Cos(rad);
        float s = Mathf.Sin(rad);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }
}
