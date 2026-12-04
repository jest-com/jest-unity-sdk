using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine.Scripting;

namespace com.jest.sdk
{
    internal static class JsBridge
    {
#if UNITY_WEBGL && !UNITY_EDITOR

        [DllImport("__Internal")]
        private static extern string JS_getEntryPayload();

        [DllImport("__Internal")]
        private static extern string JS_getEntrySource();

        [DllImport("__Internal")]
        private static extern string JS_getPlayerId();

        [DllImport("__Internal")]
        private static extern string JS_getPlayerData();

        [DllImport("__Internal")]
        private static extern string JS_getIsRegistered();

        [DllImport("__Internal")]
        private static extern string JS_getPlayerUsername();

        [DllImport("__Internal")]
        private static extern string JS_getPlayerAvatarUrl();

        [DllImport("__Internal")]
        private static extern string JS_getBotAvatar(string username, int size);

        [DllImport("__Internal")]
        private static extern string JS_getPlayerAvatar(int size);

        [DllImport("__Internal")]
        private static extern string JS_getProfile(int size);

        [DllImport("__Internal")]
        private static extern string JS_getPlayerValue(string key);

        [DllImport("__Internal")]
        private static extern void JS_setPlayerValue(string key, string value);

        [DllImport("__Internal")]
        private static extern void JS_deletePlayerValue(string key);

