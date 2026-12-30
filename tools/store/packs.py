"""Creates the four purchases of Namoos in App Store Connect. Safe to run again: existing items are kept.
Usage: packs.py check | create   (keys come from the environment, never from this file)"""
import base64, os, re, sys, time
import jwt, requests

BUNDLE = "com.ghaithaljonidi.namoos"
APP = os.environ.get("APP_ID", "")  # the Apple ID of the app; found from BUNDLE when empty
PACKS = [  # prices approved by Ghaith on 2026-12-30, US dollars
    ("namoos_full", "Full Version", "All hunting grounds and gold gear, no forced ads", "النسخة الكاملة", "كل المقانيص وعدة ذهبية وبدون إعلانات إجبارية", "9.99", "NON_CONSUMABLE"),
    ("namoos_coins_500", "500 Coins", "500 coins for falcons and cars", "500 عملة", "500 عملة للصقور والسيارات", "0.99", "CONSUMABLE"),
    ("namoos_coins_2000", "2000 Coins", "2000 coins for falcons and cars", "2000 عملة", "2000 عملة للصقور والسيارات", "2.99", "CONSUMABLE"),
    ("namoos_coins_5000", "5000 Coins", "5000 coins for falcons and cars", "5000 عملة", "5000 عملة للصقور والسيارات", "6.99", "CONSUMABLE"),
]
BASE = os.environ.get("BASE", "USA")  # prices are in the money of this country, the nearest Apple price is used
NOTE = "Shop: tap the gold button beside the coins. A multiplication question for a parent comes before every purchase. The full version is restored with the restore button in the same page. Everything can also be earned by playing."
HOST = "https://api.appstoreconnect.apple.com"

def key():
    k = os.environ["P8"].replace("\\n", "\n").strip()
    if "BEGIN PRIVATE KEY" not in k:
        k = base64.b64decode(k).decode()
    return "\n".join(x.strip() for x in k.splitlines() if x.strip()) + "\n"

def call(method, path, body=None, ok404=False):
    tok = jwt.encode({"iss": os.environ["ISSUER"], "exp": int(time.time()) + 600, "aud": "appstoreconnect-v1"},
                     key(), algorithm="ES256", headers={"kid": os.environ["KEY_ID"]})
    r = requests.request(method, path if path.startswith("http") else HOST + path, json=body,
                         headers={"Authorization": "Bearer " + tok}, timeout=60)
    if ok404 and r.status_code == 404:
        return None
    if r.status_code >= 400:
        for e in r.json().get("errors", []):
            print("::error::", method, re.sub(r"\?.*", "", path), e.get("status"), e.get("code"), e.get("detail"))
        sys.exit(1)
    return r.json() if r.text else {}

def pages(path):
    while path:
        j = call("GET", path)
        yield from j["data"]
        path = j.get("links", {}).get("next")

def rel(t, i):
    return {"data": {"type": t, "id": i}}

def find_app(create=False):
    """The Apple ID of the game. Registers the bundle ID first if it is new; the app record itself is made by hand on the website."""
    a = [x for x in pages(f"/v1/apps?filter[bundleId]={BUNDLE}&limit=20") if x["attributes"]["bundleId"] == BUNDLE]
    if a: return a[0]["id"]
    b = [x for x in pages(f"/v1/bundleIds?filter[identifier]={BUNDLE}&limit=200") if x["attributes"]["identifier"] == BUNDLE]
    if not b and create:
        call("POST", "/v1/bundleIds", {"data": {"type": "bundleIds", "attributes": {"identifier": BUNDLE, "name": "Namoos", "platform": "IOS"}}})
        b = [1]
    print("bundle ID:", "registered" if b else "missing"); print("::error::the app is not in App Store Connect yet"); sys.exit(1)

def main(create):
    global APP
    APP = APP or find_app(create)
    app = call("GET", f"/v1/apps/{APP}")["data"]["attributes"]
    print("app:", app["name"], app["bundleId"])
    assert app["bundleId"] == "com.ghaithaljonidi.namoos"
    have = {x["attributes"]["productId"]: x for x in pages(f"/v1/apps/{APP}/inAppPurchasesV2?limit=200")}
    for pid, name, desc, name_ar, desc_ar, want, kind in PACKS:
        it = have.get(pid)
        if not it:
            if not create:
                print(pid, "missing"); continue
            it = call("POST", "/v2/inAppPurchases", {"data": {"type": "inAppPurchases", "attributes": {
                "name": name, "productId": pid, "inAppPurchaseType": kind, "reviewNote": NOTE},
                "relationships": {"app": rel("apps", APP)}}})["data"]
            print(pid, "created")
        i = it["id"]
        if create:
            locs = [x["attributes"]["locale"] for x in pages(f"/v2/inAppPurchases/{i}/inAppPurchaseLocalizations")]
            for loc, n, d in (("en-US", name, desc), ("ar-SA", name_ar, desc_ar)):
                if loc in locs: continue
                call("POST", "/v1/inAppPurchaseLocalizations", {"data": {"type": "inAppPurchaseLocalizations",
                    "attributes": {"locale": loc, "name": n, "description": d},
                    "relationships": {"inAppPurchaseV2": rel("inAppPurchases", i)}}})
            if not call("GET", f"/v2/inAppPurchases/{i}/inAppPurchaseAvailability", ok404=True):
                terr = [{"type": "territories", "id": t["id"]} for t in pages("/v1/territories?limit=200")]
                call("POST", "/v1/inAppPurchaseAvailabilities", {"data": {"type": "inAppPurchaseAvailabilities",
                    "attributes": {"availableInNewTerritories": True},
                    "relationships": {"inAppPurchase": rel("inAppPurchases", i), "availableTerritories": {"data": terr}}}})
            if price(i) is None:
                pts = [(abs(float(p["attributes"]["customerPrice"]) - float(want)), p["id"], p["attributes"]["customerPrice"]) for p in pages(f"/v2/inAppPurchases/{i}/pricePoints?filter[territory]={BASE}&limit=200")]
                assert pts, "no prices for " + BASE
                pt = [min(pts)[1]]; print(pid, "price", min(pts)[2], BASE)
                call("POST", "/v1/inAppPurchasePriceSchedules", {"data": {"type": "inAppPurchasePriceSchedules",
                    "relationships": {"inAppPurchase": rel("inAppPurchases", i), "baseTerritory": rel("territories", BASE),
                                      "manualPrices": {"data": [{"type": "inAppPurchasePrices", "id": "${p}"}]}}},
                    "included": [{"type": "inAppPurchasePrices", "id": "${p}", "attributes": {"startDate": None},
                                  "relationships": {"inAppPurchaseV2": rel("inAppPurchases", i),
                                                    "inAppPurchasePricePoint": rel("inAppPurchasePricePoints", pt[0])}}]})
        st = call("GET", f"/v2/inAppPurchases/{i}")["data"]["attributes"]
        print(pid, "|", st["name"], "|", st["inAppPurchaseType"], "|", st["state"], "|", BASE, price(i))

def price(i):
    s = call("GET", f"/v2/inAppPurchases/{i}/iapPriceSchedule", ok404=True)
    if not s or not s.get("data"):
        return None
    j = call("GET", f"/v1/inAppPurchasePriceSchedules/{s['data']['id']}/manualPrices?include=inAppPurchasePricePoint&filter[territory]={BASE}", ok404=True)
    pts = [x["attributes"]["customerPrice"] for x in (j or {}).get("included", []) if x["type"] == "inAppPurchasePricePoints"]
    return pts[0] if pts else None

if __name__ == "__main__":
    main(sys.argv[1:] == ["create"])
