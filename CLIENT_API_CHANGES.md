# POS Client — API Migration Notes

## အဓိက ပြောင်းရန်

`HostApi` ကို Control က ပေးထားသည့် URL အတိုင်းယူပါ။ ယခင် production `https://api.zaythe.shop/api` နှင့် new `https://tharapi.zaythe.shop/api` တို့ကို ရောမသုံးပါနှင့်။ Local test `https://localhost:44392/api` ဖြစ်ပါသည်။ Common GET/POST Request Functions တွင် Login ပြီးနောက် `X-Zaythe-Access-Key` ထည့်ပါ။ Key ကို Memory ထဲသာထားပါ။ Control API ကို မပို့ပါနှင့်။ Host ပြောင်းလျှင် / 401 / logout / app exit ဖြစ်လျှင် clear လုပ်ပါ။ POST sale/purchase ကို 401/timeout အပြီး မစစ်ဘဲ အလိုအလျောက် retry မလုပ်ပါနှင့်။

## API Parameter / Response ပြောင်းလဲမှု

| API | Route / Body | Client ပြောင်းရန် |
|---|---|---|
| Auth/Login | POST `/api/Auth/Login/{db}`; `RegKey`, `Uname`, `Pwd`; optional `IsDeliRmk` | Key မလိုပါ။ `std`, `message`, `accessKey`, `rKey`, `userId` မူလအတိုင်း; `dbName`, `account` အသစ်ထပ်ပါ။ |
| Auth/Session | GET `/api/Auth/Session` | Access Key header သာ။ |
| Auth/Logout | POST `/api/Auth/Logout` | Access Key header; empty body/Content-Length:0 သို့ `{}`။ |
| Auth/Stores | GET `/api/Auth/Stores/{db}/{rkey}` | Plain db name နှင့် rKey မူလအတိုင်း; header ထည့်။ |
| Setting/GetLoadExpTitle | POST `/api/Setting/GetLoadExpTitle/{db}`; `RegKey` | Route/JSON response မပြောင်း။ Header ထည့်။ |
| Setting/GetLogTitle | POST `/api/Setting/GetLogTitle/{db}`; `RegKey` | Route/body/response မပြောင်း။ Header ထည့်။ |
| Updated/get_AboutTitle / get_AboutTitleOut | POST `/{action}/{db}`; `RegKey` | Route/body/response မပြောင်း။ Header ထည့်။ |
| Legacy GET 16 ခု | `/api/{controller}/{action}/{SrvName}/{SrvPwd}/{dbName}/{rkey}` | Route မပြောင်း။ `SrvName`/`SrvPwd` ကို `test` dummy string သုံးနိုင်သည်။ Encoded dbName မူလအတိုင်း။ Header ထည့်။ |
| SpleshData/TestApi | legacy server-list API | Public ပိတ်ထားသည်။ Health check `GET /health/live` သို့ ပြောင်း (HostApi ၏ `/api` မပါရ)။ DB list response မရတော့ပါ။ |
| ကျန် business APIs | Original signature/route/body/response untouched | Public mode 403; raw SQL မပြင်ထား။ Client full flow မရသေး။ |

Auth/Login body example:

```json
{
  "RegKey": "mPosReg1033",
  "Uname": "TEST_USERNAME",
  "Pwd": "TEST_PASSWORD",
  "IsDeliRmk": false
}
```

Auth/Login response shape (illustrative only):

```json
{
  "std": 0,
  "message": "Login Complete",
  "accessKey": "GENERATED_KEY",
  "rKey": "mPosReg1033",
  "userId": "11051",
  "dbName": "Ex_mPOS2021116_185158",
  "account": {
    "AID": 11051,
    "UserName": "TEST_USERNAME",
    "ExpDate": "2026-12-31T00:00:00",
    "LoginType": 0,
    "Mac": "DEVICE_VALUE",
    "LogInStd_79": 0,
    "rKey": "mPosReg1033",
    "PrttStore": "",
    "Blc": 0,
    "DeliRmk": ""
  }
}
```

