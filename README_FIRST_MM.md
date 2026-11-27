# ZayThePosApi — Public Session Revision

## ၁။ အသုံးပြုရမည့် Project

ယခု ZIP သည် နောက်ဆုံးပေးထားသော `ZayThePosApi_NET8_VS2022(1).zip` ကို အခြေခံထားပါသည်။ Visual Studio 2022 / .NET 8 ဖြင့် Local Development ဆက်လုပ်နိုင်ပါသည်။ Ubuntu Production အတွက် .NET 10 Publish Script သီးခြားပါဝင်သည်။ မူလ ZIP ကို backup အဖြစ်ထားပြီး Folder အသစ်တွင် Extract လုပ်ပါ။

**Business Controller 11 ဖိုင်လုံး မူလ ZIP နှင့် byte-for-byte တူညီပါသည်။ Raw SQL Functions၊ Route နှင့် JSON Parameters မပြင်ထားပါ။** Public mode တွင် စစ်ဆေးပြီးသော fixed-read business actions 20 ခုနှင့် Auth actions 4 ခုသာ လက်ခံပါမည်။ ကျန် 231 action declarations သည် 403 ဖြင့် ပိတ်ထားသည်။ Full POS (Sale, Purchase, Return, Reports, login state changes စသည်) အသုံးပြုနိုင်သည့် Release မဟုတ်သေးပါ။ Raw SQL မှ shared SQL account ဖြင့် အခြား Customer DB ဝင်နိုင်ခြင်းကို Session/connection guard တစ်ခုတည်းက မကာကွယ်နိုင်ပါ။

## ၂။ Local Build နှင့် Test

1. `ZayThePosApi.sln` ကို Visual Studio 2022 မှ ဖွင့်ပါ။ `Ctrl+Shift+B` နှိပ်ပါ။ `global.json` နှင့် `.NET 8` default မပြောင်းထားပါ။ မူလ UserSecretsId ဆက်သုံးထားပါသည်။ SQL password ထပ်မံထည့်ရန်လိုမှသာ မိမိ PC User Secrets မှ ပြင်ပါ။
2. F5 ဖြင့် run လုပ်ပါ။ IIS Express သုံးလျှင် ယခင် `https://localhost:44392/swagger`၊ Project profile သုံးလျှင် `https://localhost:5001/swagger` ဖြစ်ပါသည်။ Actual port စစ်ပါ။
3. Swagger `POST /api/Auth/Login/{db}` ခေါ်ပါ။ DB Name `Ex_mPOS2021116_185158`၊ RegKey `mPosReg1033`၊ Test username/password သုံးပါ။ `IsDeliRmk` optional ဖြစ်သည်။ `std=0` နှင့် Access Key ရယူပါ။ Swagger Authorize တွင် Access Key ထည့်ပါ။
4. PowerShell မှ `powershell -ExecutionPolicy Bypass -File .\PUBLIC_TEST_LOCAL.ps1` ဖြင့် test လုပ်နိုင်သည်။ Local URL နှင့် Access Key ကို မိမိ PC မှ ဖြည့်ပါ။ Script သည် read requests နှင့် logout သာလုပ်သည်။ Access Key အစစ်/Password ကို chat မပို့ပါနှင့်။

Development `SessionOnlyTesting=true` သည် public-style allowlist သုံးသည်။ အဟောင်း Raw SQL ကို ကိုယ်တိုင်ပြင်ရန် လိုအပ်လျှင် isolated test DB ဖြင့် direct localhost Development တွင်သာ `SessionOnlyTesting=false` သတ်မှတ်နိုင်သည်။ Public server တွင် Development မသုံးပါနှင့်။

## ၃။ Production .NET 10 Publish (Local build အောင်မြင်ပြီးမှ)

.NET 8 သည် local သာဖြစ်သည်။ VS 2026 install မလုပ်ဘဲ ရှိပြီးသား .NET 10 SDK နှင့် CLI publish လုပ်နိုင်သည်။ `dotnet --list-sdks` တွင် 10.0.x SDK ရှိကြောင်း စစ်ပါ။ Folder root မှ:

```powershell
powershell -ExecutionPolicy Bypass -File .\PUBLISH_NET10_LINUX.ps1
```

Script သည် temp staging folder တွင် .NET 10 global.json ထုတ်ပြီး `net10.0` publish လုပ်သည်။ မူလ VS2022 project / global.json ကို မပြင်ပါ။ Output `publish-net10-linux` ဖြစ်သည်။ Existing output ရှိလျှင် အသစ်သတ်မှတ်ပါ။ LinuxX64.pubxml အဟောင်းသည် net8 local အတွက်သာဖြစ်၍ production တွင် မသုံးပါနှင့်။

## ၄။ Public Session Mode (Deployment prerequisites)

