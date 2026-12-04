using System;
using Newtonsoft.Json;

namespace com.jest.sdk
{
    /// <summary>
    /// Reads the player's chat rooms in this game and opens the platform's chat screen.
    /// Your own server decides who is in a room; a game can read the list and open it, never
    /// change membership.
    /// </summary>
    public class Chat
    {
        internal Chat() { }

        /// <summary>
        /// Returns the chat rooms this player belongs to in this game.
        /// </summary>
        /// <returns>A task resolving to a <see cref="ListMyRoomsResponse"/> with one entry per room,
        /// each with the id <see cref="OpenRoom"/> takes and whether anything is unread, so you can
        /// badge your own chat button.</returns>
        public JestSDKTask<ListMyRoomsResponse> ListMyRooms()
        {
            var task = new JestSDKTask<ListMyRoomsResponse>();
            var listTask = JsBridge.ListMyChatRooms();

            listTask.ContinueWith(t =>
            {
                try
                {
                    if (t.IsFaulted)
                    {
                        task.SetException(t.Exception);
                        return;
                    }

                    string json = t.GetResult();
                    var response = JsonConvert.DeserializeObject<ListMyRoomsResponse>(json);
                    task.SetResult(response);
                }
                catch (Exception e)
                {
                    task.SetException(e);
                }
            });

            return task;
        }

        /// <summary>
        /// Opens the platform's chat on one of the player's rooms, or on this game's own room when
        /// no room is named.
        /// </summary>
        /// <param name="room">A room id from <see cref="ListMyRooms"/>. Omit it to open this game's own room.</param>
        /// <returns>A task resolving to an <see cref="OpenRoomResponse"/>. <c>Opened</c> is <c>false</c>
        /// when the player is not in that room, which is also the answer for a room that does not exist.</returns>
        public JestSDKTask<OpenRoomResponse> OpenRoom(string room = null)
        {
            var task = new JestSDKTask<OpenRoomResponse>();
            var openTask = JsBridge.OpenChatRoom(room ?? "");

            openTask.ContinueWith(t =>
            {
                try
                {
                    if (t.IsFaulted)
                    {
                        task.SetException(t.Exception);
                        return;
                    }

                    string json = t.GetResult();
                    var response = JsonConvert.DeserializeObject<OpenRoomResponse>(json);
                    task.SetResult(response);
                }
                catch (Exception e)
                {
                    task.SetException(e);
                }
            });

            return task;
        }

        /// <summary>
        /// A chat room the player belongs to.
        /// </summary>
        [Serializable]
        public class MyChatRoom
        {
            /// <summary>
            /// The room id <see cref="OpenRoom"/> takes.
            /// </summary>
            [JsonProperty("room")]
            public string Room;

            /// <summary>
            /// The room's display name.
            /// </summary>
            [JsonProperty("name")]
            public string Name;

            /// <summary>
            /// True when the room has messages the player has not read.
            /// </summary>
            [JsonProperty("hasUnread")]
            public bool HasUnread;
        }

        /// <summary>
        /// Result of a <see cref="ListMyRooms"/> call.
        /// </summary>
        [Serializable]
        public class ListMyRoomsResponse
        {
            /// <summary>
            /// One entry per room the player belongs to.
            /// </summary>
            [JsonProperty("rooms")]
            public MyChatRoom[] Rooms;
        }

        /// <summary>
        /// Result of an <see cref="OpenRoom"/> call.
        /// </summary>
        [Serializable]
        public class OpenRoomResponse
        {
            /// <summary>
            /// False when the player is not in that room, or the room does not exist.
            /// </summary>
            [JsonProperty("opened")]
            public bool Opened;
        }
    }
}
