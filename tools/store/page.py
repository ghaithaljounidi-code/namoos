"""Fills the App Store page of Namoos through the App Store Connect API. Sends for review only in the mode submit, on Ghaith's order.
Usage: store_listing.py check | fill | shots | build <number> | submit yes"""
import hashlib, json, os, sys, glob
import requests
from packs import call, pages, rel, find_app
APP = find_app()

VERSION = "1.0.0"
SITE = "https://namoos-support.digtialsolutionqa.cloud"
PRIVACY = SITE + "/privacy.html"
D = json.load(open(os.path.join(os.path.dirname(__file__), "listing.json"), encoding="utf-8"))

def version():
    vs = list(pages(f"/v1/apps/{APP}/appStoreVersions?filter[platform]=IOS&limit=20"))
    for v in vs:
        print("version", v["attributes"]["versionString"], v["attributes"]["appStoreState"])
    ed = [v for v in vs if v["attributes"]["appStoreState"] in ("PREPARE_FOR_SUBMISSION", "DEVELOPER_REJECTED", "REJECTED", "METADATA_REJECTED")]
    return ed[0] if ed else None

def info():
    return next(i for i in pages(f"/v1/apps/{APP}/appInfos") if i["attributes"].get("appStoreState") not in ("READY_FOR_SALE", "REPLACED_WITH_NEW_VERSION"))

def patch(t, i, a=None, r=None):
    d = {"type": t, "id": i}
    if a: d["attributes"] = a
    if r: d["relationships"] = r
    return call("PATCH", f"/v1/{t}/{i}", {"data": d})

