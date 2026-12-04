using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System;
using System.Collections.Generic;
using com.jest.sdk;

namespace com.jest.sdk.Tests
{
    public class JestSDKAPITests
    {
        private TestBridgeMock _mock;

        private string testId = "test-player-id";

        [SetUp]
        public void Setup()
        {
            _mock = new TestBridgeMock(testId, true);
            JsBridge.SetMock(_mock);
            JestSDK.Instance.Init();
        }

        [Test]
        public void Player_GetId_ReturnsCorrectId()
        {
            Assert.That(JestSDK.Instance.Player.id, Is.EqualTo(testId));
        }

        [Test]
        public void Player_IsRegistered_ReturnsCorrectValue()
        {
            Assert.That(JestSDK.Instance.Player.isRegistered, Is.True);
        }

        [Test]
        public void Player_SetAndGetValue_WorksWithPrimitives()
        {
            JestSDK.Instance.Player.Set("bool", true);
            JestSDK.Instance.Player.Set("int", 42);
            JestSDK.Instance.Player.Set("float", 3.14f);
            JestSDK.Instance.Player.Set("string", "test");

            Assert.That(JestSDK.Instance.Player.Get<bool>("bool"), Is.True);
            Assert.That(JestSDK.Instance.Player.Get<int>("int"), Is.EqualTo(42));
            Assert.That(JestSDK.Instance.Player.Get<float>("float"), Is.EqualTo(3.14f));
            Assert.That(JestSDK.Instance.Player.Get<string>("string"), Is.EqualTo("test"));
        }

        [Test]
        public void Player_TryGet_ReturnsCorrectValue()
        {
            const string key = "key";
            const string value = "value";
            const string anotherKey = "anotherKey";

            JestSDK.Instance.Player.Set(key, value);

            Assert.That(JestSDK.Instance.Player.TryGet(key, out string val) && val == value);
            Assert.That(!JestSDK.Instance.Player.TryGet(anotherKey, out string anotherVal));
        }

        [Test]
        public void Player_SetAndGetValue_WorksWithVectors()
        {
            var vector2 = new Vector2(1, 2);
            var vector3 = new Vector3(1, 2, 3);

            JestSDK.Instance.Player.Set("vector2", vector2);
            JestSDK.Instance.Player.Set("vector3", vector3);

            Assert.That(JestSDK.Instance.Player.Get<Vector2>("vector2"), Is.EqualTo(vector2));
            Assert.That(JestSDK.Instance.Player.Get<Vector3>("vector3"), Is.EqualTo(vector3));
        }

        // Bot avatar tests — vectors verified against the JS @textclub/common/prng
        // implementation so all SDKs produce the same avatar for the same username.

        [Test]
        public void RichNotifications_ScheduleNotification_AllowsPlatformValidatedBodyLength()
        {
            var options = new RichNotifications.Options
            {
                body = new string('x', 2001),
                ctaText = "Play",
                identifier = "test",
                scheduledInDays = 1,
            };

            var task = JestSDK.Instance.RichNotifications.ScheduleNotification(options);

            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
        }

        [Test]
        public void RichNotifications_ScheduleNotification_AllowsPlatformValidatedTitleLength()
        {
            var options = new RichNotifications.Options
            {
                body = "Hello",
                title = new string('x', 201),
                ctaText = "Play",
                identifier = "test",
                scheduledInDays = 1,
            };

            var task = JestSDK.Instance.RichNotifications.ScheduleNotification(options);

            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
        }

        [Test]
        public void RichNotifications_ScheduleNotification_AllowsPlatformValidatedCtaLength()
        {
            var options = new RichNotifications.Options
            {
                body = "Hello",
                ctaText = new string('x', 51),
                identifier = "test-cta-at-limit",
                scheduledInDays = 1,
            };

            var task = JestSDK.Instance.RichNotifications.ScheduleNotification(options);

            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
        }

