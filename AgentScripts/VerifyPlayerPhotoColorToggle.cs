using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

int points = PlayerPrefs.GetInt("Points", 1000);
int colorUnlock = PlayerPrefs.GetInt("ColorUnlockedPermanent", 0);
int colorPref = PlayerPrefs.GetInt("ColorModePreferred", 1);

await Wait.Until(() => SceneManager.GetActiveScene().name == "MainMenu" || SceneManager.GetActiveScene().name == "PoliceStation", timeoutMs: 15000, because: "play mode scene");

if (SceneManager.GetActiveScene().name != "PoliceStation")
{
    SceneManager.LoadScene("PoliceStation");
    await Wait.Until(() => SceneManager.GetActiveScene().name == "PoliceStation" && GameObject.Find("PlayerPhoto") != null, timeoutMs: 15000, because: "PoliceStation PlayerPhoto");
}

await Wait.Until(() => CareerPoints.instance != null, timeoutMs: 5000, because: "CareerPoints");

var photoGo = GameObject.Find("PlayerPhoto");
var image = photoGo.GetComponent<Image>();
var toggle = photoGo.GetComponent<PlayerPhotoColorToggle>();
if (toggle == null)
    return "FAIL: PlayerPhotoColorToggle missing";

var cp = CareerPoints.instance;
bool startedUnlocked = cp.ColorUnlocked;
string before = image.sprite != null ? image.sprite.name : "null";

cp.SetPoints(1000);
cp.SetColorUnlocked(false);
cp.SetColorModePreferred(true);
toggle.Refresh();
string lockedSprite = image.sprite != null ? image.sprite.name : "null";
bool lockedActive = cp.ColorModeActive;

cp.SetPoints(30000);
cp.SetColorUnlocked(true);
cp.SetColorModePreferred(true);
toggle.Refresh();
string unlockedSprite = image.sprite != null ? image.sprite.name : "null";
bool unlockedActive = cp.ColorModeActive;

cp.ToggleColorMode();
toggle.Refresh();
string toggledBwSprite = image.sprite != null ? image.sprite.name : "null";
bool toggledBwActive = cp.ColorModeActive;

cp.ToggleColorMode();
toggle.Refresh();
string toggledColorSprite = image.sprite != null ? image.sprite.name : "null";
bool toggledColorActive = cp.ColorModeActive;

cp.SetPoints(points);
cp.SetColorUnlocked(colorUnlock == 1);
cp.SetColorModePreferred(colorPref == 1);

bool pass = lockedSprite.Contains("mickeyFace")
    && !lockedActive
    && unlockedSprite.Contains("MouseNChaseIconAndroid")
    && unlockedActive
    && toggledBwSprite.Contains("mickeyFace")
    && !toggledBwActive
    && toggledColorSprite.Contains("MouseNChaseIconAndroid")
    && toggledColorActive;

return (pass ? "PASS" : "FAIL")
    + " startedUnlocked=" + startedUnlocked
    + " before=" + before
    + " locked=" + lockedSprite + "/" + lockedActive
    + " unlocked=" + unlockedSprite + "/" + unlockedActive
    + " bw=" + toggledBwSprite + "/" + toggledBwActive
    + " color=" + toggledColorSprite + "/" + toggledColorActive
    + " raycast=" + image.raycastTarget;
