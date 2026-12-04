using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace com.jest.sdk
{
    /// <summary>
    /// Mock implementation of <see cref="IBridgeMock"/> for testing and development.
    /// Provides in-memory storage for events, player values, and notifications without platform dependencies.
    /// </summary>
    public class TestBridgeMock : IBridgeMock
    {
        private readonly Dictionary<string, string> _playerValues = new();
        private readonly List<string> _notificationsV2 = new();
        private string _entryPayload;
        private EntrySource _entrySource = new EntrySource { Type = "direct" };

        /// <summary>
        /// Gets the unique identifier for the player.
        /// </summary>
        public string playerId { get; }

        /// <summary>
        /// Gets all serialized player data as a JSON string.
        /// </summary>
        public string playerData => JsonUtility.ToJson(this, true);

        /// <summary>
        /// Gets the registration status of the player as a string representation.
        /// </summary>
        public string isRegistered { get; private set; }

        /// <summary>
        /// Gets the player's display username (mock: empty string).
        /// </summary>
        public string username { get; set; } = "";

        /// <summary>
        /// Gets the player's avatar URL (mock: empty string).
        /// </summary>
        public string avatarUrl { get; set; } = "";

        public PurchaseReult purchaseResult { get; set; }
        public PurchaseReult purchaseCompleteResult { get; set; }

        /// <summary>
        /// Raw BeginSubscription response JSON. When null, defaults to a "cancel" result.
        /// Set to a "success" or "error" payload to exercise those paths in tests.
        /// </summary>
        public string subscriptionResponse { get; set; }

        /// <summary>
        /// Raw CancelSubscription response JSON. When null, defaults to a "cancel" result.
        /// </summary>
        public string cancelSubscriptionResponse { get; set; }

        /// <summary>
        /// Raw ClaimRetentionOffer response JSON. When null, defaults to a "not_eligible" error.
        /// Set to a "success" or other "error" payload to exercise those paths in tests.
        /// </summary>
        public string claimRetentionOfferResponse { get; set; }

        /// <summary>
        /// Haptics capability reported to the game. Vibrate requests are accepted unless this is None.
        /// </summary>
        public HapticsCapability hapticsCapability { get; set; }

        /// <summary>
        /// Every pattern passed to Vibrate, in call order.
        /// </summary>
        public List<int[]> vibratePatterns { get; } = new();


        /// <summary>
        /// Initializes a new instance of the <see cref="TestBridgeMock"/> class.
        /// </summary>
        /// <param name="playerId">The unique identifier for the player.</param>
        /// <param name="isRegistered">Indicates whether the player is registered.</param>
        public TestBridgeMock(string playerId, bool isRegistered)
        {
            this.playerId = playerId;
            this.isRegistered = isRegistered.ToString();
        }

        /// <summary>
        /// Retrieves a player value by its key.
        /// </summary>
        /// <param name="key">The key of the value to retrieve.</param>
        /// <returns>The stored value if found; otherwise, an empty string.</returns>
        public string GetPlayerValue(string key)
        {
            return _playerValues.TryGetValue(key, out var value) ? value : "";
        }

        /// <summary>
        /// Sets a player value with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to set.</param>
        /// <param name="value">The value to store.</param>
        public void SetPlayerValue(string key, string value)
        {
            _playerValues[key] = value;
        }

        /// <summary>
        /// Deletes a player value with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to delete.</param>
        public void DeletePlayerValue(string key)
        {
            _playerValues.Remove(key);
        }

        /// <summary>
        /// Schedules a rich notification using the provided options.
        /// </summary>
        /// <param name="options">A JSON string containing the notification options.</param>
        public void ScheduleNotificationV2(string options)
        {
            _notificationsV2.Add(options);
        }

        /// <summary>
        /// Unschedules a version 2 notification using the specified key.
        /// </summary>
        /// <param name="key">The identifier of the notification to unschedule.</param>
        public void UnscheduleNotificationV2(string key)
        {
            _notificationsV2.RemoveAll(n => {
                var parsed = JsonConvert.DeserializeObject<Dictionary<string, object>>(n);
                return parsed != null && parsed.TryGetValue("identifier", out var id) && id?.ToString() == key;
            });
        }

        /// <summary>
        /// Retrieves all scheduled rich notifications.
        /// </summary>
        /// <returns>A list of notification data in JSON format.</returns>
        public List<string> GetNotificationsV2()
        {
            return _notificationsV2.ToList();
        }

        /// <summary>
        /// Retrieves the game-specific entry payload used to launch the game.
        /// </summary>
        /// <returns>A JSON string representing the entry payload.</returns>
        public string GetEntryPayload()
        {
            return _entryPayload;
        }

        /// <summary>
        /// Sets the game-specific entry payload.
        /// </summary>
        /// <param name="payload">A dictionary containing the payload data.</param>
        public void SetEntryPayload(Dictionary<string, object> payload)
        {
            _entryPayload = Convert.ToString(payload);
        }

        /// <summary>
        /// Retrieves how the player entered the current game session.
        /// </summary>
        /// <returns>A JSON string representing the entry source.</returns>
        public string GetEntrySource()
        {
            return Convert.ToString(_entrySource);
        }

        /// <summary>
        /// Sets the entry source returned by <see cref="GetEntrySource"/>.
        /// </summary>
        /// <param name="source">The entry source to report.</param>
        public void SetEntrySource(EntrySource source)
        {
            _entrySource = source;
        }

        /// <summary>
        /// Marks the user as logged in and stores the provided payload.
        /// </summary>
        /// <param name="payload">A JSON string representing login payload data.</param>
        public void Login(string payload)
        {
            isRegistered = true.ToString();
            _entryPayload = payload;
        }

        /// <summary>
        /// Retrieves available in-app purchase products.
        /// </summary>
        /// <returns>A JSON string representing product data.</returns>
        public string GetProducts()
        {
            return "[{\"sku\":\"gems_100\",\"name\":\"100 Gems\",\"description\":\"Get 100 gems to use in the game\",\"price\":99.0,\"currency\":\"USD\"}]";
        }

        /// <summary>
        /// Retrieves the in-app purchase response.
        /// </summary>
        /// <param name="sku">The product SKU that was requested for purchase.</param>
        /// <returns>A JSON string representing purchase response data.</returns>
        public string GetPurchaseResponse(string sku)
        {
            switch (purchaseResult)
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
        /// <returns>A JSON string representing incomplete purchase response data.</returns>
        public string GetIncompletePurchaseResponse()
        {
            return "{\"hasMore\":false,\"purchasesSigned\":\"JWS\",\"purchases\":[{\"purchaseToken\":\"mock_token_bcwux13xvm4\",\"productSku\":\"gems_100\",\"credits\":99,\"createdAt\":1761729039,\"completedAt\":null,\"estimatedRevenue\":85.8,\"price\":99.0,\"currency\":\"USD\"}]}";
        }

        /// <summary>
        /// Retrieves the complete purchase response.
        /// </summary>
        /// <returns>A JSON string representing complete purchase response data.</returns>
        public string GetPurchaseCompleteResponse()
        {
            switch (purchaseCompleteResult)
            {
                case PurchaseReult.success:
                    return "{\"result\":\"success\"}";
                default:
                    return "{\"result\":\"error\",\"error\":\"internal_error\"}";
            }
        }

        /// <summary>
        /// The most recent referral options JSON passed to <see cref="OpenReferralDialog"/>.
        /// Exposed so tests can assert what the bridge layer forwarded.
        /// </summary>
        public string lastReferralOptionsJson { get; private set; }

        /// <summary>
        /// Records an open referral dialog request.
        /// </summary>
        /// <param name="optionsJson">The referral options in JSON format.</param>
        public void OpenReferralDialog(string optionsJson)
        {
            lastReferralOptionsJson = optionsJson;
        }

        /// <summary>
        /// Retrieves the list referrals response.
        /// </summary>
        /// <returns>A JSON string containing mock referral data.</returns>
        public string GetListReferralsResponse()
        {
            return "{\"referrals\":[{\"reference\":\"test-ref-123\",\"registrations\":[{\"playerId\":\"user1\",\"joinedAt\":\"2026-01-01T00:00:00Z\"},{\"playerId\":\"user2\",\"joinedAt\":\"2026-01-02T00:00:00Z\"}]}],\"referralsSigned\":\"mock_signed_data\"}";
        }

        /// <summary>
        /// The most recent share image options JSON passed to <see cref="GetShareImageResponse"/>.
        /// Exposed so tests can assert what the bridge layer forwarded.
        /// </summary>
        public string lastShareImageOptionsJson { get; private set; }

        /// <summary>
        /// Raw ShareImage response JSON. When null, defaults to a not-canceled result.
        /// Set to a canceled or error payload to exercise those paths in tests.
        /// </summary>
        public string shareImageResponse { get; set; }

        /// <summary>
        /// Records a share image request and returns the mock response.
        /// </summary>
        /// <param name="optionsJson">The share image options in JSON format.</param>
        /// <returns>A JSON string containing mock share image response data.</returns>
        public string GetShareImageResponse(string optionsJson)
        {
            lastShareImageOptionsJson = optionsJson;
            return shareImageResponse ?? "{\"canceled\":false}";
        }

        /// <summary>
        /// Raw ListMyChatRooms response JSON. When null, defaults to an empty list.
        /// </summary>
        public string listMyChatRoomsResponse { get; set; }

        /// <summary>
        /// The most recent room id passed to <see cref="GetOpenChatRoomResponse"/>.
        /// </summary>
        public string lastOpenChatRoom { get; private set; }

        /// <summary>
        /// Raw OpenChatRoom response JSON. When null, defaults to opened.
        /// </summary>
        public string openChatRoomResponse { get; set; }

        /// <summary>
        /// Returns the mock chat room list.
        /// </summary>
        public string GetListMyChatRoomsResponse()
        {
            return listMyChatRoomsResponse ?? "{\"rooms\":[]}";
        }

        /// <summary>
        /// Records the requested room and returns the mock response.
        /// </summary>
        public string GetOpenChatRoomResponse(string room)
        {
            lastOpenChatRoom = room;
            return openChatRoomResponse ?? "{\"opened\":true}";
        }

        /// <summary>
        /// Logs a redirect to game request.
        /// </summary>
        /// <param name="optionsJson">The redirect options in JSON format.</param>
        public void RedirectToGame(string optionsJson)
        {
            // Mock implementation - no-op
        }

        /// <summary>
        /// Logs an open legal page request.
        /// </summary>
        /// <param name="page">The page type.</param>
        public void OpenLegalPage(string page)
        {
            // Mock implementation - no-op
        }

        /// <summary>
        /// Returns mock signed player response.
        /// </summary>
        /// <returns>A JSON string containing mock signed player data.</returns>
        public string GetPlayerSignedResponse()
        {
            return $"{{\"player\":{{\"playerId\":\"{playerId}\",\"registered\":{isRegistered.ToLower()},\"username\":null,\"avatarUrl\":null}},\"playerSigned\":\"mock_signed_data\"}}";
        }

        /// <summary>
        /// Retrieves the subscription checkout response.
        /// </summary>
        /// <returns>A JSON string representing subscription response data.</returns>
        public string GetSubscriptionResponse()
        {
            return subscriptionResponse ?? "{\"result\":\"cancel\"}";
        }

        /// <summary>
        /// Retrieves the subscriptions list response.
        /// </summary>
        /// <returns>A JSON string containing subscriptions and signed payload.</returns>
        public string GetSubscriptionsResponse()
        {
            return "{\"subscriptions\":[{\"sku\":\"premium\",\"displayName\":\"Premium Subscription\",\"displayDescription\":\"Unlock premium features and exclusive content.\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"inactive\",\"trialEligible\":true,\"introOffer\":null},{\"sku\":\"intro\",\"displayName\":\"Intro Subscription\",\"displayDescription\":\"Half price for the first three months.\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"inactive\",\"trialEligible\":false,\"introOffer\":{\"price\":4.99,\"durationPeriods\":3}}],\"signed\":\"\"}";
        }

        /// <summary>
        /// Retrieves the cancel subscription response.
        /// </summary>
        /// <returns>A JSON string representing cancel subscription response data.</returns>
        public string GetCancelSubscriptionResponse()
        {
            return cancelSubscriptionResponse ?? "{\"result\":\"cancel\"}";
        }

        /// <summary>
        /// Retrieves the claim retention offer response.
        /// </summary>
        /// <returns>A JSON string representing claim retention offer response data.</returns>
        public string GetClaimRetentionOfferResponse()
        {
            return claimRetentionOfferResponse ?? "{\"result\":\"error\",\"error\":\"not_eligible\"}";
        }

        /// <summary>
        /// Records the vibration pattern and accepts it unless <see cref="hapticsCapability"/> is None.
        /// </summary>
        /// <param name="patternJson">A JSON array of alternating vibration and pause durations in milliseconds.</param>
        /// <returns>Whether the request was accepted.</returns>
        public bool Vibrate(string patternJson)
        {
            vibratePatterns.Add(JsonConvert.DeserializeObject<int[]>(patternJson));
            return hapticsCapability != HapticsCapability.None;
        }

        /// <summary>
        /// Retrieves the haptics capability.
        /// </summary>
        /// <returns>The wire value of <see cref="hapticsCapability"/>.</returns>
        public string GetHapticsCapability()
        {
            return hapticsCapability.ToString().ToLowerInvariant();
        }
    }
}
