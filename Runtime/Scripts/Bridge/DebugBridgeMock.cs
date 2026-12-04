using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.jest.sdk
{
    /// <summary>
    /// Mock implementation of <see cref="IBridgeMock"/> that logs operations to the Unity console.
    /// Used for debugging and testing Jest SDK functionality without platform dependencies.
    /// </summary>
    public class DebugBridgeMock : IBridgeMock
    {
        /// <summary>
        /// Gets the unique identifier for the player.
        /// </summary>
        public string playerId { get; }

        /// <summary>
        /// Gets the serialized player data.
        /// </summary>
        public string playerData { get; }

        /// <summary>
        /// Gets a string indicating whether the player is registered.
        /// </summary>
        public string isRegistered { get; private set; }

        /// <summary>
        /// Gets the player's display username.
        /// </summary>
        public string username { get; private set; } = "";

        /// <summary>
        /// Gets the player's avatar URL.
        /// </summary>
        public string avatarUrl { get; private set; } = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugBridgeMock"/> class.
        /// </summary>
        /// <param name="playerId">The unique identifier for the player.</param>
        /// <param name="isRegistered">Indicates whether the player is registered.</param>
        public DebugBridgeMock(string playerId, bool isRegistered)
        {
            this.playerId = playerId;
            this.playerData = playerId;
            this.isRegistered = isRegistered.ToString();
        }

        /// <summary>
        /// Logs a player value retrieval request to the Unity console.
        /// </summary>
        /// <param name="key">The key of the value to retrieve.</param>
        /// <returns>The key itself as a mock value.</returns>
        public string GetPlayerValue(string key)
        {
            Debug.Log($"[JestSDK] GetPlayerValue {key}");
            return key;
        }

        /// <summary>
        /// Logs a rich notification scheduling request to the Unity console.
        /// </summary>
        /// <param name="options">The notification options in JSON format.</param>
        public void ScheduleNotificationV2(string options)
        {
            Debug.Log($"[JestSDK] ScheduleNotificationV2 {options}");
        }

        /// <summary>
        /// Logs a version 2 notification unscheduling request to the Unity console.
        /// </summary>
        /// <param name="key">The notification key.</param>
        public void UnscheduleNotificationV2(string key)
        {
            Debug.Log($"[JestSDK] UnscheduleNotificationV2 {key}");
        }

        /// <summary>
        /// Logs a player value update request to the Unity console.
        /// </summary>
        /// <param name="key">The key of the value to update.</param>
        /// <param name="value">The new value to assign.</param>
        public void SetPlayerValue(string key, string value)
        {
            Debug.Log($"[JestSDK] SetPlayerValue {key} {value}");
        }

        /// <summary>
        /// Logs a player value delete request to the Unity console.
        /// </summary>
        /// <param name="key">The key of the value to delete.</param>
        public void DeletePlayerValue(string key)
        {
            Debug.Log($"[JestSDK] DeletePlayerValue {key}");
        }

        /// <summary>
        /// Retrieves a list of scheduled rich notifications.
        /// </summary>
        /// <returns>An empty list representing mock notification data.</returns>
        public List<string> GetNotificationsV2()
        {
            return new List<string>();
        }

        /// <summary>
        /// Retrieves the game-specific entry payload used to launch the game.
        /// </summary>
        /// <returns>An empty JSON object representing mock entry payload data.</returns>
        public string GetEntryPayload()
        {
            return "{}";
        }

        /// <summary>
        /// Logs a request to set the game-specific entry payload.
        /// </summary>
        /// <param name="payload">A dictionary containing the payload data.</param>
        public void SetEntryPayload(Dictionary<string, object> payload)
        {
            Debug.Log($"[JestSDK] SetEntryPayload {Convert.ToString(payload)}");
        }

        /// <summary>
        /// Retrieves how the player entered the current game session.
        /// </summary>
        /// <returns>A direct entry, matching the HTML5 SDK's mock mode.</returns>
        public string GetEntrySource()
        {
            return "{\"type\":\"direct\"}";
        }

        /// <summary>
        /// Logs a request to set the entry source.
        /// </summary>
        /// <param name="source">The entry source to report.</param>
        public void SetEntrySource(EntrySource source)
        {
            Debug.Log($"[JestSDK] SetEntrySource {Convert.ToString(source)}");
        }

        /// <summary>
        /// Logs a user login event to the Unity console and updates registration status.
        /// </summary>
        /// <param name="payload">A JSON string representing the login payload.</param>
        public void Login(string payload)
        {
            isRegistered = true.ToString();
            Debug.Log($"[JestSDK] Logged In {isRegistered}");
        }

        /// <summary>
        /// Logs a product retrieval request to the Unity console.
        /// </summary>
        /// <returns>Mock product data with sample products.</returns>
        public string GetProducts()
        {
            Debug.Log($"[JestSDK] GetProducts");
            return "[{\"sku\":\"gems_100\",\"name\":\"100 Gems\",\"description\":\"Get 100 gems to use in the game\",\"price\":99.0,\"currency\":\"USD\"},{\"sku\":\"gems_500\",\"name\":\"500 Gems\",\"description\":\"Get 500 gems to use in the game\",\"price\":499.0,\"currency\":\"USD\"}]";
        }

        /// <summary>
        /// Logs a purchase response retrieval request to the Unity console.
        /// </summary>
        /// <returns>Mock purchase response indicating success.</returns>
        public string GetPurchaseResponse(string sku)
        {
            Debug.Log($"[JestSDK] GetPurchaseResponse {sku}");
            return $"{{\"result\":\"success\",\"purchase\":{{\"purchaseToken\":\"mock_token_debug\",\"productSku\":\"{sku}\",\"credits\":99,\"createdAt\":1761729039,\"completedAt\":null,\"estimatedRevenue\":85.8,\"price\":99.0,\"currency\":\"USD\"}},\"purchaseSigned\":\"JWS\"}}";
        }

        /// <summary>
        /// Logs an incomplete purchase response retrieval request to the Unity console.
        /// </summary>
        /// <returns>Mock incomplete purchase data with an empty purchases array.</returns>
        public string GetIncompletePurchaseResponse()
        {
            Debug.Log($"[JestSDK] GetIncompletePurchaseResponse");
            return "{\"hasMore\":false,\"purchasesSigned\":\"JWS\",\"purchases\":[]}";
        }

        /// <summary>
        /// Logs a complete purchase response retrieval request to the Unity console.
        /// </summary>
        /// <returns>Mock complete purchase response indicating success.</returns>
        public string GetPurchaseCompleteResponse()
        {
            Debug.Log($"[JestSDK] GetPurchaseCompleteResponse");
            return "{\"result\":\"success\"}";
        }

        /// <summary>
        /// Logs an open referral dialog request to the Unity console.
        /// </summary>
        /// <param name="optionsJson">The referral options in JSON format.</param>
        public void OpenReferralDialog(string optionsJson)
        {
            Debug.Log($"[JestSDK] OpenReferralDialog {optionsJson}");
        }

        /// <summary>
        /// Logs a list referrals request to the Unity console.
        /// </summary>
        /// <returns>An empty referrals response.</returns>
        public string GetListReferralsResponse()
        {
            Debug.Log("[JestSDK] GetListReferralsResponse");
            return "{\"referrals\":[],\"referralsSigned\":\"\"}";
        }

        /// <summary>
        /// Logs a share image request to the Unity console.
        /// </summary>
        /// <param name="optionsJson">The share image options in JSON format.</param>
        /// <returns>A mock share image response indicating the sheet was not canceled.</returns>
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
        /// Logs a redirect to game request to the Unity console.
        /// </summary>
        /// <param name="optionsJson">The redirect options in JSON format.</param>
        public void RedirectToGame(string optionsJson)
        {
            Debug.Log($"[JestSDK] RedirectToGame {optionsJson}");
        }

        /// <summary>
        /// Logs an open legal page request to the Unity console.
        /// </summary>
        /// <param name="page">The page type.</param>
        public void OpenLegalPage(string page)
        {
            Debug.Log($"[JestSDK] OpenLegalPage {page}");
        }

        /// <summary>
        /// Returns mock signed player response.
        /// </summary>
        /// <returns>A JSON string containing mock signed player data.</returns>
        public string GetPlayerSignedResponse()
        {
            Debug.Log("[JestSDK] GetPlayerSignedResponse");
            return $"{{\"player\":{{\"playerId\":\"{playerId}\",\"registered\":{isRegistered.ToLower()},\"username\":null,\"avatarUrl\":null}},\"playerSigned\":\"mock_signed_data\"}}";
        }

        /// <summary>
        /// Returns a mock subscription checkout response indicating cancel.
        /// </summary>
        /// <returns>A JSON string containing mock subscription response data.</returns>
        public string GetSubscriptionResponse()
        {
            Debug.Log("[JestSDK] GetSubscriptionResponse");
            return "{\"result\":\"cancel\"}";
        }

        /// <summary>
        /// Returns a mock subscriptions list response.
        /// </summary>
        /// <returns>A JSON string containing mock subscriptions and signed payload.</returns>
        public string GetSubscriptionsResponse()
        {
            Debug.Log("[JestSDK] GetSubscriptionsResponse");
            return "{\"subscriptions\":[{\"sku\":\"premium\",\"displayName\":\"Premium Subscription\",\"displayDescription\":\"Unlock premium features and exclusive content.\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"inactive\",\"trialEligible\":true,\"introOffer\":null},{\"sku\":\"intro\",\"displayName\":\"Intro Subscription\",\"displayDescription\":\"Half price for the first three months.\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"inactive\",\"trialEligible\":false,\"introOffer\":{\"price\":4.99,\"durationPeriods\":3}}],\"signed\":\"\"}";
        }

        /// <summary>
        /// Returns a mock cancel subscription response.
        /// </summary>
        /// <returns>A JSON string containing mock cancel subscription response data.</returns>
        public string GetCancelSubscriptionResponse()
        {
            Debug.Log("[JestSDK] GetCancelSubscriptionResponse");
            return "{\"result\":\"cancel\"}";
        }

        /// <summary>
        /// Returns a mock claim retention offer response indicating not eligible.
        /// </summary>
        /// <returns>A JSON string containing mock claim retention offer response data.</returns>
        public string GetClaimRetentionOfferResponse()
        {
            Debug.Log("[JestSDK] GetClaimRetentionOfferResponse");
            return "{\"result\":\"error\",\"error\":\"not_eligible\"}";
        }

        /// <summary>
        /// Logs a vibration request. The editor has nothing to vibrate, so it is never accepted.
        /// </summary>
        /// <param name="patternJson">A JSON array of alternating vibration and pause durations in milliseconds.</param>
        /// <returns>Always false.</returns>
        public bool Vibrate(string patternJson)
        {
            Debug.Log($"[JestSDK] Vibrate {patternJson}");
            return false;
        }

        /// <summary>
        /// Returns the haptics capability of the editor.
        /// </summary>
        /// <returns>Always "none".</returns>
        public string GetHapticsCapability()
        {
            return "none";
        }
    }
}