def check():
    v = version()
    i = info()
    print("info", i["attributes"])
    for l in pages(f"/v1/appInfos/{i['id']}/appInfoLocalizations"): print("infoLoc", l["attributes"])
    if v:
        for l in pages(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations"):
            a = l["attributes"]; print("loc", {k: (x[:60] if isinstance(x, str) else x) for k, x in a.items()})
            for s in pages(f"/v1/appStoreVersionLocalizations/{l['id']}/appScreenshotSets"): print("  shots", s["attributes"]["screenshotDisplayType"])
    ar = call("GET", f"/v1/appInfos/{i['id']}/ageRatingDeclaration", ok404=True)
    print("age", ar and ar["data"]["attributes"])
    for b in call("GET", f"/v1/builds?filter[app]={APP}&limit=10&sort=-uploadedDate&include=preReleaseVersion")["data"]:
        print("build", b["attributes"]["version"], b["attributes"]["processingState"], b["attributes"]["uploadedDate"])

def fill():
    v = version()
    if not v:
        sys.exit("no editable version")
    if v["attributes"]["versionString"] != VERSION:
        patch("appStoreVersions", v["id"], {"versionString": VERSION})
    patch("appStoreVersions", v["id"], {"copyright": "2026 Ghaith Aljonidi", "releaseType": "AFTER_APPROVAL"})
    locs = list(pages(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations"))
    for lang, loc in (("ar", "ar-SA"), ("en", "en-US")):
        t = D[lang]; a = {"description": t["description"], "keywords": t["keywords"], "supportUrl": SITE + "/", "promotionalText": t["promo"]}
        have = [l for l in locs if l["attributes"]["locale"].startswith(lang)]
        for l in have: patch("appStoreVersionLocalizations", l["id"], a)
        if not have: call("POST", "/v1/appStoreVersionLocalizations", {"data": {"type": "appStoreVersionLocalizations", "attributes": {"locale": loc, **a}, "relationships": {"appStoreVersion": rel("appStoreVersions", v["id"])}}})
    i = info()
    il = list(pages(f"/v1/appInfos/{i['id']}/appInfoLocalizations"))
    for lang, loc in (("ar", "ar-SA"), ("en", "en-US")):
        t = D[lang]; a = {"name": t["name"], "subtitle": t["subtitle"], "privacyPolicyUrl": PRIVACY}
        have = [l for l in il if l["attributes"]["locale"].startswith(lang)]
        for l in have: patch("appInfoLocalizations", l["id"], a)
        if not have: call("POST", "/v1/appInfoLocalizations", {"data": {"type": "appInfoLocalizations", "attributes": {"locale": loc, **a}, "relationships": {"appInfo": rel("appInfos", i["id"])}}})
    patch("appInfos", i["id"], None, {"primaryCategory": rel("appCategories", "GAMES"), "primarySubcategoryOne": rel("appCategories", "GAMES_RACING"), "primarySubcategoryTwo": rel("appCategories", "GAMES_SIMULATION")})
    ar = call("GET", f"/v1/appInfos/{i['id']}/ageRatingDeclaration")["data"]
    vals = {}
    for k, x in ar["attributes"].items():
        if k in D["age"]: vals[k] = D["age"][k]
    print("age values", vals)
    patch("ageRatingDeclarations", ar["id"], vals)
    rd = call("GET", f"/v1/appStoreVersions/{v['id']}/appStoreReviewDetail", ok404=True)
    r = {"demoAccountRequired": False, "notes": D["review_notes"]}  # the contact is kept on the website only: this repository is public
    if rd and rd.get("data"): patch("appStoreReviewDetails", rd["data"]["id"], r)
    else: call("POST", "/v1/appStoreReviewDetails", {"data": {"type": "appStoreReviewDetails", "attributes": r, "relationships": {"appStoreVersion": rel("appStoreVersions", v["id"])}}})
    print("filled")

def upload(kind, attr, rels, path):
    b = open(path, "rb").read()
    x = call("POST", f"/v1/{kind}", {"data": {"type": kind, "attributes": {"fileName": os.path.basename(path), "fileSize": len(b), **attr}, "relationships": rels}})["data"]
    for o in x["attributes"]["uploadOperations"]:
        requests.request(o["method"], o["url"], data=b[o["offset"]:o["offset"] + o["length"]], headers={h["name"]: h["value"] for h in o["requestHeaders"]}, timeout=120).raise_for_status()
    patch(kind, x["id"], {"uploaded": True, "sourceFileChecksum": hashlib.md5(b).hexdigest()})
    print("uploaded", path)

def shots():
    v = version()
    for l in pages(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations"):
        for typ, where in (("APP_IPHONE_67", "store/screenshots/apple67/*.jpg"), ("APP_IPHONE_61", "store/screenshots/*.jpg")):
            for s in list(pages(f"/v1/appStoreVersionLocalizations/{l['id']}/appScreenshotSets")):
                if s["attributes"]["screenshotDisplayType"] == typ: call("DELETE", f"/v1/appScreenshotSets/{s['id']}")
            st = call("POST", "/v1/appScreenshotSets", {"data": {"type": "appScreenshotSets", "attributes": {"screenshotDisplayType": typ}, "relationships": {"appStoreVersionLocalization": rel("appStoreVersionLocalizations", l["id"])}}})["data"]
            for f in sorted(glob.glob(where)): upload("appScreenshots", {}, {"appScreenshotSet": rel("appScreenshotSets", st["id"])}, f)

def iap_shots():
    for x in pages(f"/v1/apps/{APP}/inAppPurchasesV2?limit=200"):
        if (call("GET", f"/v2/inAppPurchases/{x['id']}/appStoreReviewScreenshot", ok404=True) or {}).get("data"): continue
        upload("inAppPurchaseAppStoreReviewScreenshots", {}, {"inAppPurchaseV2": rel("inAppPurchases", x["id"])}, "store/screenshots/iap/shop.jpg")
    for x in pages(f"/v1/apps/{APP}/inAppPurchasesV2?limit=200"): print(x["attributes"]["productId"], x["attributes"]["state"])

def terms():
    """Free download, every country except mainland China, and no third-party content. China is left out: a game with purchases needs a licence there."""
    patch("apps", APP, {"contentRightsDeclaration": "DOES_NOT_USE_THIRD_PARTY_CONTENT"})
    pt = next(p for p in pages(f"/v1/apps/{APP}/appPricePoints?filter[territory]=USA&limit=200") if float(p["attributes"]["customerPrice"]) == 0)
    call("POST", "/v1/appPriceSchedules", {"data": {"type": "appPriceSchedules", "relationships": {"app": rel("apps", APP), "baseTerritory": rel("territories", "USA"),
         "manualPrices": {"data": [{"type": "appPrices", "id": "${p}"}]}}},
         "included": [{"type": "appPrices", "id": "${p}", "attributes": {"startDate": None}, "relationships": {"appPricePoint": rel("appPricePoints", pt["id"])}}]})
    print("price: free")
    if not call("GET", f"/v1/apps/{APP}/appAvailabilityV2", ok404=True):
        t = [x["id"] for x in pages("/v1/territories?limit=200")]
        call("POST", "/v2/appAvailabilities", {"data": {"type": "appAvailabilities", "attributes": {"availableInNewTerritories": True}, "relationships": {"app": rel("apps", APP),
             "territoryAvailabilities": {"data": [{"type": "territoryAvailabilities", "id": "${%s}" % x} for x in t]}}},
             "included": [{"type": "territoryAvailabilities", "id": "${%s}" % x, "attributes": {"available": x != "CHN"}, "relationships": {"territory": rel("territories", x)}} for x in t]})
        print("countries:", len(t) - 1, "without CHN")
    print(call("GET", f"/v1/apps/{APP}")["data"]["attributes"]["contentRightsDeclaration"])

def testers():
    """The internal testers of Turbix also get every build of Namoos. Nothing personal is printed: the logs are public."""
    other = "6852426959"; people = {x["id"] for g in pages(f"/v1/betaGroups?filter[app]={other}&filter[isInternalGroup]=true&limit=50") for x in pages(f"/v1/betaGroups/{g['id']}/betaTesters?limit=200")}
    mine = [g for g in pages(f"/v1/betaGroups?filter[app]={APP}&filter[isInternalGroup]=true&limit=50")]
    if not mine: mine = [call("POST", "/v1/betaGroups", {"data": {"type": "betaGroups", "attributes": {"name": "Ghaith", "isInternalGroup": True, "hasAccessToAllBuilds": True}, "relationships": {"app": rel("apps", APP)}}})["data"]]
    if people: call("POST", f"/v1/betaGroups/{mine[0]['id']}/relationships/betaTesters", {"data": [{"type": "betaTesters", "id": x} for x in people]})
    print("group", mine[0]["attributes"]["name"], "people", len(list(pages(f"/v1/betaGroups/{mine[0]['id']}/betaTesters?limit=200"))))

def build(n):
    v = version()
    b = [x for x in call("GET", f"/v1/builds?filter[app]={APP}&filter[version]={n}")["data"]]
    if not b or b[0]["attributes"]["processingState"] != "VALID": sys.exit("build not ready: " + str(b and b[0]["attributes"]["processingState"]))
    call("PATCH", f"/v1/appStoreVersions/{v['id']}/relationships/build", {"data": {"type": "builds", "id": b[0]["id"]}})
    print("build", n, "attached to", v["attributes"]["versionString"])

def submit(go):
    """Only on Ghaith's order. Puts the version beside the four purchases of the draft, checks that all five are there, then sends it."""
    v = version(); subs = list(pages(f"/v1/reviewSubmissions?filter[app]={APP}&filter[platform]=IOS&limit=20"))
    for s in subs: print("submission", s["id"][:8], s["attributes"]["state"])
    s = [x for x in subs if x["attributes"]["state"] == "READY_FOR_REVIEW"]
    if len(s) != 1: sys.exit("expected one draft, found %d" % len(s))
    s = s[0]["id"]
    def items(): return list(pages(f"/v1/reviewSubmissions/{s}/items?limit=50&include=appStoreVersion"))
    def has(x): return bool(((x.get("relationships") or {}).get("appStoreVersion") or {}).get("data"))
    it = items()
    if not any(has(x) for x in it):
        call("POST", "/v1/reviewSubmissionItems", {"data": {"type": "reviewSubmissionItems", "relationships": {"reviewSubmission": rel("reviewSubmissions", s), "appStoreVersion": rel("appStoreVersions", v["id"])}}}); it = items()
    for x in it: print("item", x["attributes"], "version" if has(x) else "")
    for x in pages(f"/v1/apps/{APP}/inAppPurchasesV2?limit=200"): print(x["attributes"]["productId"], x["attributes"]["state"])
    if len(it) != 5: sys.exit("expected the version and four purchases, found %d" % len(it))
    if go != "yes": return print("ready, not sent")
    print("sent:", patch("reviewSubmissions", s, {"submitted": True})["data"]["attributes"]["state"]); version()

if __name__ == "__main__":
    m = sys.argv[1]
    {"check": check, "fill": fill, "shots": shots, "iapshots": iap_shots, "terms": terms, "testers": testers}[m]() if m not in ("build", "submit") else (build if m == "build" else submit)(sys.argv[2] if len(sys.argv) > 2 else "")