Account field value/type is as returned by SQL; values above are examples. Password is not returned. Existing `Updated/getLogin_79_2` returns DataTable JSON (includes Pwd) and updates TblTopup; it is not enabled publicly and is not drop-in replaced by Auth/Login. POS client must parse new object and decide how to consume account info. Old login/counter/logout business logic must be migrated before full POS use. `Shop/DoAccountLogin`, `Shop/DoLoginUserStd`, `Shop/DoExecuteLogin`, `Shop/DoLogoutAccount`, `Global/loadPermission*`, `SpleshData/getAccount`, `SpleshData/getLogin` are NOT enabled in public mode. Move permitted startup read calls after successful Auth/Login. No new parameters were added to their original methods.

## Existing GET actions allowed after session/tenant check

- Global: getAppSetting, getAppSettingV6, getAppSettingV72, getAppSettingPro, loadNitification, get_AboutTitle, get_AboutTitleOut.
- SpleshData: getStore, getServices, getCatg, getCurrency, getUnit, getUnit_v58, getCounter, getPump, getSPName.

Example: `/api/SpleshData/getStore/test/test/rU_Rcbf2723334_395359/mPosReg1033` uses existing encoding for `Ex_mPOS2021116_185158`. Do not send SQL password in URL.

## VB.NET — existing common helper sample

Use your existing common API helper. Add a header to EACH new request, not shared HttpClient DefaultRequestHeaders. Never pass the key to the Control API. The example assumes an existing reusable HttpClient configured not to automatically follow redirects, and Newtonsoft.Json.

```vbnet
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

' After existing HostApi routing. HostApi already contains /api.
Private ApiAccessKey As String = ""

' Login (no access key header)
Dim LoginData = New With {.RegKey = RegKey, .Uname = UserName, .Pwd = Password}
Dim LoginUrl = HostApi.TrimEnd("/"c) & "/Auth/Login/" & Uri.EscapeDataString(DBName)
Using Req As New HttpRequestMessage(HttpMethod.Post, LoginUrl)
    Req.Content = New StringContent(JsonConvert.SerializeObject(LoginData), Encoding.UTF8, "application/json")
    Using Res = Await Client.SendAsync(Req)
        Res.EnsureSuccessStatusCode()
        Dim J = JObject.Parse(Await Res.Content.ReadAsStringAsync())
        ApiAccessKey = If(J.Value(Of Integer)("std") = 0, J.Value(Of String)("accessKey"), "")
    End Using
End Using

' Existing POST API sample - keep route & body
Dim Url = HostApi.TrimEnd("/"c) & "/Setting/GetLoadExpTitle/" & Uri.EscapeDataString(DBName)
Dim Data = New With {.RegKey = RegKey}
Using Req As New HttpRequestMessage(HttpMethod.Post, Url)
    Req.Content = New StringContent(JsonConvert.SerializeObject(Data), Encoding.UTF8, "application/json")
    Req.Headers.Add("X-Zaythe-Access-Key", ApiAccessKey)
    Using Res = Await Client.SendAsync(Req)
        If Res.StatusCode = System.Net.HttpStatusCode.Unauthorized Then
            ApiAccessKey = ""
            ' Prompt for re-login, don't automatically replay a write.
        End If
        Res.EnsureSuccessStatusCode()
        Dim Result As String = Await Res.Content.ReadAsStringAsync()
        ' Continue existing JSON/DataTable logic.
    End Using
End Using
```

`API_Inventory.csv` is a static scan of original explicit-route actions and observed JSON fields. `RAW_SQL_REVIEW_CANDIDATES.csv` lists heuristic SQL-like inputs for later review; not exhaustive. All 11 existing business controller files are unchanged. The 231 blocked actions will remain unavailable in public mode even with a valid Access Key. Do not treat this as a fully migrated POS client contract.
