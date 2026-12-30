using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

var photoGo = GameObject.Find("PlayerPhoto");
if (photoGo == null)
    return "FAIL: PlayerPhoto missing in " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

var toggle = photoGo.GetComponent<PlayerPhotoColorToggle>();
var image = photoGo.GetComponent<Image>();
var cp = CareerPoints.instance;
if (toggle == null || cp == null)
    return "FAIL: missing toggle or CareerPoints";

int points = PlayerPrefs.GetInt("Points", 1000);
int colorUnlock = PlayerPrefs.GetInt("ColorUnlockedPermanent", 0);
int colorPref = PlayerPrefs.GetInt("ColorModePreferred", 1);

cp.SetPoints(30000);
cp.SetColorUnlocked(true);
cp.SetColorModePreferred(true);
toggle.Refresh();

var eventData = new PointerEventData(EventSystem.current);
toggle.OnPointerClick(eventData);
string afterClickBw = image.sprite != null ? image.sprite.name : "null";
bool bwActive = cp.ColorModeActive;

toggle.OnPointerClick(eventData);
string afterClickColor = image.sprite != null ? image.sprite.name : "null";
bool colorActive = cp.ColorModeActive;

cp.SetPoints(points);
cp.SetColorUnlocked(colorUnlock == 1);
cp.SetColorModePreferred(colorPref == 1);
toggle.Refresh();

bool pass = afterClickBw.Contains("mickeyFace") && !bwActive
    && afterClickColor.Contains("MouseNChaseIconAndroid") && colorActive;

return (pass ? "PASS" : "FAIL")
    + " clickBw=" + afterClickBw + "/" + bwActive
    + " clickColor=" + afterClickColor + "/" + colorActive
    + " restoredSprite=" + (image.sprite != null ? image.sprite.name : "null");