        [DllImport("__Internal")]
        private static extern void JS_flush(IntPtr taskPtr, Action<IntPtr> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_scheduleNotificationV2(IntPtr taskPtr, string optionsJson,
                                    Action<IntPtr> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_unscheduleNotificationV2(IntPtr taskPtr, string identifier,
                                    Action<IntPtr> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_callAsyncVoid(System.IntPtr ptr, string call, System.Action<System.IntPtr> successCallback,
                                         System.Action<System.IntPtr, string> errorCallback);

        [DllImport("__Internal")]
        private static extern void JS_callAsyncString(System.IntPtr ptr, string call, System.Action<System.IntPtr, string> successCallback,
                                         System.Action<System.IntPtr, string> errorCallback);

        [DllImport("__Internal")]
        private static extern void JS_callAsyncNumber(System.IntPtr ptr, string call, System.Action<System.IntPtr, float> successCallback,
                                         System.Action<System.IntPtr, string> errorCallback);

        [DllImport("__Internal")]
        private static extern void JS_initSdk(System.IntPtr ptr, bool autoLoginReminders, string sdkVersion, System.Action<System.IntPtr> successCallback,
                                         System.Action<System.IntPtr, string> errorCallback);

        [DllImport("__Internal")]
        private static extern void JS_login(IntPtr taskPtr, string payload, Action<IntPtr> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_getProducts(IntPtr taskPtr, Action<IntPtr, string> onSuccess, Action<IntPtr, 
                                    string> onError);

        [DllImport("__Internal")]
        private static extern void JS_beginPurchase(IntPtr taskPtr, string sku, Action<IntPtr, string> onSuccess, 
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_completePurchase(IntPtr taskPtr, string purchaseToken, Action<IntPtr, 
                                    string> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_getIncompletePurchases(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_beginSubscription(IntPtr taskPtr, string subscriptionSku, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_getSubscriptions(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_cancelSubscription(IntPtr taskPtr, string subscriptionSku, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_claimRetentionOffer(IntPtr taskPtr, string subscriptionSku, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_openReferralDialog(IntPtr taskPtr, string optionsJson,
                                    Action<IntPtr> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_listReferrals(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_shareImage(IntPtr taskPtr, string optionsJson,
                                    Action<IntPtr, string> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_listMyChatRooms(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_openChatRoom(IntPtr taskPtr, string room,
                                    Action<IntPtr, string> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_redirectToGame(string optionsJson);

        [DllImport("__Internal")]
        private static extern void JS_openLegalPage(string page);

        [DllImport("__Internal")]
        private static extern void JS_getPlayerSigned(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_debugRegister();

        [DllImport("__Internal")]
        private static extern void JS_redirectToExplorePage();

        [DllImport("__Internal")]
        private static extern void JS_getFeatureFlag(IntPtr taskPtr, string key, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_reserveLoginMessage(IntPtr taskPtr, string optionsJson, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_sendReservedLoginMessage(string reservationJson);

        [DllImport("__Internal")]
        private static extern void JS_setLoadingProgress(int progress);

        [DllImport("__Internal")]
        private static extern void JS_markGameLoaded();

        [DllImport("__Internal")]
        private static extern void JS_markFirstMilestone();

        [DllImport("__Internal")]
        private static extern void JS_beginPlatformRegistrationOverlay(IntPtr taskPtr, string optionsJson, Action<IntPtr> onClose, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_platformRegistrationOverlayLogin(string conversationId);

        [DllImport("__Internal")]
        private static extern void JS_dismissPlatformRegistrationOverlay(string conversationId);

        [DllImport("__Internal")]
        private static extern void JS_validateName(IntPtr taskPtr, string name, Action<IntPtr, string> onSuccess, Action<IntPtr, string> onError);

        [DllImport("__Internal")]
        private static extern void JS_captureOnboardingEvent(string eventName, string propertiesJson);

        [DllImport("__Internal")]
        private static extern void JS_captureEvent(string eventName, string propertiesJson);

        [DllImport("__Internal")]
        private static extern void JS_registerLifecycleCallbacks(Action onHide, Action onShow, Action onExitRequested);

        [DllImport("__Internal")]
        private static extern int JS_vibrate(string patternJson);

        [DllImport("__Internal")]
        private static extern string JS_getHapticsCapability();

#else
        private static string JS_getEntryPayload() { return _bridgeMock.GetEntryPayload(); }

        private static string JS_getEntrySource() { return _bridgeMock.GetEntrySource(); }

        private static string JS_getPlayerId() { return _bridgeMock.playerId; }

        private static string JS_getPlayerData() { return _bridgeMock.playerData; }

        private static string JS_getIsRegistered() { return _bridgeMock.isRegistered; }

        private static string JS_getPlayerUsername() { return _bridgeMock.username; }

        private static string JS_getPlayerAvatarUrl() { return _bridgeMock.avatarUrl; }

        private static string JS_getBotAvatar(string username, int size) { return Social.GetBotAvatarFallback(username, size); }

        private static string JS_getPlayerAvatar(int size) { return Social.GetPlayerAvatarFallback(_bridgeMock.avatarUrl, size); }

        private static string JS_getProfile(int size) { return Social.GetProfileFallback(_bridgeMock.username, _bridgeMock.avatarUrl, size); }

        private static string JS_getPlayerValue(string key) { return _bridgeMock.GetPlayerValue(key); }

        private static void JS_setPlayerValue(string key, string value) { _bridgeMock.SetPlayerValue(key, value); }

        private static void JS_deletePlayerValue(string key) { _bridgeMock.DeletePlayerValue(key); }

        private static void JS_flush(IntPtr taskPtr, Action<IntPtr> onSuccess, Action<IntPtr, string> onError)
        { onSuccess(taskPtr); }

        private static void JS_scheduleNotificationV2(IntPtr taskPtr, string optionsJson, Action<IntPtr> onSuccess, Action<IntPtr, string> onError)
        {
            _bridgeMock.ScheduleNotificationV2(optionsJson);
            onSuccess(taskPtr);
        }

        private static void JS_unscheduleNotificationV2(IntPtr taskPtr, string identifier, Action<IntPtr> onSuccess, Action<IntPtr, string> onError)
        {
            _bridgeMock.UnscheduleNotificationV2(identifier);
            onSuccess(taskPtr);
        }

        private static void JS_callAsyncNumber(System.IntPtr ptr, string call, System.Action<System.IntPtr, float> successCallback,
                                         System.Action<System.IntPtr, string> errorCallback)
        { successCallback(ptr, 0); }

        private static void JS_callAsyncString(System.IntPtr ptr, string call, System.Action<System.IntPtr, string> successCallback,
                                         System.Action<System.IntPtr, string> errorCallback)
        { successCallback(ptr, ""); }

        private static void JS_callAsyncVoid(System.IntPtr ptr, string call, System.Action<System.IntPtr> successCallback,
                                         System.Action<System.IntPtr, string> errorCallback)
        { successCallback(ptr); }

        private static void JS_initSdk(System.IntPtr ptr, bool autoLoginReminders, string sdkVersion, System.Action<System.IntPtr> successCallback,
                                 System.Action<System.IntPtr, string> errorCallback)
        { successCallback(ptr); }

        private static void JS_login(IntPtr taskPtr, string payload, Action<IntPtr> onSuccess, Action<IntPtr, string> onError)
        {
            _bridgeMock.Login(payload);
            onSuccess(taskPtr);
        }


        private static void JS_getProducts(IntPtr taskPtr, Action<IntPtr, string> onSuccess, Action<IntPtr,
                                    string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetProducts());
        }

        private static void JS_beginPurchase(IntPtr taskPtr, string sku, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            if (bool.TryParse(_bridgeMock.isRegistered, out bool isRegistered) && isRegistered)
            {
                onSuccess(taskPtr, _bridgeMock.GetPurchaseResponse(sku));
            }
            else
            {
                onError(taskPtr, "Login Required");
            }
        }

        private static void JS_completePurchase(IntPtr taskPtr, string purchaseToken,
                                    Action<IntPtr, string> onSuccess, Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetPurchaseCompleteResponse());

        }
        private static void JS_getIncompletePurchases(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            if (bool.TryParse(_bridgeMock.isRegistered, out bool isRegistered) && isRegistered)
            {
                onSuccess(taskPtr, _bridgeMock.GetIncompletePurchaseResponse());
            }
            else
            {
                onError(taskPtr, "Login Required");
            }
        }

        private static void JS_beginSubscription(IntPtr taskPtr, string subscriptionSku, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetSubscriptionResponse());
        }

        private static void JS_getSubscriptions(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetSubscriptionsResponse());
        }

        private static void JS_cancelSubscription(IntPtr taskPtr, string subscriptionSku, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetCancelSubscriptionResponse());
        }

        private static void JS_claimRetentionOffer(IntPtr taskPtr, string subscriptionSku, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetClaimRetentionOfferResponse());
        }

        private static void JS_openReferralDialog(IntPtr taskPtr, string optionsJson,
                                    Action<IntPtr> onSuccess, Action<IntPtr, string> onError)
        {
            _bridgeMock.OpenReferralDialog(optionsJson);
            onSuccess(taskPtr);
        }

        private static void JS_listReferrals(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetListReferralsResponse());
        }

        private static void JS_shareImage(IntPtr taskPtr, string optionsJson, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetShareImageResponse(optionsJson));
        }

        private static void JS_listMyChatRooms(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetListMyChatRoomsResponse());
        }

        private static void JS_openChatRoom(IntPtr taskPtr, string room, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetOpenChatRoomResponse(room));
        }

        private static void JS_redirectToGame(string optionsJson)
        {
            _bridgeMock.RedirectToGame(optionsJson);
        }

        private static void JS_openLegalPage(string page)
        {
            _bridgeMock.OpenLegalPage(page);
        }

        private static void JS_getPlayerSigned(IntPtr taskPtr, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, _bridgeMock.GetPlayerSignedResponse());
        }

        private static void JS_debugRegister()
        {
            // In editor mode, just simulate login
            _bridgeMock.Login(null);
            UnityEngine.Debug.Log("[JestSDK] Debug register triggered (mock)");
        }

        private static void JS_redirectToExplorePage()
        {
            UnityEngine.Debug.Log("[JestSDK] Redirect to explore page (mock)");
        }

        private static void JS_getFeatureFlag(IntPtr taskPtr, string key, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            // Return empty string in mock (simulates undefined flag)
            onSuccess(taskPtr, "");
        }

        private static void JS_reserveLoginMessage(IntPtr taskPtr, string optionsJson, Action<IntPtr, string> onSuccess,
                                    Action<IntPtr, string> onError)
        {
            // Return mock reservation
            var mockResponse = "{\"reservation\":{\"id\":\"mock-reservation-id\",\"message\":\"mock-message\"}}";
            onSuccess(taskPtr, mockResponse);
            UnityEngine.Debug.Log("[JestSDK] Reserve login message (mock)");
        }

        private static void JS_sendReservedLoginMessage(string reservationJson)
        {
            UnityEngine.Debug.Log($"[JestSDK] Send reserved login message (mock): {reservationJson}");
        }

        private static void JS_setLoadingProgress(int progress)
        {
            UnityEngine.Debug.Log($"[JestSDK] SetLoadingProgress: {progress}% (mock)");
        }

        private static void JS_markGameLoaded()
        {
            UnityEngine.Debug.Log("[JestSDK] MarkGameLoaded (mock)");
        }

        private static void JS_markFirstMilestone()
        {
            UnityEngine.Debug.Log("[JestSDK] MarkFirstMilestone (mock)");
        }

        private static void JS_beginPlatformRegistrationOverlay(IntPtr taskPtr, string optionsJson, Action<IntPtr> onClose, Action<IntPtr, string> onError)
        {
            UnityEngine.Debug.Log($"[JestSDK] BeginPlatformRegistrationOverlay (mock): {optionsJson}");
            onClose(taskPtr);
        }

        private static void JS_platformRegistrationOverlayLogin(string conversationId)
        {
            UnityEngine.Debug.Log($"[JestSDK] PlatformRegistrationOverlayLogin (mock): {conversationId}");
        }

        private static void JS_dismissPlatformRegistrationOverlay(string conversationId)
        {
            UnityEngine.Debug.Log($"[JestSDK] DismissPlatformRegistrationOverlay (mock): {conversationId}");
        }

        private static void JS_validateName(IntPtr taskPtr, string name, Action<IntPtr, string> onSuccess, Action<IntPtr, string> onError)
        {
            onSuccess(taskPtr, "{\"status\":\"valid\"}");
        }

        private static void JS_captureOnboardingEvent(string eventName, string propertiesJson)
        {
            UnityEngine.Debug.Log($"[JestSDK] CaptureOnboardingEvent (mock): {eventName} / {propertiesJson}");
        }

        private static void JS_captureEvent(string eventName, string propertiesJson)
        {
            UnityEngine.Debug.Log($"[JestSDK] CaptureEvent (mock): {eventName} / {propertiesJson}");
        }

        private static void JS_registerLifecycleCallbacks(Action onHide, Action onShow, Action onExitRequested)
        {
            UnityEngine.Debug.Log("[JestSDK] RegisterLifecycleCallbacks (mock)");
        }

        private static int JS_vibrate(string patternJson) { return _bridgeMock.Vibrate(patternJson) ? 1 : 0; }

        private static string JS_getHapticsCapability() { return _bridgeMock.GetHapticsCapability(); }

#endif

        private static IBridgeMock _bridgeMock = new DebugBridgeMock("playerId", true);

        internal static void SetMock(IBridgeMock mock)
        {
            _bridgeMock = mock;
        }

        internal static void ClearMock(IBridgeMock mock)
        {
            if (_bridgeMock == mock)
            {
                _bridgeMock = new DebugBridgeMock("playerId", true);
            }
        }

        internal static string GetEntryPayload()
        {
            return JS_getEntryPayload();
        }

        internal static string GetEntrySource()
        {
            return JS_getEntrySource();
        }

        internal static string GetPlayerId()
        {
            return JS_getPlayerId();
        }

        internal static string GetPlayerData()
        {
            return JS_getPlayerData();
        }

        internal static string GetIsRegistered()
        {
            return JS_getIsRegistered();
        }

        internal static string GetPlayerUsername()
        {
            return JS_getPlayerUsername();
        }

        internal static string GetPlayerAvatarUrl()
        {
            return JS_getPlayerAvatarUrl();
        }

        internal static string GetBotAvatar(string username, int size)
        {
            return JS_getBotAvatar(username, size);
        }

        internal static string GetPlayerAvatar(int size)
        {
            return JS_getPlayerAvatar(size);
        }

        internal static string GetProfile(int size)
        {
            return JS_getProfile(size);
        }

        internal static string GetPlayerValue(string key)
        {
            return JS_getPlayerValue(key);
        }

        internal static void SetPlayerValue(string key, string value)
        {
            JS_setPlayerValue(key, value);
        }

        internal static void DeletePlayerValue(string key)
        {
            JS_deletePlayerValue(key);
        }

        internal static JestSDKTask Flush()
        {
            return new JestSDKTask((System.IntPtr ptr) => { JS_flush(ptr, HandleSuccess, HandleError); });
        }

        internal static JestSDKTask ScheduleNotificationV2(string options)
        {
            return new JestSDKTask((System.IntPtr ptr) => { JS_scheduleNotificationV2(ptr, options, HandleSuccess, HandleError); });
        }

        internal static JestSDKTask UnscheduleNotificationV2(string options)
        {
            return new JestSDKTask((System.IntPtr ptr) => { JS_unscheduleNotificationV2(ptr, options, HandleSuccess, HandleError); });
        }

        internal static List<string> GetNotificationsV2()
        {
            return _bridgeMock.GetNotificationsV2();
        }

        internal static JestSDKTask Init(bool autoLoginReminders = true)
        {
            var task = new JestSDKTask((System.IntPtr ptr) => { JS_initSdk(ptr, autoLoginReminders, SdkVersion.WireName, HandleSuccess, HandleError); });
            task.ContinueWith(t =>
            {
                if (!t.IsFaulted)
                {
                    RegisterLifecycleCallbacks();
                }
            });
            return task;
        }

        internal static JestSDKTask Login(string payload)
        {
            return new JestSDKTask((System.IntPtr ptr) => { JS_login(ptr, payload, HandleSuccess, HandleError); });
        }

        internal static JestSDKTask<string> GetProducts()
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_getProducts(ptr, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> BeginPurchase(string sku)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_beginPurchase(ptr, sku, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> CompletePurchase(string purchaseToken)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_completePurchase(ptr, purchaseToken, HandleSuccessString, HandleErrorString); });
        }
        internal static JestSDKTask<string> GetIncompletePurchases()
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_getIncompletePurchases(ptr, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> BeginSubscription(string subscriptionSku)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_beginSubscription(ptr, subscriptionSku, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> GetSubscriptions()
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_getSubscriptions(ptr, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> CancelSubscription(string subscriptionSku)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_cancelSubscription(ptr, subscriptionSku, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> ClaimRetentionOffer(string subscriptionSku)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_claimRetentionOffer(ptr, subscriptionSku, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask OpenReferralDialog(string optionsJson)
        {
            return new JestSDKTask((System.IntPtr ptr) => { JS_openReferralDialog(ptr, optionsJson, HandleSuccess, HandleError); });
        }

        internal static JestSDKTask<string> ListReferrals()
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_listReferrals(ptr, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> ShareImage(string optionsJson)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_shareImage(ptr, optionsJson, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> ListMyChatRooms()
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_listMyChatRooms(ptr, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> OpenChatRoom(string room)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_openChatRoom(ptr, room, HandleSuccessString, HandleErrorString); });
        }

        internal static void RedirectToGame(string optionsJson)
        {
            JS_redirectToGame(optionsJson);
        }

        internal static void OpenLegalPage(string page)
        {
            JS_openLegalPage(page);
        }

        internal static JestSDKTask<string> GetPlayerSigned()
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_getPlayerSigned(ptr, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask CallAsyncVoid(string call)
        {
            return new JestSDKTask((System.IntPtr ptr) => { JS_callAsyncVoid(ptr, call, HandleSuccess, HandleError); });
        }

        internal static JestSDKTask<float> CallAsyncNumber(string call)
        {
            return new JestSDKTask<float>((System.IntPtr ptr) =>
                            { JS_callAsyncNumber(ptr, call, HandleSuccessNumber, HandleErrorNumber); });
        }

        internal static JestSDKTask<string> CallAsyncString(string call)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) =>
                            { JS_callAsyncString(ptr, call, HandleSuccessString, HandleErrorString); });
        }

        internal static void DebugRegister()
        {
            JS_debugRegister();
        }

        internal static void RedirectToExplorePage()
        {
            JS_redirectToExplorePage();
        }

        internal static JestSDKTask<string> GetFeatureFlag(string key)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_getFeatureFlag(ptr, key, HandleSuccessString, HandleErrorString); });
        }

        internal static JestSDKTask<string> ReserveLoginMessage(string optionsJson)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_reserveLoginMessage(ptr, optionsJson, HandleSuccessString, HandleErrorString); });
        }

        internal static void SendReservedLoginMessage(string reservationJson)
        {
            JS_sendReservedLoginMessage(reservationJson);
        }

        private static bool _loadingComplete = false;
        private static bool _gameLoadedSent = false;

        internal static void SetLoadingProgress(float progress)
        {
            int clamped = UnityEngine.Mathf.RoundToInt(UnityEngine.Mathf.Clamp(progress, 0f, 100f));
            if (clamped == 100)
                _loadingComplete = true;
            JS_setLoadingProgress(clamped);
        }

        internal static void MarkGameLoaded()
        {
            if (_gameLoadedSent)
                return;
            _gameLoadedSent = true;
            if (!_loadingComplete)
            {
                _loadingComplete = true;
                JS_setLoadingProgress(100);
            }
            JS_markGameLoaded();
        }

        private static bool _firstMilestoneSent = false;

        internal static void MarkFirstMilestone()
        {
            if (_firstMilestoneSent)
                return;
            _firstMilestoneSent = true;
            JS_markFirstMilestone();
        }

        internal static JestSDKTask BeginPlatformRegistrationOverlay(string optionsJson)
        {
            return new JestSDKTask((System.IntPtr ptr) => { JS_beginPlatformRegistrationOverlay(ptr, optionsJson, HandleSuccess, HandleError); });
        }

        internal static void PlatformRegistrationOverlayLogin(string conversationId)
        {
            JS_platformRegistrationOverlayLogin(conversationId);
        }

        internal static void DismissPlatformRegistrationOverlay(string conversationId)
        {
            JS_dismissPlatformRegistrationOverlay(conversationId);
        }

        internal static JestSDKTask<string> ValidateName(string name)
        {
            return new JestSDKTask<string>((System.IntPtr ptr) => { JS_validateName(ptr, name, HandleSuccessString, HandleErrorString); });
        }

        internal static void CaptureOnboardingEvent(string eventName, string propertiesJson)
        {
            JS_captureOnboardingEvent(eventName, propertiesJson ?? "");
        }

        internal static void CaptureEvent(string eventName, string propertiesJson)
        {
            JS_captureEvent(eventName, propertiesJson ?? "");
        }

        internal static bool Vibrate(string patternJson)
        {
            return JS_vibrate(patternJson) == 1;
        }

        internal static string GetHapticsCapability()
        {
            return JS_getHapticsCapability();
        }

        private static bool _lifecycleCallbacksRegistered;

        internal static event Action LifecycleHide;
        internal static event Action LifecycleShow;
        internal static event Action LifecycleExitRequested;

        internal static void RegisterLifecycleCallbacks()
        {
            if (_lifecycleCallbacksRegistered)
            {
                return;
            }

            _lifecycleCallbacksRegistered = true;
            JS_registerLifecycleCallbacks(HandleLifecycleHide, HandleLifecycleShow, HandleLifecycleExitRequested);
        }

        [Preserve]
        [MonoPInvokeCallback(typeof(Action))]
        public static void HandleLifecycleHide() => LifecycleHide?.Invoke();

        [Preserve]
        [MonoPInvokeCallback(typeof(Action))]
        public static void HandleLifecycleShow() => LifecycleShow?.Invoke();

        [Preserve]
        [MonoPInvokeCallback(typeof(Action))]
        public static void HandleLifecycleExitRequested() => LifecycleExitRequested?.Invoke();

        [Preserve]
        [MonoPInvokeCallback(typeof(System.Action<System.IntPtr, float>))]
        public static void HandleSuccessNumber(System.IntPtr taskPtr, float result) => HandleSuccess(taskPtr, result);

        [Preserve]
        [MonoPInvokeCallback(typeof(System.Action<System.IntPtr, string>))]
        public static void HandleSuccessString(System.IntPtr taskPtr, string result) => HandleSuccess(taskPtr, result);

        [Preserve]
        [MonoPInvokeCallback(typeof(System.Action<System.IntPtr, string>))]
        public static void HandleErrorNumber(System.IntPtr taskPtr, string error) => HandleError<float>(taskPtr, error);

        [Preserve]
        [MonoPInvokeCallback(typeof(System.Action<System.IntPtr, string>))]
        public static void HandleErrorString(System.IntPtr taskPtr, string error) => HandleError<string>(taskPtr, error);

        [Preserve]
        [MonoPInvokeCallback(typeof(System.Action<System.IntPtr, string>))]
        public static void HandleError(System.IntPtr taskPtr, string error)
        {
            if (taskPtr == IntPtr.Zero)
            {
                UnityEngine.Debug.LogError($"[JestSDK] HandleError received null pointer. Error: {error}");
                return;
            }
            GCHandle handle = GCHandle.FromIntPtr(taskPtr);
            var task = (JestSDKTask)handle.Target;
            task.SetException(new System.Exception(error));
            handle.Free();
        }

        [Preserve]
        [MonoPInvokeCallback(typeof(System.Action<System.IntPtr>))]
        public static void HandleSuccess(System.IntPtr taskPtr)
        {
            if (taskPtr == IntPtr.Zero)
            {
                UnityEngine.Debug.LogError("[JestSDK] HandleSuccess received null pointer");
                return;
            }
            GCHandle handle = GCHandle.FromIntPtr(taskPtr);
            var task = (JestSDKTask)handle.Target;
            task.SetResult();
            handle.Free();
        }

        public static void HandleSuccess<T>(System.IntPtr taskPtr, T result)
        {
            if (taskPtr == IntPtr.Zero)
            {
                UnityEngine.Debug.LogError($"[JestSDK] HandleSuccess<{typeof(T).Name}> received null pointer");
                return;
            }
            GCHandle handle = GCHandle.FromIntPtr(taskPtr);
            var task = (JestSDKTask<T>)handle.Target;
            task.SetResult(result);
            handle.Free();
        }

        public static void HandleError<T>(System.IntPtr taskPtr, string error)
        {
            if (taskPtr == IntPtr.Zero)
            {
                UnityEngine.Debug.LogError($"[JestSDK] HandleError<{typeof(T).Name}> received null pointer. Error: {error}");
                return;
            }
            GCHandle handle = GCHandle.FromIntPtr(taskPtr);
            var task = (JestSDKTask<T>)handle.Target;
            task.SetException(new System.Exception(error));
            handle.Free();
        }
    }
}
