using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.jest.sdk
{
    /// <summary>
    /// Main entry point for the Jest SDK, implemented as a Singleton.
    /// </summary>
    public sealed class JestSDK
    {
        /// <summary>
        /// Global access point to the JestSDK instance.
        /// </summary>
        public static readonly JestSDK Instance = new JestSDK();

        // Private constructor prevents external instantiation.
        private JestSDK() { }

        /// <summary>
        /// Provides access to rich notification management functionality.
        /// </summary>
        public readonly RichNotifications RichNotifications = new();

        /// <summary>
        /// Provides access to player-related functionality and data.
        /// </summary>
        public readonly Player Player = new();

        /// <summary>
        /// Provides access to purchase related functionality and data.
        /// </summary>
        public readonly Payment Payment = new();

        /// <summary>
        /// Provides access to referral functionality and statistics.
        /// </summary>
        public readonly Referrals Referrals = new();

        /// <summary>
        /// Provides access to navigation functionality for redirecting between games.
        /// </summary>
        public readonly Navigation Navigation = new();

        /// <summary>
        /// Provides access to social/profile helpers.
        /// </summary>
        public readonly Social Social = new();

        /// <summary>
        /// Provides access to the player's chat rooms and the platform's chat screen.
        /// </summary>
        public readonly Chat Chat = new();

        /// <summary>
        /// Provides access to internal/experimental SDK functionality.
        /// These methods may change without notice.
        /// </summary>
        public readonly Internal Internal = new();

        /// <summary>
        /// Provides access to the platform registration overlay flow.
        /// </summary>
        public readonly RegistrationOverlay RegistrationOverlay = new();

        /// <summary>
        /// Provides access to app visibility and platform exit events.
        /// </summary>
        public readonly Lifecycle Lifecycle = new();

        /// <summary>
        /// Provides access to device vibration (beta).
        /// </summary>
        public readonly Haptics Haptics = new();

        /// <summary>
        /// Initializes the Jest SDK and ensures it's ready for use.
        /// </summary>
        /// <returns>A task that completes when the SDK is ready</returns>
        public JestSDKTask Init()
        {
            return JsBridge.Init();
        }

        /// <summary>
        /// Initializes the Jest SDK with the specified options.
        /// </summary>
        /// <param name="options">Configuration options for SDK initialization.</param>
        /// <returns>A task that completes when the SDK is ready</returns>
        public JestSDKTask Init(InitOptions options)
        {
            return JsBridge.Init(options?.AutoLoginReminders ?? true);
        }

        /// <summary>
        /// Retrieves the entry payload data associated with the current session entry.
        /// </summary>
        /// <returns>A dictionary containing the entry payload data</returns>
        public Dictionary<string, object> GetEntryPayload()
        {
            string payloadString = JsBridge.GetEntryPayload();
            if (string.IsNullOrEmpty(payloadString))
            {
                return new Dictionary<string, object>();
            }

            return Convert.FromString<Dictionary<string, object>>(payloadString);
        }

        /// <summary>
        /// Returns how the player entered this game session.
        /// </summary>
        /// <remarks>
        /// Entry sources describe the current entry, rather than the player's first acquisition.
        /// Unclassified entries return <c>unknown</c>. Editor mocks return <c>direct</c>.
        /// </remarks>
        /// <returns>The entry source; read <see cref="EntrySource.Type"/> before its other fields.</returns>
        public EntrySource GetEntrySource()
        {
            string sourceString = JsBridge.GetEntrySource();
            if (string.IsNullOrEmpty(sourceString))
            {
                return new EntrySource { Type = "unknown" };
            }

            return Convert.FromString<EntrySource>(sourceString) ?? new EntrySource { Type = "unknown" };
        }

        /// <summary>
        /// Starts the platform login flow and completes when the player dismisses the
        /// login popup. Resolves immediately if the player is already registered.
        /// </summary>
        /// <param name="payload">Optional entry payload data to pass during login.</param>
        /// <returns>A task that completes when the login popup is dismissed.</returns>
        public JestSDKTask Login(Dictionary<string, object> payload = null)
        {
            if (Player.isRegistered)
            {
                // Already registered — nothing to log into; resolve immediately.
                var completed = new JestSDKTask();
                completed.SetResult();
                return completed;
            }

            string entryPayloadString = payload != null ? Convert.ToString(payload) : null;
            return JsBridge.Login(entryPayloadString);
        }

        /// <summary>
        /// Shows the platform registration overlay and returns actions that game UI can wire to login and close buttons.
        /// </summary>
        /// <param name="options">Optional overlay configuration.</param>
        /// <returns>A handle exposing the login and close actions for this overlay.</returns>
        public RegistrationOverlay.Handle ShowRegistrationOverlay(RegistrationOverlay.Options options = null)
        {
            return RegistrationOverlay.Show(options);
        }

        /// <summary>
        /// Opens the privacy policy page.
        /// </summary>
        /// <remarks>Internal use — not part of the supported public API.</remarks>
        public void OpenPrivacyPolicy()
        {
            JsBridge.OpenLegalPage("privacy");
        }

        /// <summary>
        /// Opens the terms of service page.
        /// </summary>
        /// <remarks>Internal use — not part of the supported public API.</remarks>
        public void OpenTermsOfService()
        {
            JsBridge.OpenLegalPage("terms");
        }

        /// <summary>
        /// Opens the copyright page.
        /// </summary>
        /// <remarks>Internal use — not part of the supported public API.</remarks>
        public void OpenCopyright()
        {
            JsBridge.OpenLegalPage("copyright");
        }

        /// <summary>
        /// Triggers debug registration flow. In WebGL, this posts a message to the parent window
        /// to bypass the normal login flow for testing purposes.
        /// </summary>
        public void DebugRegister()
        {
            JsBridge.DebugRegister();
        }

        /// <summary>
        /// Gets the value of a feature flag by key.
        /// </summary>
        /// <param name="key">The feature flag key to look up.</param>
        /// <returns>A task resolving to the flag value, or empty string if not found.</returns>
        public JestSDKTask<string> GetFeatureFlag(string key)
        {
            return JsBridge.GetFeatureFlag(key);
        }

        /// <summary>
        /// Reports loading progress to the platform loading screen overlay.
        /// Only works when the game's loading screen mode is set to "manual" in the management console.
        /// The overlay is shown automatically when the game loads in manual mode.
        /// </summary>
        /// <param name="progress">Loading progress from 0 to 100. Setting progress to 100 dismisses the overlay.</param>
        public void SetLoadingProgress(float progress)
        {
            JsBridge.SetLoadingProgress(progress);
        }

        /// <summary>
        /// Signals to the Jest platform that the game is fully loaded and ready to play.
        /// Also dismisses the manual loading overlay unless progress was already driven to 100.
        /// Safe to call multiple times — calls after the first are no-ops.
        /// </summary>
        public void MarkGameLoaded()
        {
            JsBridge.MarkGameLoaded();
        }

        /// <summary>
        /// Does nothing. The platform no longer collects a first-milestone signal, and the call
        /// is safe to remove.
        /// </summary>
        [Obsolete("Does nothing. The platform no longer collects a first-milestone signal, and the call is safe to remove.")]
        public void MarkFirstMilestone()
        {
        }

        /// <summary>
        /// Captures a custom analytics event.
        /// </summary>
        /// <param name="eventName">The name of the event to capture.</param>
        /// <param name="properties">Optional dictionary of event properties.</param>
        public void CaptureEvent(string eventName, Dictionary<string, object> properties = null)
        {
            if (string.IsNullOrWhiteSpace(eventName))
                throw new System.ArgumentException("eventName cannot be null or empty", nameof(eventName));
            string propertiesJson = properties != null ? Convert.ToString(properties) : null;
            JsBridge.CaptureEvent(eventName, propertiesJson);
        }

    }

    /// <summary>
    /// Configuration options for Jest SDK initialization.
    /// </summary>
    public class InitOptions
    {
        /// <summary>
        /// Whether to show automatic login reminder popups for unregistered users.
        /// When set to false, disables the platform's automatic login reminders.
        /// Manual login via <see cref="JestSDK.Login"/> is unaffected.
        /// Defaults to true.
        /// </summary>
        public bool AutoLoginReminders = true;
    }
}
