using System.Collections.Generic;

namespace com.jest.sdk
{
    /// <summary>
    /// Defines the contract for mocking bridge functionality in the Jest SDK.
    /// Provides mock implementations for player data management, notifications, and event tracking.
    /// </summary>
    public interface IBridgeMock
    {
        /// <summary>
        /// Gets the unique identifier for the current player.
        /// </summary>
        string playerId { get; }

        /// <summary>
        /// Gets the serialized player data as a JSON string.
        /// </summary>
        string playerData { get; }

        /// <summary>
        /// Gets the registration status of the current player.
        /// </summary>
        string isRegistered { get; }

        /// <summary>
        /// Gets the player's display username, or empty string if not set.
        /// </summary>
        string username { get; }

        /// <summary>
        /// Gets the player's avatar URL, or empty string if not set.
        /// </summary>
        string avatarUrl { get; }

        /// <summary>
        /// Retrieves a stored player value by its key.
        /// </summary>
        /// <param name="key">The key of the value to retrieve.</param>
        /// <returns>The stored value associated with the specified key.</returns>
        string GetPlayerValue(string key);

        /// <summary>
        /// Stores a player value with the specified key.
        /// </summary>
        /// <param name="key">The key under which to store the value.</param>
        /// <param name="value">The value to store.</param>
        void SetPlayerValue(string key, string value);

        /// <summary>
        /// Deletes a player value with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to delete.</param>
        void DeletePlayerValue(string key);

        /// <summary>
        /// Schedules a rich notification with the specified options.
        /// </summary>
        /// <param name="options">A JSON string containing the notification options.</param>
        void ScheduleNotificationV2(string options);

        /// <summary>
        /// Unschedules a version 2 notification using the specified key.
        /// </summary>
        /// <param name="key">The key of the notification to unschedule.</param>
        void UnscheduleNotificationV2(string key);

        /// <summary>
        /// Retrieves all scheduled rich notifications.
        /// </summary>
        /// <returns>A list of notification data as JSON strings.</returns>
        List<string> GetNotificationsV2();

        /// <summary>
        /// Retrieves the game-specific entry payload used to launch the game.
        /// </summary>
        /// <returns>A JSON string containing the entry payload.</returns>
        string GetEntryPayload();

        /// <summary>
        /// Sets the game-specific entry payload.
        /// </summary>
        /// <param name="payload">A dictionary containing the payload data.</param>
        void SetEntryPayload(Dictionary<string, object> payload);

        /// <summary>
        /// Retrieves how the player entered the current game session.
        /// </summary>
        /// <returns>A JSON string containing the entry source.</returns>
        string GetEntrySource();

        /// <summary>
        /// Sets the entry source returned by <see cref="GetEntrySource"/>.
        /// </summary>
        /// <param name="source">The entry source to report.</param>
        void SetEntrySource(EntrySource source);

        /// <summary>
        /// Marks the user as logged in.
        /// </summary>
        /// <param name="payload">A JSON string containing login payload data.</param>
        void Login(string payload);

        /// <summary>
        /// Retrieves available in-app purchase products.
        /// </summary>
        /// <returns>A JSON string containing product data.</returns>
        string GetProducts();

        /// <summary>
        /// Retrieves the in-app purchase response.
        /// </summary>
        /// <param name="sku">The product SKU that was requested for purchase.</param>
        /// <returns>A JSON string containing purchase response data.</returns>
        string GetPurchaseResponse(string sku);

        /// <summary>
        /// Retrieves the incomplete purchase response.
        /// </summary>
        /// <returns>A JSON string containing incomplete purchase response data.</returns>
        string GetIncompletePurchaseResponse();

        /// <summary>
        /// Retrieves the complete purchase response.
        /// </summary>
        /// <returns>A JSON string containing complete purchase response data.</returns>
        string GetPurchaseCompleteResponse();

        /// <summary>
        /// Opens a referral share dialog with the specified options.
        /// </summary>
        /// <param name="optionsJson">A JSON string containing the referral options.</param>
        void OpenReferralDialog(string optionsJson);

        /// <summary>
        /// Retrieves the list referrals response.
        /// </summary>
        /// <returns>A JSON string containing referral data.</returns>
        string GetListReferralsResponse();

        /// <summary>
        /// Retrieves the share image response.
        /// </summary>
        /// <param name="optionsJson">A JSON string containing the share image options.</param>
        /// <returns>A JSON string containing the share image response data.</returns>
        string GetShareImageResponse(string optionsJson);

        /// <summary>
        /// Retrieves the player's chat rooms.
        /// </summary>
        /// <returns>A JSON string with a <c>rooms</c> array.</returns>
        string GetListMyChatRoomsResponse();

        /// <summary>
        /// Retrieves the result of opening a chat room.
        /// </summary>
        /// <param name="room">The room id, or an empty string for the game's own room.</param>
        /// <returns>A JSON string with an <c>opened</c> flag.</returns>
        string GetOpenChatRoomResponse(string room);

        /// <summary>
        /// Redirects to another game or the flagship game.
        /// </summary>
        /// <param name="optionsJson">A JSON string containing redirect options.</param>
        void RedirectToGame(string optionsJson);

        /// <summary>
        /// Opens a legal page (privacy policy, terms of service, or copyright).
        /// </summary>
        /// <param name="page">The page type: "privacy", "terms", or "copyright".</param>
        void OpenLegalPage(string page);

        /// <summary>
        /// Retrieves the signed player response for server verification.
        /// </summary>
        /// <returns>A JSON string containing signed player data.</returns>
        string GetPlayerSignedResponse();

        /// <summary>
        /// Retrieves the subscription checkout response.
        /// </summary>
        /// <returns>A JSON string containing subscription response data.</returns>
        string GetSubscriptionResponse();

        /// <summary>
        /// Retrieves the subscriptions list response.
        /// </summary>
        /// <returns>A JSON string containing subscriptions and signed payload.</returns>
        string GetSubscriptionsResponse();

        /// <summary>
        /// Retrieves the cancel subscription response.
        /// </summary>
        /// <returns>A JSON string containing cancel subscription response data.</returns>
        string GetCancelSubscriptionResponse();

        /// <summary>
        /// Retrieves the claim retention offer response.
        /// </summary>
        /// <returns>A JSON string containing claim retention offer response data.</returns>
        string GetClaimRetentionOfferResponse();

        /// <summary>
        /// Requests a device vibration.
        /// </summary>
        /// <param name="patternJson">A JSON array of alternating vibration and pause durations in milliseconds.</param>
        /// <returns>Whether the request was accepted.</returns>
        bool Vibrate(string patternJson);

        /// <summary>
        /// Retrieves which kind of haptics the device supports.
        /// </summary>
        /// <returns>One of "none", "vibrate", or "tap".</returns>
        string GetHapticsCapability();
    }
}
