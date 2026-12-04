using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace com.jest.sdk
{
    public enum PurchaseReult
    {
        success,
        error
    }

    /// <summary>
    /// ScriptableObject implementation of <see cref="IBridgeMock"/> for testing and debugging purposes.
    /// Allows simulation of player data, events, notifications, and purchase flows within the Unity Editor.
    /// </summary>
    [CreateAssetMenu(fileName = "JestSDKMock", menuName = "JestSDK/Mock")]
    public class ScriptableMock : ScriptableObject, IBridgeMock
    {
        [SerializeField] private string _playerId;
        [SerializeField] private bool _isRegistered;
        [SerializeField] private List<ValuePair> _values;

        [Header("Notifications")]
        [SerializeField] private List<RichNotifications.Options> _notificationsV2;

        [Header("Entry Payload")]
        [SerializeField] private List<ValuePair> _entryPayload;

        private EntrySource _entrySource = new EntrySource { Type = "direct" };

        [Header("Payment")]
        [Tooltip("Select purchase response")]
        [SerializeField] private PurchaseReult _purchaseResult;

        [Tooltip("Select incomplete purchase response")]
        [SerializeField] private PurchaseReult _purchaseCompleteResult;

        [Header("Haptics")]
        [Tooltip("Haptics capability reported to the game; vibrate requests are accepted unless None")]
        [SerializeField] private HapticsCapability _hapticsCapability;

        /// <summary>
        /// Gets the unique identifier for the player.
        /// </summary>
        public string playerId => _playerId;

        /// <summary>
        /// Gets all serialized player data as a JSON string.
        /// </summary>
        public string playerData => JsonUtility.ToJson(this, true);

        /// <summary>
        /// Gets whether the player is registered, represented as a string value.
        /// </summary>
        public string isRegistered => _isRegistered.ToString();

        /// <summary>
        /// Gets the player's display username (mock: empty string).
        /// </summary>
        public string username => "";

        /// <summary>
        /// Gets the player's avatar URL (mock: empty string).
        /// </summary>
        public string avatarUrl => "";

        public PurchaseReult purchaseResult => _purchaseResult;
        public PurchaseReult purchaseCompleteResult => _purchaseCompleteResult;

        /// <summary>
        /// Retrieves a player value by its key.
        /// </summary>
        public string GetPlayerValue(string key)
        {
            return _values.Find(vp => vp.key == key).value;
        }

        /// <summary>
        /// Sets a player value with the specified key.
        /// </summary>
        public void SetPlayerValue(string key, string value)
        {
            int index = _values.FindIndex(vp => vp.key == key);
            var pair = new ValuePair { key = key, value = value };

            if (index >= 0)
                _values[index] = pair;
            else
                _values.Add(pair);
        }

        /// <summary>
        /// Deletes a player value with the specified key.
        /// </summary>
        public void DeletePlayerValue(string key)
        {
            _values.RemoveAll(vp => vp.key == key);
        }

        /// <summary>
        /// Schedules a rich notification using the provided options.
        /// </summary>
        public void ScheduleNotificationV2(string options)
        {
            _notificationsV2.Add(RichNotifications.Options.FromJson(options));
        }

        /// <summary>
        /// Unschedules a version 2 notification using the specified key.
        /// </summary>
        public void UnscheduleNotificationV2(string key)
        {
            _notificationsV2.RemoveAll(n => n.identifier == key);
        }

        /// <summary>
        /// Retrieves all scheduled rich notifications.
        /// </summary>
        public List<string> GetNotificationsV2()
        {
            return _notificationsV2.Select(n => n.ToJson()).ToList();
        }

        /// <summary>
        /// Retrieves the game-specific entry payload used to launch the game.
        /// </summary>
        public string GetEntryPayload()
        {
            var result = new Dictionary<string, object>();
            foreach (var pair in _entryPayload)
            {
                if (!result.ContainsKey(pair.key))
                    result.Add(pair.key, pair.value);
            }

            return Convert.ToString(result);
        }

        /// <summary>
        /// Sets the game-specific entry payload.
        /// </summary>
        public void SetEntryPayload(Dictionary<string, object> payload)
        {
            foreach (var pair in payload)
            {
                _entryPayload.Add(new ValuePair { key = pair.Key, value = pair.Value.ToString() });
            }
        }

        /// <summary>
        /// Retrieves how the player entered the current game session.
        /// </summary>
        public string GetEntrySource()
        {
            return Convert.ToString(_entrySource);
        }

        /// <summary>
        /// Sets the entry source returned by <see cref="GetEntrySource"/>.
        /// </summary>
        public void SetEntrySource(EntrySource source)
        {
            _entrySource = source;
        }

        /// <summary>
        /// Marks the user as logged in and updates the entry payload using the provided data.
        /// </summary>
        public void Login(string payload)
        {
            _isRegistered = true;
            Dictionary<string, object> payloadDictionary = Convert.FromString<Dictionary<string, object>>(payload);
            SetEntryPayload(payloadDictionary);
        }

        /// <summary>
        /// Retrieves available in-app purchase products.
        /// </summary>
        public string GetProducts()
        {
            return "[{\"sku\":\"gems_100\",\"name\":\"100 Gems\",\"description\":\"Get 100 gems to use in the game\",\"price\":99.0,\"currency\":\"USD\"},{\"sku\":\"gems_500\",\"name\":\"500 Gems\",\"description\":\"Get 500 gems to use in the game\",\"price\":499.0,\"currency\":\"USD\"}]";
        }

        /// <summary>
        /// Retrieves the in-app purchase response.
        /// </summary>
        public string GetPurchaseResponse(string sku)
        {
            switch (_purchaseResult)
            {
                case PurchaseReult.success:
                    return $"{{\"result\":\"success\",\"purchase\":{{\"purchaseToken\":\"mock_token_bcwux13xvm4\",\"productSku\":\"{sku}\",\"credits\":99,\"createdAt\":1761729039,\"completedAt\":null,\"estimatedRevenue\":85.8,\"price\":99.0,\"currency\":\"USD\"}},\"purchaseSigned\":\"JWS\"}}";
                default:
                    return "{\"result\":\"error\",\"error\":\"internal_error\"}";
            }
        }

        /// <summary>
        /// Retrieves the incomplete purchase response.
        /// </summary>
        public string GetIncompletePurchaseResponse()
        {
            return "{\"hasMore\":false,\"purchasesSigned\":\"JWS\",\"purchases\":[{\"purchaseToken\":\"mock_token_bcwux13xvm4\",\"productSku\":\"gems_100\",\"credits\":99,\"createdAt\":1761729039,\"completedAt\":null,\"estimatedRevenue\":85.8,\"price\":99.0,\"currency\":\"USD\"}]}";
        }

        /// <summary>
        /// Retrieves the complete purchase response.
        /// </summary>
        public string GetPurchaseCompleteResponse()
        {
            switch (_purchaseCompleteResult)
            {
                case PurchaseReult.success:
                    return "{\"result\":\"success\"}";
                default:
                    return "{\"result\":\"error\",\"error\":\"internal_error\"}";
            }
        }

        /// <summary>
        /// Opens a referral share dialog with the specified options.
        /// </summary>
        public void OpenReferralDialog(string optionsJson)
        {
            Debug.Log($"[JestSDK] OpenReferralDialog {optionsJson}");
        }

        /// <summary>
        /// Retrieves the list referrals response.
        /// </summary>
        public string GetListReferralsResponse()
        {
            return "{\"referrals\":[{\"reference\":\"mock-ref\",\"registrations\":[{\"playerId\":\"user1\",\"joinedAt\":\"2026-01-01T00:00:00Z\"}]}],\"referralsSigned\":\"mock_signed\"}";
        }

        /// <summary>
        /// Retrieves the share image response.
        /// </summary>
        public string GetShareImageResponse(string optionsJson)
        {
            Debug.Log($"[JestSDK] ShareImage {optionsJson}");
            return "{\"canceled\":false}";
        }

        /// <summary>
        /// Returns one stand-in chat room.
        /// </summary>
        public string GetListMyChatRoomsResponse()
        {
            Debug.Log("[JestSDK] ListMyChatRooms");
            return "{\"rooms\":[{\"room\":\"private-mock-guild\",\"name\":\"The Guild\",\"hasUnread\":false}]}";
        }

        /// <summary>
        /// Logs an open chat room request; only the stand-in room and the game's own room open.
        /// </summary>
        public string GetOpenChatRoomResponse(string room)
        {
            Debug.Log($"[JestSDK] OpenChatRoom {room}");
            var opened = string.IsNullOrEmpty(room) || room == "private-mock-guild";
            return opened ? "{\"opened\":true}" : "{\"opened\":false}";
        }

        /// <summary>
        /// Logs a redirect to game request.
        /// </summary>
        public void RedirectToGame(string optionsJson)
        {
            Debug.Log($"[JestSDK] RedirectToGame {optionsJson}");
        }

        /// <summary>
        /// Logs an open legal page request.
        /// </summary>
        public void OpenLegalPage(string page)
        {
            Debug.Log($"[JestSDK] OpenLegalPage {page}");
        }

        /// <summary>
        /// Returns mock signed player response.
        /// </summary>
        public string GetPlayerSignedResponse()
        {
            return $"{{\"player\":{{\"playerId\":\"{_playerId}\",\"registered\":{_isRegistered.ToString().ToLower()},\"username\":null,\"avatarUrl\":null}},\"playerSigned\":\"mock_signed_data\"}}";
        }

        /// <summary>
        /// Returns a mock subscription checkout response indicating cancel.
        /// </summary>
        public string GetSubscriptionResponse()
        {
            return "{\"result\":\"cancel\"}";
        }

        /// <summary>
        /// Returns a mock subscriptions list response.
        /// </summary>
        public string GetSubscriptionsResponse()
        {
            return "{\"subscriptions\":[{\"sku\":\"premium\",\"displayName\":\"Premium Subscription\",\"displayDescription\":\"Unlock premium features and exclusive content.\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"inactive\",\"trialEligible\":true,\"introOffer\":null},{\"sku\":\"intro\",\"displayName\":\"Intro Subscription\",\"displayDescription\":\"Half price for the first three months.\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"inactive\",\"trialEligible\":false,\"introOffer\":{\"price\":4.99,\"durationPeriods\":3}}],\"signed\":\"\"}";
        }

        /// <summary>
        /// Returns a mock cancel subscription response.
        /// </summary>
        public string GetCancelSubscriptionResponse()
        {
            return "{\"result\":\"cancel\"}";
        }

        /// <summary>
        /// Returns a mock claim retention offer response indicating not eligible.
        /// </summary>
        public string GetClaimRetentionOfferResponse()
        {
            return "{\"result\":\"error\",\"error\":\"not_eligible\"}";
        }

        /// <summary>
        /// Logs a vibration request and accepts it unless the configured capability is None.
        /// </summary>
        public bool Vibrate(string patternJson)
        {
            Debug.Log($"[JestSDKMock] Vibrate {patternJson}");
            return _hapticsCapability != HapticsCapability.None;
        }

        /// <summary>
        /// Returns the configured haptics capability.
        /// </summary>
        public string GetHapticsCapability()
        {
            return _hapticsCapability.ToString().ToLowerInvariant();
        }

#if UNITY_EDITOR
        private void OnEnable()
        {
            Debug.Log("[JestSDKMock] Enabled");
            JsBridge.SetMock(this);
        }

        private void OnDisable()
        {
            Debug.Log("[JestSDKMock] Disabled");
            JsBridge.SetMock(null);
        }
#endif

        /// <summary>
        /// Represents a key-value pair used for storing player values, events, and payload entries.
        /// </summary>
        [System.Serializable]
        public struct ValuePair
        {
            /// <summary>
            /// The key of the pair.
            /// </summary>
            public string key;

            /// <summary>
            /// The value associated with the key.
            /// </summary>
            public string value;
        }
    }
}