        [Test]
        public void GetBotAvatar_ReturnsKnownVectors()
        {
            Assert.That(JestSDK.Instance.Social.GetBotAvatar(""), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F115.webp"));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("a"), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F748.webp"));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("test"), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F736.webp"));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("alice"), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F982.webp"));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("Bob"), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F160.webp"));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("bot"), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F991.webp"));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("user_42"), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F592.webp"));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("hello world"), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F256.webp"));
        }

        [Test]
        public void GetBotAvatar_WithSize_WrapsInCloudflareProxy()
        {
            var url = JestSDK.Instance.Social.GetBotAvatar("test", 128);
            Assert.That(url, Is.EqualTo("https://cdn.jestpub.com/cdn-cgi/image/format=auto%2Cfit=cover%2Cwidth=128%2C/https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F736.webp"));
        }

        [Test]
        public void GetBotAvatar_BucketsDownIntermediateSizes()
        {
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("bot", 999), Is.EqualTo(JestSDK.Instance.Social.GetBotAvatar("bot", 512)));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("bot", 200), Is.EqualTo(JestSDK.Instance.Social.GetBotAvatar("bot", 128)));
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("bot", 1), Is.EqualTo(JestSDK.Instance.Social.GetBotAvatar("bot", 64)));
        }

        [Test]
        public void GetBotAvatar_SupplementaryPlaneUsername()
        {
            // Emoji 🎮 (U+1F3AE) — JS encodes as a UTF-16 surrogate pair, and C# strings are
            // UTF-16 natively, so iterating chars matches String.charCodeAt directly.
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("🎮"), Does.EndWith("https%3A%2F%2Fcdn.jest.com%2Favatars%2Fbot%2F740.webp"));
        }

        [Test]
        public void GetBotAvatar_IsDeterministic()
        {
            Assert.That(JestSDK.Instance.Social.GetBotAvatar("alice"), Is.EqualTo(JestSDK.Instance.Social.GetBotAvatar("alice")));
        }

        [Test]
        public void GetPlayerAvatar_ReturnsNull_WhenNoAvatarUrl()
        {
            _mock.avatarUrl = "";
            Assert.That(JestSDK.Instance.Social.GetPlayerAvatar(), Is.Null);
        }

        [Test]
        public void GetPlayerAvatar_WrapsInCloudflareProxy_WhenAvatarSet()
        {
            _mock.avatarUrl = "https://cdn.jest.com/avatars/abc.webp";
            Assert.That(
                JestSDK.Instance.Social.GetPlayerAvatar(256),
                Is.EqualTo("https://cdn.jestpub.com/cdn-cgi/image/format=auto%2Cfit=cover%2Cwidth=256%2C/https%3A%2F%2Fcdn.jest.com%2Favatars%2Fabc.webp")
            );
        }

        [Test]
        public void GetPlayerAvatar_WrapsInCloudflareProxyAtDefaultSize()
        {
            // Unlike GetBotAvatar, GetPlayerAvatar always wraps — the underlying file is WebP
            // and we want a Unity-decodable format even at the largest size.
            _mock.avatarUrl = "https://cdn.jest.com/avatars/abc.webp";
            Assert.That(
                JestSDK.Instance.Social.GetPlayerAvatar(),
                Is.EqualTo("https://cdn.jestpub.com/cdn-cgi/image/format=auto%2Cfit=cover%2Cwidth=1000%2C/https%3A%2F%2Fcdn.jest.com%2Favatars%2Fabc.webp")
            );
        }

        [Test]
        public void GetPlayerAvatar_BucketsDownIntermediateSizes()
        {
            _mock.avatarUrl = "https://cdn.jest.com/avatars/abc.webp";
            Assert.That(JestSDK.Instance.Social.GetPlayerAvatar(999), Is.EqualTo(JestSDK.Instance.Social.GetPlayerAvatar(512)));
            Assert.That(JestSDK.Instance.Social.GetPlayerAvatar(200), Is.EqualTo(JestSDK.Instance.Social.GetPlayerAvatar(128)));
            Assert.That(JestSDK.Instance.Social.GetPlayerAvatar(1), Is.EqualTo(JestSDK.Instance.Social.GetPlayerAvatar(64)));
        }

        [Test]
        public void GetPlayerAvatar_PassesThroughLocalhostUrls()
        {
            _mock.avatarUrl = "http://localhost:3000/avatars/abc.webp";
            Assert.That(JestSDK.Instance.Social.GetPlayerAvatar(256), Is.EqualTo("http://localhost:3000/avatars/abc.webp"));
        }

        [Test]
        public void GetEntryPayload_ReturnsCorrectValue()
        {
            var expectedPayload = new Dictionary<string, object>
            {
                { "key1", "value1" },
                { "key2", 42 }
            };
            _mock.SetEntryPayload(expectedPayload);

            var actualPayload = JestSDK.Instance.GetEntryPayload();

            Assert.That(actualPayload, Is.EqualTo(expectedPayload));
        }

        [Test]
        public void GetEntrySource_DefaultsToDirectInMock()
        {
            var source = JestSDK.Instance.GetEntrySource();

            Assert.That(source.Type, Is.EqualTo("direct"));
            Assert.That(source.Campaign, Is.Null);
            Assert.That(source.Utm, Is.Null);
        }

        [Test]
        public void GetEntrySource_ParsesJestAdCampaign()
        {
            const string wireJson = "{\"type\":\"jest_ad\",\"campaign\":{\"id\":\"cmp_123\",\"name\":\"Boss rush\"}}";
            _mock.SetEntrySource(Convert.FromString<EntrySource>(wireJson));

            var source = JestSDK.Instance.GetEntrySource();

            Assert.That(source.Type, Is.EqualTo("jest_ad"));
            Assert.That(source.Campaign.Id, Is.EqualTo("cmp_123"));
            Assert.That(source.Campaign.Name, Is.EqualTo("Boss rush"));
            Assert.That(source.Utm, Is.Null);
        }

        [Test]
        public void GetEntrySource_ParsesExternalAdWithMissingUtmValues()
        {
            const string wireJson = "{\"type\":\"external_ad\",\"utm\":{\"source\":\"meta\",\"medium\":\"paid\",\"campaign\":\"launch\",\"term\":null,\"content\":null}}";
            _mock.SetEntrySource(Convert.FromString<EntrySource>(wireJson));

            var source = JestSDK.Instance.GetEntrySource();

            Assert.That(source.Type, Is.EqualTo("external_ad"));
            Assert.That(source.Utm.Source, Is.EqualTo("meta"));
            Assert.That(source.Utm.Medium, Is.EqualTo("paid"));
            Assert.That(source.Utm.Campaign, Is.EqualTo("launch"));
            Assert.That(source.Utm.Term, Is.Null);
            Assert.That(source.Utm.Content, Is.Null);
            Assert.That(source.Campaign, Is.Null);
        }

        [Test]
        public void Haptics_GetCapability_DefaultsToNoneInMock()
        {
            Assert.That(JestSDK.Instance.Haptics.GetCapability(), Is.EqualTo(HapticsCapability.None));
        }

        [TestCase(HapticsCapability.None)]
        [TestCase(HapticsCapability.Vibrate)]
        [TestCase(HapticsCapability.Tap)]
        public void Haptics_GetCapability_ParsesWireValue(HapticsCapability capability)
        {
            _mock.hapticsCapability = capability;

            Assert.That(JestSDK.Instance.Haptics.GetCapability(), Is.EqualTo(capability));
        }

        [Test]
        public void Haptics_Vibrate_SendsDurationAsSingleElementPattern()
        {
            _mock.hapticsCapability = HapticsCapability.Vibrate;

            Assert.That(JestSDK.Instance.Haptics.Vibrate(15), Is.True);
            Assert.That(_mock.vibratePatterns, Is.EqualTo(new[] { new[] { 15 } }));
        }

        [Test]
        public void Haptics_Vibrate_SendsPattern()
        {
            _mock.hapticsCapability = HapticsCapability.Tap;

            Assert.That(JestSDK.Instance.Haptics.Vibrate(new[] { 10, 20, 30 }), Is.True);
            Assert.That(_mock.vibratePatterns, Is.EqualTo(new[] { new[] { 10, 20, 30 } }));
        }

        [Test]
        public void Haptics_Vibrate_ReturnsFalseWhenRejected()
        {
            Assert.That(JestSDK.Instance.Haptics.Vibrate(10), Is.False);
            Assert.That(JestSDK.Instance.Haptics.Vibrate(new int[0]), Is.False);
            Assert.That(_mock.vibratePatterns, Is.EqualTo(new[] { new[] { 10 }, new int[0] }));
        }

        [Test]
        public void Haptics_Vibrate_ThrowsOnNullPattern()
        {
            Assert.Throws<ArgumentNullException>(() => JestSDK.Instance.Haptics.Vibrate(null));
            Assert.That(_mock.vibratePatterns, Is.Empty);
        }

        [Test]
        public void RichNotifications_ScheduleNotification_StoresNotification()
        {
            const string dataUrl = "data:image/png;base64,iVBORw0KGgo=";
            var options = new RichNotifications.Options
            {
                body = "Test Body",
                ctaText = "Play Now!",
                identifier = "test-key",
                date = DateTime.Now,
                asset = dataUrl,
                notificationPriority = RichNotifications.Severity.Low
            };
            options.entryPayloadData["stringValue"] = "test";
            options.entryPayloadData["numberValue"] = 42;

            var task = JestSDK.Instance.RichNotifications.ScheduleNotification(options);
            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
            Assert.That(_mock.GetNotificationsV2()[0], Does.Contain("\"asset\":\"" + dataUrl + "\""));

            var notifications = JestSDK.Instance.RichNotifications.GetNotifications();
            Assert.That(notifications, Has.Count.EqualTo(1));
            var result = notifications[0];
            Assert.AreEqual(options.body, result.body);
            Assert.AreEqual(options.ctaText, result.ctaText);
            Assert.AreEqual(options.date, result.date);
            Assert.AreEqual(options.identifier, result.identifier);
            Assert.AreEqual(options.notificationPriority, result.notificationPriority);
            Assert.AreEqual(dataUrl, result.asset);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RichNotifications_ScriptableMock_PreservesInlineAsset(bool useFuzzyScheduling)
        {
            const string dataUrl = "data:image/png;base64,iVBORw0KGgo=";
            var mock = ScriptableObject.CreateInstance<ScriptableMock>();
            try
            {
                JsonUtility.FromJsonOverwrite("{\"_notificationsV2\":[]}", mock);
                JsBridge.SetMock(mock);

                var options = new RichNotifications.Options
                {
                    body = "Test Body",
                    title = "Test Title",
                    ctaText = "Play Now!",
                    identifier = "inline-asset",
                    asset = dataUrl,
                    notificationPriority = RichNotifications.Severity.High,
                    entryPayloadData = new Dictionary<string, object> { { "score", 42 } }
                };
                if (useFuzzyScheduling)
                    options.scheduledInDays = 1;
                else
                    options.date = DateTime.UtcNow.AddDays(1);

                var task = JestSDK.Instance.RichNotifications.ScheduleNotification(options);
                Assert.That(task.IsCompleted, Is.True);
                Assert.That(task.IsFaulted, Is.False);

                using (var serializedMock = new UnityEditor.SerializedObject(mock))
                {
                    var storedNotifications = serializedMock.FindProperty("_notificationsV2");
                    Assert.That(storedNotifications.arraySize, Is.EqualTo(1));
                    Assert.That(storedNotifications.GetArrayElementAtIndex(0).FindPropertyRelative("asset").stringValue, Is.EqualTo(dataUrl));
                }

                var wireJson = mock.GetNotificationsV2()[0];
                Assert.That(wireJson, Does.Contain("\"asset\":\"" + dataUrl + "\""));

                var notifications = JestSDK.Instance.RichNotifications.GetNotifications();
                Assert.That(notifications, Has.Count.EqualTo(1));
                var result = notifications[0];
                Assert.That(result.asset, Is.EqualTo(dataUrl));
                Assert.That(result.body, Is.EqualTo(options.body));
                Assert.That(result.title, Is.EqualTo(options.title));
                Assert.That(result.ctaText, Is.EqualTo(options.ctaText));
                Assert.That(result.identifier, Is.EqualTo(options.identifier));
                Assert.That(result.notificationPriority, Is.EqualTo(options.notificationPriority));
                Assert.That(result.date, Is.EqualTo(options.date));
                Assert.That(result.scheduledInDays, Is.EqualTo(options.scheduledInDays));
                Assert.That(result.entryPayloadData["score"], Is.EqualTo(42));
            }
            finally
            {
                JsBridge.SetMock(_mock);
                UnityEngine.Object.DestroyImmediate(mock);
            }
        }

        [Test]
        public void RichNotifications_ScheduleNotification_RejectsAssetWithAssetReference()
        {
            var options = new RichNotifications.Options
            {
                body = "Test Body",
                ctaText = "Play Now!",
                identifier = "asset-and-reference",
                scheduledInDays = 1,
                asset = "data:image/png;base64,iVBORw0KGgo=",
                assetReference = "pre-approved-asset"
            };

            Assert.Throws<ArgumentException>(() =>
                JestSDK.Instance.RichNotifications.ScheduleNotification(options));
            Assert.That(_mock.GetNotificationsV2(), Is.Empty);
        }

        [Test]
        public void RichNotifications_ScheduleNotification_RejectsAssetWithDeprecatedImageReference()
        {
            var options = new RichNotifications.Options
            {
                body = "Test Body",
                ctaText = "Play Now!",
                identifier = "asset-and-image-reference",
                scheduledInDays = 1,
                asset = "data:image/png;base64,iVBORw0KGgo=",
                imageReference = "image://test-image"
            };

            Assert.Throws<ArgumentException>(() =>
                JestSDK.Instance.RichNotifications.ScheduleNotification(options));
            Assert.That(_mock.GetNotificationsV2(), Is.Empty);
        }

        [Test]
        public void RichNotifications_UnscheduleNotification_CompletesAndRemovesNotification()
        {
            var options = new RichNotifications.Options
            {
                body = "Test Body",
                ctaText = "Play Now!",
                identifier = "remove-me",
                scheduledInDays = 1,
            };
            JestSDK.Instance.RichNotifications.ScheduleNotification(options);

            var task = JestSDK.Instance.RichNotifications.UnscheduleNotification("remove-me");

            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
            Assert.That(JestSDK.Instance.RichNotifications.GetNotifications(), Is.Empty);
        }


        [Test]
        public void GetProducts_ReturnsExpectedProducts()
        {
            var task = JestSDK.Instance.Payment.GetProducts();
            var products = task.GetResult();

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Has.Count.EqualTo(1));
        }

        [Test]
        public void Purchase_Success_ReturnsExpectedResult()
        {
            _mock.purchaseResult = PurchaseReult.success;
            var task = JestSDK.Instance.Payment.GetProducts();
            var products = task.GetResult();
            var purchaseTask = JestSDK.Instance.Payment.Purchase(products[0].sku);
            var result = purchaseTask.GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("success", result.result);
            Assert.That(result.purchase, Is.Not.Null);
            Assert.AreEqual(products[0].sku, result.purchase.productSku);
            Assert.AreEqual((decimal)products[0].price, result.purchase.credits);
            Assert.That(result.purchase.estimatedRevenue, Is.EqualTo(85.8m));
            Assert.That(result.purchase.Sandbox, Is.Null);
        }

        [Test]
        public void Purchase_Success_EchoesRequestedSku()
        {
            _mock.purchaseResult = PurchaseReult.success;
            var purchaseTask = JestSDK.Instance.Payment.BeginPurchase("gems_500");
            var result = purchaseTask.GetResult();
            Assert.AreEqual("gems_500", result.purchase.productSku);
        }

        [Test]
        public void Purchase_Error_ReturnsErrorResult()
        {
            _mock.purchaseResult = PurchaseReult.error;
            var task = JestSDK.Instance.Payment.Purchase("invalid_sku");
            var result = task.GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("error", result.result);
            Assert.AreEqual("internal_error", result.error);
        }

        [Test]
        public void CompletePurchase_Success_ReturnsSuccessResult()
        {
            _mock.purchaseCompleteResult = PurchaseReult.success;
            var task = JestSDK.Instance.Payment.CompletePurchase("mock_token_bcwux13xvm4");
            var result = task.GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("success", result.result);
            Assert.That(result.error, Is.Null);
        }

        [Test]
        public void CompletePurchase_Error_ReturnsErrorResult()
        {
            _mock.purchaseCompleteResult = PurchaseReult.error;
            var task = JestSDK.Instance.Payment.CompletePurchase("mock_token_invalid");
            var result = task.GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("error", result.result);
            Assert.AreEqual("internal_error", result.error);
        }

        [Test]
        public void GetIncompletePurchases_ReturnsExpectedResponse()
        {
            var task = JestSDK.Instance.Payment.GetIncompletePurchases();
            var response = task.GetResult();

            Assert.That(response, Is.Not.Null);
            Assert.That(response.hasMore, Is.False);
            Assert.That(response.purchasesSigned, Is.Not.Empty);
            Assert.That(response.purchases, Has.Count.EqualTo(1));
        }

        [System.Serializable]
        private struct TestEventData
        {
            public string stringValue;
            public int numberValue;
        }

        #region Subscription Tests

        [Test]
        public void BeginSubscription_Success_ReturnsSubscription()
        {
            _mock.subscriptionResponse =
                "{\"result\":\"success\",\"subscription\":{\"sku\":\"premium_monthly\",\"displayName\":\"Premium\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"active\",\"trialEligible\":false},\"subscriptionSigned\":\"JWS\"}";
            var result = JestSDK.Instance.Payment.BeginSubscription("premium_monthly").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("success", result.Result);
            Assert.That(result.Subscription, Is.Not.Null);
            Assert.AreEqual("premium_monthly", result.Subscription.Sku);
            Assert.AreEqual(false, result.Subscription.TrialEligible);
            Assert.AreEqual("JWS", result.SubscriptionSigned);
        }

        [Test]
        public void BeginSubscription_Success_ReturnsIntroOffer()
        {
            _mock.subscriptionResponse =
                "{\"result\":\"success\",\"subscription\":{\"sku\":\"intro\",\"displayName\":\"Intro\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"active\",\"introOffer\":{\"price\":4.99,\"durationPeriods\":3}},\"subscriptionSigned\":\"JWS\"}";
            var result = JestSDK.Instance.Payment.BeginSubscription("intro").GetResult();
            Assert.That(result.Subscription.IntroOffer, Is.Not.Null);
            Assert.AreEqual(4.99m, result.Subscription.IntroOffer.Price);
            Assert.AreEqual(3, result.Subscription.IntroOffer.DurationPeriods);
        }

        [Test]
        public void GetSubscriptions_ReturnsIntroOfferForEligibleWallet()
        {
            var response = JestSDK.Instance.Payment.GetSubscriptions().GetResult();
            var intro = response.Subscriptions.Find(s => s.Sku == "intro");
            Assert.That(intro, Is.Not.Null);
            Assert.That(intro.IntroOffer, Is.Not.Null);
            Assert.AreEqual(4.99m, intro.IntroOffer.Price);
            Assert.AreEqual(3, intro.IntroOffer.DurationPeriods);

            var premium = response.Subscriptions.Find(s => s.Sku == "premium");
            Assert.That(premium, Is.Not.Null);
            Assert.That(premium.IntroOffer, Is.Null);
        }

        [Test]
        public void BeginSubscription_Cancel_ReturnsCancel()
        {
            // Default mock response is a cancel.
            var result = JestSDK.Instance.Payment.BeginSubscription("premium_monthly").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("cancel", result.Result);
        }

        [TestCase("internal_error")]
        [TestCase("invalid_subscription")]
        [TestCase("already_subscribed")]
        [TestCase("guest_not_allowed")]
        public void BeginSubscription_Error_ForwardsErrorCode(string code)
        {
            _mock.subscriptionResponse = "{\"result\":\"error\",\"error\":\"" + code + "\"}";
            var result = JestSDK.Instance.Payment.BeginSubscription("premium_monthly").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("error", result.Result);
            Assert.AreEqual(code, result.Error);
        }

        [Test]
        public void BeginSubscription_ThrowsOnNullSku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.BeginSubscription(null));
        }

        [Test]
        public void BeginSubscription_ThrowsOnEmptySku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.BeginSubscription(""));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.BeginSubscription("   "));
        }

        [Test]
        public void CancelSubscription_Success_ReturnsSuccess()
        {
            _mock.cancelSubscriptionResponse = "{\"result\":\"success\"}";
            var result = JestSDK.Instance.Payment.CancelSubscription("premium_monthly").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("success", result.Result);
        }

        [Test]
        public void CancelSubscription_Cancel_ReturnsCancel()
        {
            // Default mock response is a cancel (player dismissed the dialog).
            var result = JestSDK.Instance.Payment.CancelSubscription("premium_monthly").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("cancel", result.Result);
        }

        [TestCase("internal_error")]
        [TestCase("not_found")]
        [TestCase("not_active")]
        [TestCase("guest_not_allowed")]
        public void CancelSubscription_Error_ForwardsErrorCode(string code)
        {
            _mock.cancelSubscriptionResponse = "{\"result\":\"error\",\"error\":\"" + code + "\"}";
            var result = JestSDK.Instance.Payment.CancelSubscription("premium_monthly").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("error", result.Result);
            Assert.AreEqual(code, result.Error);
        }

        [Test]
        public void CancelSubscription_ThrowsOnNullSku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.CancelSubscription(null));
        }

        [Test]
        public void CancelSubscription_ThrowsOnEmptySku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.CancelSubscription(""));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.CancelSubscription("   "));
        }

        [Test]
        public void ClaimRetentionOffer_Success_ReturnsSubscription()
        {
            _mock.claimRetentionOfferResponse =
                "{\"result\":\"success\",\"subscription\":{\"sku\":\"gold\",\"displayName\":\"Gold\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"active\",\"retentionOffer\":null},\"subscriptionSigned\":\"JWS\"}";
            var result = JestSDK.Instance.Payment.ClaimRetentionOffer("gold").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("success", result.Result);
            Assert.That(result.Subscription, Is.Not.Null);
            Assert.AreEqual("gold", result.Subscription.Sku);
            Assert.That(result.Subscription.RetentionOffer, Is.Null);
            Assert.AreEqual("JWS", result.SubscriptionSigned);
        }

        [Test]
        public void ClaimRetentionOffer_Success_ReturnsSandboxSubscription()
        {
            _mock.claimRetentionOfferResponse =
                "{\"result\":\"success\",\"subscription\":{\"sku\":\"gold\",\"displayName\":\"Gold\",\"price\":9.99,\"currency\":\"USD\",\"billingPeriod\":\"monthly\",\"status\":\"active\",\"retentionOffer\":null,\"sandbox\":true},\"subscriptionSigned\":\"JWS\"}";
            var result = JestSDK.Instance.Payment.ClaimRetentionOffer("gold").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Subscription, Is.Not.Null);
            Assert.That(result.Subscription.Sandbox, Is.True);
        }

        [Test]
        public void ClaimRetentionOffer_NotEligible_ReturnsError()
        {
            // Default mock response reports the offer is not eligible.
            var result = JestSDK.Instance.Payment.ClaimRetentionOffer("gold").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("error", result.Result);
            Assert.AreEqual("not_eligible", result.Error);
        }

        [TestCase("internal_error")]
        [TestCase("not_eligible")]
        [TestCase("guest_not_allowed")]
        public void ClaimRetentionOffer_Error_ForwardsErrorCode(string code)
        {
            _mock.claimRetentionOfferResponse = "{\"result\":\"error\",\"error\":\"" + code + "\"}";
            var result = JestSDK.Instance.Payment.ClaimRetentionOffer("gold").GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("error", result.Result);
            Assert.AreEqual(code, result.Error);
        }

        [Test]
        public void ClaimRetentionOffer_ThrowsOnNullSku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.ClaimRetentionOffer(null));
        }

        [Test]
        public void ClaimRetentionOffer_ThrowsOnEmptySku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.ClaimRetentionOffer(""));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.ClaimRetentionOffer("   "));
        }

        #endregion

        #region Error Scenario Tests

        [Test]
        public void Player_Get_ThrowsOnNullKey()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Get(null));
        }

        [Test]
        public void Player_Get_ThrowsOnEmptyKey()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Get(""));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Get("   "));
        }

        [Test]
        public void Player_GetGeneric_ThrowsOnEmptyKey()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Get<int>(null));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Get<int>(""));
        }

        [Test]
        public void Player_Set_ThrowsOnEmptyKey()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Set(null, "value"));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Set("", "value"));
        }

        [Test]
        public void Player_SetGeneric_ThrowsOnEmptyKey()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Set<int>(null, 42));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Set<int>("", 42));
        }

        [Test]
        public void Player_TryGet_ThrowsOnEmptyKey()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.TryGet(null, out _));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.TryGet("", out _));
        }

        [Test]
        public void Payment_Purchase_ThrowsOnNullSku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.Purchase(null));
        }

        [Test]
        public void Payment_Purchase_ThrowsOnEmptySku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.Purchase(""));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.Purchase("   "));
        }

        [Test]
        public void Payment_CompletePurchase_ThrowsOnNullToken()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.CompletePurchase(null));
        }

        [Test]
        public void Payment_CompletePurchase_ThrowsOnEmptyToken()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.CompletePurchase(""));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.CompletePurchase("   "));
        }

        [Test]
        public void Convert_FromString_ThrowsOnInvalidVector2Format()
        {
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector2>("invalid"));
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector2>("(1)"));
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector2>("(a,b)"));
        }

        [Test]
        public void Convert_FromString_ThrowsOnInvalidVector3Format()
        {
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector3>("invalid"));
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector3>("(1,2)"));
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector3>("(a,b,c)"));
        }

        [Test]
        public void Convert_FromString_ThrowsOnNullOrEmptyVector()
        {
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector2>(null));
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector2>(""));
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector3>(null));
            Assert.Throws<ArgumentException>(() => Convert.FromString<Vector3>(""));
        }

        [Test]
        public void Convert_FromString_HandlesWhitespaceInVectors()
        {
            // Should handle vectors with spaces around components
            var vector2 = Convert.FromString<Vector2>("(1, 2)");
            Assert.That(vector2, Is.EqualTo(new Vector2(1, 2)));

            var vector3 = Convert.FromString<Vector3>("( 1 , 2 , 3 )");
            Assert.That(vector3, Is.EqualTo(new Vector3(1, 2, 3)));
        }

        #endregion

        #region Phase 1 API Update Tests

        [Test]
        public void Player_Delete_RemovesValue()
        {
            const string key = "deleteTestKey";
            JestSDK.Instance.Player.Set(key, "someValue");
            Assert.That(JestSDK.Instance.Player.TryGet(key, out string _), Is.True);

            JestSDK.Instance.Player.Delete(key);
            Assert.That(JestSDK.Instance.Player.TryGet(key, out string _), Is.False);
        }

        [Test]
        public void Player_Delete_ThrowsOnNullKey()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Delete(null));
        }

        [Test]
        public void Player_Delete_ThrowsOnEmptyKey()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Delete(""));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Player.Delete("   "));
        }

        [Test]
        public void Player_Flush_CompletesSuccessfully()
        {
            var task = JestSDK.Instance.Player.Flush();
            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
        }

        [Test]
        public void Payment_BeginPurchase_Success_ReturnsExpectedResult()
        {
            _mock.purchaseResult = PurchaseReult.success;
            var task = JestSDK.Instance.Payment.GetProducts();
            var products = task.GetResult();
            var purchaseTask = JestSDK.Instance.Payment.BeginPurchase(products[0].sku);
            var result = purchaseTask.GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.AreEqual("success", result.result);
            Assert.That(result.purchase, Is.Not.Null);
        }

        [Test]
        public void Payment_BeginPurchase_ThrowsOnNullSku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.BeginPurchase(null));
        }

        [Test]
        public void Payment_BeginPurchase_ThrowsOnEmptySku()
        {
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.BeginPurchase(""));
            Assert.Throws<ArgumentException>(() => JestSDK.Instance.Payment.BeginPurchase("   "));
        }

        [Test]
        public void Login_ResolvesImmediately_WhenAlreadyRegistered()
        {
            // Mock is set up with isRegistered = true — login resolves without error
            // rather than throwing.
            var task = JestSDK.Instance.Login();
            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
        }

        [Test]
        public void Login_ResolvesAfterPopupDismissed_ForUnregisteredPlayer()
        {
            // Create a new mock with isRegistered = false. The mock bridge completes the
            // login task immediately (as if the popup were dismissed), so it never hangs.
            var unregisteredMock = new TestBridgeMock(testId, false);
            JsBridge.SetMock(unregisteredMock);

            var task = JestSDK.Instance.Login();
            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);

            // Restore original mock
            JsBridge.SetMock(_mock);
        }

        [Test]
        public void Login_WorksWithPayload()
        {
            var unregisteredMock = new TestBridgeMock(testId, false);
            JsBridge.SetMock(unregisteredMock);

            var payload = new Dictionary<string, object> { { "key", "value" } };
            var task = JestSDK.Instance.Login(payload);
            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);

            // Restore original mock
            JsBridge.SetMock(_mock);
        }

        [Test]
        public void ShowRegistrationOverlay_ReturnsHandleForUnregisteredPlayer()
        {
            var unregisteredMock = new TestBridgeMock(testId, false);
            JsBridge.SetMock(unregisteredMock);

            var handle = JestSDK.Instance.ShowRegistrationOverlay();

            Assert.That(handle, Is.Not.Null);

            JsBridge.SetMock(_mock);
        }

        [Test]
        public void ShowRegistrationOverlay_InvokesOnCloseOption()
        {
            var unregisteredMock = new TestBridgeMock(testId, false);
            JsBridge.SetMock(unregisteredMock);
            var closed = false;

            JestSDK.Instance.ShowRegistrationOverlay(new RegistrationOverlay.Options
            {
                OnClose = () => closed = true
            });

            Assert.That(closed, Is.True);

            JsBridge.SetMock(_mock);
        }

        [Test]
        public void ShowRegistrationOverlay_ThrowsWhenAlreadyLoggedIn()
        {
            Assert.Throws<InvalidOperationException>(() =>
                JestSDK.Instance.ShowRegistrationOverlay());
        }

        [Test]
        public void RegistrationOverlay_HandleActionsDoNotThrow()
        {
            var unregisteredMock = new TestBridgeMock(testId, false);
            JsBridge.SetMock(unregisteredMock);

            var handle = JestSDK.Instance.ShowRegistrationOverlay(new RegistrationOverlay.Options
            {
                Theme = RegistrationOverlay.Theme.Light,
                EntryPayload = new Dictionary<string, object> { { "source", "test" } }
            });

            Assert.DoesNotThrow(() => handle.LoginButtonAction());
            Assert.DoesNotThrow(() => handle.CloseButtonAction());

            JsBridge.SetMock(_mock);
        }

        [Test]
        public void ShowRegistrationOverlay_AcceptsMessageOption()
        {
            var unregisteredMock = new TestBridgeMock(testId, false);
            JsBridge.SetMock(unregisteredMock);

            RegistrationOverlay.Handle handle = null;
            Assert.DoesNotThrow(() =>
                handle = JestSDK.Instance.ShowRegistrationOverlay(new RegistrationOverlay.Options
                {
                    Message = "Let me in! {{registrationCode}} is my code."
                }));

            Assert.That(handle, Is.Not.Null);

            JsBridge.SetMock(_mock);
        }


        [Test]
        public void RichNotifications_ScheduleNotification_WithImageReference()
        {
            var options = new RichNotifications.Options
            {
                body = "Test Body",
                ctaText = "Play Now!",
                imageReference = "image://test-image",
                identifier = "test-key",
                date = DateTime.Now,
                notificationPriority = RichNotifications.Severity.High
            };

            JestSDK.Instance.RichNotifications.ScheduleNotification(options);
            var notifications = JestSDK.Instance.RichNotifications.GetNotifications();
            Assert.That(notifications, Has.Count.EqualTo(1));
            // Note: imageReference serialization is handled by ToJson()
        }

        [Test]
        public void RichNotifications_ScheduleNotification_WithEntryPayloadData()
        {
            var options = new RichNotifications.Options
            {
                body = "Test Body",
                ctaText = "Play Now!",
                identifier = "test-key",
                date = DateTime.Now,
                notificationPriority = RichNotifications.Severity.Medium
            };
            options.entryPayloadData["key1"] = "value1";
            options.entryPayloadData["key2"] = 42;

            JestSDK.Instance.RichNotifications.ScheduleNotification(options);
            var notifications = JestSDK.Instance.RichNotifications.GetNotifications();
            Assert.That(notifications, Has.Count.EqualTo(1));
        }

        [Test]
        public void RichNotifications_ScheduleNotification_WithScheduledInDays()
        {
            var options = new RichNotifications.Options
            {
                body = "Test Body",
                ctaText = "Play Now!",
                identifier = "test-key",
                scheduledInDays = 7,
                notificationPriority = RichNotifications.Severity.Low
            };

            // This should not throw - scheduledInDays is used instead of date
            Assert.DoesNotThrow(() => JestSDK.Instance.RichNotifications.ScheduleNotification(options));
        }

        [Test]
        public void RichNotifications_ScheduleNotification_WithScheduledInDaysZero()
        {
            var options = new RichNotifications.Options
            {
                body = "Test Body",
                ctaText = "Play Now!",
                identifier = "test-key",
                scheduledInDays = 0,
                notificationPriority = RichNotifications.Severity.Low
            };

            // 0 means "later today" and must not throw
            Assert.DoesNotThrow(() => JestSDK.Instance.RichNotifications.ScheduleNotification(options));
        }

        [Test]
        public void RichNotifications_ImageReference_Works()
        {
            var options = new RichNotifications.Options();
            options.imageReference = "test-image-url";
            Assert.That(options.imageReference, Is.EqualTo("test-image-url"));
        }

        #endregion

        #region Social ShareImage Tests

        [Test]
        public void Social_ShareImage_ReturnsExpectedResponse()
        {
            var result = JestSDK.Instance.Social.ShareImage().GetResult();
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Canceled, Is.False);
        }

        [Test]
        public void Social_ShareImage_Canceled_ReturnsTrue()
        {
            _mock.shareImageResponse = "{\"canceled\":true}";
            var result = JestSDK.Instance.Social.ShareImage().GetResult();
            Assert.That(result.Canceled, Is.True);
        }

        [Test]
        public void Social_ShareImage_ForwardsImageAndEntryPayload()
        {
            const string dataUrl = "data:image/png;base64,iVBORw0KGgo=";
            var entryPayload = new Dictionary<string, object> { { "coupon", "SPRING25" } };

            JestSDK.Instance.Social.ShareImage(dataUrl, entryPayload);

            Assert.That(_mock.lastShareImageOptionsJson, Does.Contain("\"image\""));
            Assert.That(_mock.lastShareImageOptionsJson, Does.Contain(dataUrl));
            Assert.That(_mock.lastShareImageOptionsJson, Does.Contain("\"coupon\""));
        }

        [Test]
        public void Social_ShareImage_OmitsFieldsWhenNotSet()
        {
            JestSDK.Instance.Social.ShareImage();

            Assert.That(_mock.lastShareImageOptionsJson, Does.Not.Contain("image"));
            Assert.That(_mock.lastShareImageOptionsJson, Does.Not.Contain("entryPayload"));
        }

        #endregion

        #region Chat Tests

        [Test]
        public void Chat_ListMyRooms_ParsesRooms()
        {
            _mock.listMyChatRoomsResponse = "{\"rooms\":[{\"room\":\"private-guild\",\"name\":\"Guild\",\"hasUnread\":true}]}";

            var result = JestSDK.Instance.Chat.ListMyRooms().GetResult();

            Assert.That(result.Rooms, Has.Length.EqualTo(1));
            Assert.That(result.Rooms[0].Room, Is.EqualTo("private-guild"));
            Assert.That(result.Rooms[0].Name, Is.EqualTo("Guild"));
            Assert.That(result.Rooms[0].HasUnread, Is.True);
        }

        [Test]
        public void Chat_OpenRoom_ForwardsRoomAndParsesOpened()
        {
            _mock.openChatRoomResponse = "{\"opened\":false}";

            var result = JestSDK.Instance.Chat.OpenRoom("private-guild").GetResult();

            Assert.That(_mock.lastOpenChatRoom, Is.EqualTo("private-guild"));
            Assert.That(result.Opened, Is.False);
        }

        [Test]
        public void Chat_OpenRoom_WithoutRoomSendsEmptyId()
        {
            var result = JestSDK.Instance.Chat.OpenRoom().GetResult();

            Assert.That(_mock.lastOpenChatRoom, Is.EqualTo(""));
            Assert.That(result.Opened, Is.True);
        }

        #endregion

        #region Referrals Tests

        [Test]
        public void Referrals_OpenReferralDialog_CompletesSuccessfully()
        {
            var options = new Referrals.OpenDialogOptions
            {
                reference = "test-ref-123",
                shareTitle = "Join me!",
                shareText = "Check out this game"
            };

            var task = JestSDK.Instance.Referrals.OpenReferralDialog(options);
            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
        }

        [Test]
        public void Referrals_OpenReferralDialog_WithEntryPayload()
        {
            var options = new Referrals.OpenDialogOptions
            {
                reference = "test-ref-456",
                entryPayload = new Dictionary<string, object>()
            };

            var task = JestSDK.Instance.Referrals.OpenReferralDialog(options);
            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.IsFaulted, Is.False);
        }

        [Test]
        public void Referrals_OpenReferralDialog_ForwardsShareImage()
        {
            const string dataUrl = "data:image/png;base64,iVBORw0KGgo=";
            var options = new Referrals.OpenDialogOptions
            {
                reference = "test-ref-789",
                shareImage = dataUrl
            };

            JestSDK.Instance.Referrals.OpenReferralDialog(options);

            Assert.That(_mock.lastReferralOptionsJson, Does.Contain("\"shareImage\""));
            Assert.That(_mock.lastReferralOptionsJson, Does.Contain(dataUrl));
        }

        [Test]
        public void Referrals_OpenReferralDialog_OmitsShareImage_WhenNotSet()
        {
            var options = new Referrals.OpenDialogOptions
            {
                reference = "test-ref-789"
            };

            JestSDK.Instance.Referrals.OpenReferralDialog(options);

            Assert.That(_mock.lastReferralOptionsJson, Does.Not.Contain("shareImage"));
        }

        [Test]
        public void Referrals_OpenReferralDialog_ThrowsOnNullOptions()
        {
            Assert.Throws<ArgumentNullException>(() =>
                JestSDK.Instance.Referrals.OpenReferralDialog(null));
        }

        [Test]
        public void Referrals_OpenReferralDialog_ThrowsOnNullReference()
        {
            var options = new Referrals.OpenDialogOptions
            {
                reference = null,
                shareTitle = "Test"
            };

            Assert.Throws<ArgumentException>(() =>
                JestSDK.Instance.Referrals.OpenReferralDialog(options));
        }

        [Test]
        public void Referrals_OpenReferralDialog_ThrowsOnEmptyReference()
        {
            var options = new Referrals.OpenDialogOptions
            {
                reference = "",
                shareTitle = "Test"
            };

            Assert.Throws<ArgumentException>(() =>
                JestSDK.Instance.Referrals.OpenReferralDialog(options));
        }

        [Test]
        public void Referrals_ListReferrals_ReturnsExpectedResponse()
        {
            var task = JestSDK.Instance.Referrals.ListReferrals();
            var response = task.GetResult();

            Assert.That(response, Is.Not.Null);
            Assert.That(response.referrals, Is.Not.Null);
            Assert.That(response.referrals, Has.Count.EqualTo(1));
            Assert.That(response.referrals[0].reference, Is.EqualTo("test-ref-123"));
            Assert.That(response.referrals[0].registrations, Has.Count.EqualTo(2));
            Assert.That(response.referrals[0].registrations[0].playerId, Is.EqualTo("user1"));
            Assert.That(response.referrals[0].registrations[0].joinedAt, Is.Not.Empty);
            Assert.That(response.referralsSigned, Is.Not.Empty);
        }

        #endregion

        #region Navigation Tests

        [Test]
        public void Navigation_RedirectToFlagshipGame_CompletesSuccessfully()
        {
            Assert.DoesNotThrow(() => JestSDK.Instance.Navigation.RedirectToFlagshipGame());
        }

        [Test]
        public void Navigation_RedirectToFlagshipGame_WithOptions()
        {
            var options = new Navigation.RedirectToFlagshipGameOptions
            {
                entryPayload = new Dictionary<string, object>()
            };

            Assert.DoesNotThrow(() => JestSDK.Instance.Navigation.RedirectToFlagshipGame(options));
        }

        [Test]
        public void Navigation_RedirectToGame_CompletesSuccessfully()
        {
            var options = new Navigation.RedirectToGameOptions
            {
                gameSlug = "test-game"
            };

            Assert.DoesNotThrow(() => JestSDK.Instance.Navigation.RedirectToGame(options));
        }

        [Test]
        public void Navigation_RedirectToGame_WithAllOptions()
        {
            var options = new Navigation.RedirectToGameOptions
            {
                gameSlug = "test-game",
                entryPayload = new Dictionary<string, object>(),
                skipGameExitConfirm = true
            };

            Assert.DoesNotThrow(() => JestSDK.Instance.Navigation.RedirectToGame(options));
        }

        [Test]
        public void Navigation_RedirectToGame_ThrowsOnNullOptions()
        {
            Assert.Throws<ArgumentNullException>(() =>
                JestSDK.Instance.Navigation.RedirectToGame(null));
        }

        [Test]
        public void Navigation_RedirectToGame_ThrowsOnNullGameSlug()
        {
            var options = new Navigation.RedirectToGameOptions
            {
                gameSlug = null
            };

            Assert.Throws<ArgumentException>(() =>
                JestSDK.Instance.Navigation.RedirectToGame(options));
        }

        [Test]
        public void Navigation_RedirectToGame_ThrowsOnEmptyGameSlug()
        {
            var options = new Navigation.RedirectToGameOptions
            {
                gameSlug = ""
            };

            Assert.Throws<ArgumentException>(() =>
                JestSDK.Instance.Navigation.RedirectToGame(options));
        }

        #endregion

        #region Legal Pages Tests

        [Test]
        public void OpenPrivacyPolicy_CompletesSuccessfully()
        {
            Assert.DoesNotThrow(() => JestSDK.Instance.OpenPrivacyPolicy());
        }

        [Test]
        public void OpenTermsOfService_CompletesSuccessfully()
        {
            Assert.DoesNotThrow(() => JestSDK.Instance.OpenTermsOfService());
        }

        [Test]
        public void OpenCopyright_CompletesSuccessfully()
        {
            Assert.DoesNotThrow(() => JestSDK.Instance.OpenCopyright());
        }

        #endregion

        #region Lifecycle Tests

        [Test]
        public void Lifecycle_OnHide_FiresWhenBridgeRelaysHideEvent()
        {
            var hidden = false;
            Action handler = () => hidden = true;
            JestSDK.Instance.Lifecycle.OnHide += handler;

            JsBridge.HandleLifecycleHide();

            Assert.That(hidden, Is.True);
            JestSDK.Instance.Lifecycle.OnHide -= handler;
        }

        [Test]
        public void Lifecycle_OnShow_FiresWhenBridgeRelaysShowEvent()
        {
            var shown = false;
            Action handler = () => shown = true;
            JestSDK.Instance.Lifecycle.OnShow += handler;

            JsBridge.HandleLifecycleShow();

            Assert.That(shown, Is.True);
            JestSDK.Instance.Lifecycle.OnShow -= handler;
        }

        [Test]
        public void Lifecycle_OnExitRequested_FiresWhenBridgeRelaysExitEvent()
        {
            var exitRequested = false;
            Action handler = () => exitRequested = true;
            JestSDK.Instance.Lifecycle.OnExitRequested += handler;

            JsBridge.HandleLifecycleExitRequested();

            Assert.That(exitRequested, Is.True);
            JestSDK.Instance.Lifecycle.OnExitRequested -= handler;
        }

        [Test]
        public void Lifecycle_Unsubscribe_StopsReceivingEvents()
        {
            var callCount = 0;
            Action handler = () => callCount++;
            JestSDK.Instance.Lifecycle.OnHide += handler;
            JestSDK.Instance.Lifecycle.OnHide -= handler;

            JsBridge.HandleLifecycleHide();

            Assert.That(callCount, Is.EqualTo(0));
        }

        #endregion

        #region Analytics Tests

        [Test]
        public void MarkFirstMilestone_IsANoOp()
        {
            var sends = 0;
            Application.LogCallback onLog = (message, stackTrace, type) =>
            {
                if (type == LogType.Log && message == "[JestSDK] MarkFirstMilestone (mock)")
                    sends++;
            };
            Application.logMessageReceived += onLog;
            try
            {
                JestSDK.Instance.MarkFirstMilestone();
                JestSDK.Instance.MarkFirstMilestone();
            }
            finally
            {
                Application.logMessageReceived -= onLog;
            }

            Assert.That(sends, Is.EqualTo(0));
        }

        #endregion

        #region Player GetSigned Tests

        [Test]
        public void Player_GetSigned_ReturnsExpectedResponse()
        {
            var task = JestSDK.Instance.Player.GetSigned();
            var response = task.GetResult();

            Assert.That(response, Is.Not.Null);
            Assert.That(response.player, Is.Not.Null);
            Assert.That(response.player.playerId, Is.EqualTo(testId));
            Assert.That(response.player.registered, Is.True);
            Assert.That(response.playerSigned, Is.Not.Empty);
        }

        #endregion
    }
}