- Control Registry အတွက် `DBRegExPOS.dbo.TblRegistration` တွင် RegKey, DBName, HostApi, Registed လေးခုကို ဖတ်ခွင့်သာရှိသော `TharPosRegistryReader` SQL login တစ်ခုသုံးပါ။ `CONTROL_REGISTRY_GRANT_TEMPLATE.sql` ကို DBA စစ်ပြီး သုံးပါ။ `sa` / customer SQL login မသုံးပါနှင့်။ Password အစစ်ကို source တွင် မထည့်ပါနှင့်။
- `PRODUCTION_ENV_EXAMPLE.txt` အတိုင်း existing `/etc/zaythe/tharposapi.env` ထဲ merge လုပ်ပါ။ Existing AppSettings__SrvDbPwd ကို မဖျက်ပါနှင့်။ `LegacyApi__EnablePrivateTesting=false`, `LegacyApi__EnablePublicSessions=true` နှစ်ခုတွဲသတ်မှတ်ပါ။ Public mode တွင် fixed test key မလိုပါ။ `ControlRegistry__ExpectedHostApi` သည် ဒီ server ရဲ့ /api URL ဖြစ်ရမည်။ Server အသစ်တိုင်း expected URL နှင့် registry connection ကို သတ်မှတ်ပါ။ Customer တစ်ဦးချင်း config မလိုပါ။
- မူလ `mPosReg1033` registration HostApi သည် `https://api.zaythe.shop/api` ဖြစ်နေသောကြောင့် new route production login သည် လက်ရှိတွင် ငြင်းပယ်မည်။ သီးခြား test registration သို့မဟုတ် အတည်ပြုထားသော pilot account route ကိုသာ `https://tharapi.zaythe.shop/api` သို့ သတ်မှတ်ပါ။ Live customer route မပြောင်းမီ client flow အပြည့်အစုံစစ်ပါ။
- Nginx တွင် HTTPS `/api/` နှင့် `/health/live` ကိုသာ public proxy လုပ်ပြီး Kestrel 127.0.0.1:5002 တွင်ထားပါ။ Swagger သည် direct loopback/SSH tunnel သာ။ မူလ Control/Standard POS service မပြောင်းပါနှင့်။ Public mode နှင့် old private-testing mode တပြိုင်တည်း ဖွင့်လျှင် startup fail မည်။ Private testing mode သီးခြားသုံးလျှင် direct loopback/SSH tunnel နှင့် old key သာ။
- SQL connection, production registry lookup, actual expiry rules, password tests၊ tenant tests၊ client startup flow၊ login/logout business writes နှင့် permission စစ်ဆေးပြီးမှ deployment လုပ်ပါ။ Code ကို upload ပြုလုပ်ခြင်း၊ Ubuntu service/config ပြောင်းခြင်း မဆောင်ရွက်ထားပါ။

## ၅။ သတ်မှတ်ချက်နှင့် မပြီးသေးသောအပိုင်း

Login က TblAccount credential, canonical RegKey, production registry match နှင့် expiry စစ်သည်။ ExpDate သည် SQL Server နေ့စွဲထက် မငယ်ရ၊ NULL/invalid ဖြစ်လျှင် ငြင်းပယ်သည် (actual business rule အတည်ပြုရန်)။ Login အတွက် 60 requests/minute process-wide limit ထားသည်။ Session 24h idle၊ 10,000 cache limit၊ restart/logout တွင် key ပယ်ဖျက်မည်။ Registry/expiry ကို login တွင်သာ စစ်သည်။ ပြောင်းလဲမှုဖြစ်ပါက ရှိပြီးသား session ကို အလိုအလျောက် ချက်ချင်းမဖျက်ပါ။ PilotRegKey/UserId ကို optional ထားသည်။ Pilot testing အတွက် သတ်မှတ်နိုင်သည်။ Account/Counter status updates, device binding, user-level permissions, `TblTopup` legacy update မချိတ်ဆက်ရသေးပါ။

Legacy GET allowlist 16 ခုတွင် မူလ fixed SELECT သည် rKey ကို SQL text တွင် ပေါင်းထားသောကြောင့် exact session rKey match နှင့် `[A-Za-z0-9_-]` 1–128 characters သာ ခွင့်ပြုသည်။ JSON read 4 ခုသည် existing `RegKey` field exact match လိုသည်။ ဤ guard သည် arbitrary SQL sanitizer မဟုတ်ပါ။ ကျန် endpoint များကို မစစ်ဘဲ allowlist မထည့်ပါနှင့်။

Build/Runtime verification: ယခု editing environment တွင် .NET SDK/compiler မရှိသောကြောင့် actual Build မစစ်နိုင်သေးပါ။ ZIP integrity၊ JSON/XML၊ 11 business controller hashes နှင့် static method inventory ကို စစ်ထားပါသည်။ `REVISION_STATIC_CHECKS.txt` ကြည့်ပါ။
