using R2API.Networking;
using R2API.Networking.Interfaces;
using RoR2;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace MonsterHunter.Content.Components.UI
{
    public class MonsterPartNotificationHandler : MonoBehaviour
    {
        public static MonsterPartNotificationHandler instance;
        public MonsterPartNotification[] notifications;

        public struct QueuedItem
        {
            public ItemDef itemDef;
            public ItemDef oldItemDef;
            public int amount;
        }

        public List<QueuedItem> queue = new List<QueuedItem>();

        private void Awake()
        {
            instance = this;

            this.InitNotifications();
        }

        private void FixedUpdate()
        {
            this.HandleQueue();
        }

        private void HandleQueue()
        {
            if (this.queue.Count > 0)
            {
                for (int i = 0; i < this.notifications.Length; i++)
                {
                    // find an idle notif object to use
                    if (this.notifications[i] && this.notifications[i].stopwatch <= -0.5f)
                    {
                        this.notifications[i].Init(this.queue.First<QueuedItem>().itemDef, this.queue.First<QueuedItem>().amount);
                        this.queue.RemoveAt(0);
                        return;
                    }
                }
            }
        }

        public void QueueNotificationServer(GameObject target, ItemDef itemDef)
        {
            NetworkIdentity identity = target.GetComponent<NetworkIdentity>();
            if (!identity) return;

            // itemDef = MonsterParts.BeetleCarapace.itemDef;
            new SyncItemPickupNotification(identity.netId, (int)itemDef.itemIndex).Send(NetworkDestination.Clients);
        }

        public void QueueNotification(ItemDef itemDef)
        {
            // itemDef = Content.Survivors.MonsterHunter.monsterPartItem; // FUUUUUUUUUCCCCCCCKKKKKKKKKKKKKKK
            for (int i = 0; i < this.notifications.Length; i++)
            {
                // first check if there's already an active notification for this item
                if (this.notifications[i] && this.notifications[i].stopwatch > 0f && this.notifications[i].itemDef == itemDef)
                {
                    this.notifications[i].RefreshAndAddStack();
                    return;
                }

                // find an idle notif object to use
                if (this.notifications[i] && this.notifications[i].stopwatch <= -1f)
                {
                    this.notifications[i].Init(itemDef, 1);
                    return;
                }
            }

            // add item to queue
            if (this.queue.Count > 0)
            {
                QueuedItem[] _queue = this.queue.ToArray();
                // first check if there's already the same item queued up
                for (int i = 0; i < _queue.Length; i++)
                {
                    if (_queue[i].itemDef && _queue[i].itemDef == itemDef)
                    {
                        _queue[i].amount++;
                        this.queue = _queue.ToList();
                        return;
                    }
                }
            }

            this.queue.Add(new QueuedItem
            {
                itemDef = itemDef,
                amount = 1
            });
        }

        public void QueueNotification(ItemDef itemDef, ItemDef oldItemDef)
        {
            // itemDef = Content.Survivors.MonsterHunter.monsterPartItem;
            for (int i = 0; i < this.notifications.Length; i++)
            {
                // first check if there's already an active notification for this item
                if (this.notifications[i] && this.notifications[i].stopwatch > 0f && this.notifications[i].itemDef == itemDef)
                {
                    this.notifications[i].RefreshAndAddStack();
                    return;
                }

                // find an idle notif object to use
                if (this.notifications[i] && this.notifications[i].stopwatch <= -1f)
                {
                    this.notifications[i].Init(itemDef, oldItemDef);
                    return;
                }
            }

            // add item to queue
            if (this.queue.Count > 0)
            {
                QueuedItem[] _queue = this.queue.ToArray();
                // first check if there's already the same item queued up
                for (int i = 0; i < _queue.Length; i++)
                {
                    if (_queue[i].itemDef && _queue[i].itemDef == itemDef)
                    {
                        _queue[i].amount++;
                        this.queue = _queue.ToList();
                        return;
                    }
                }
            }

            this.queue.Add(new QueuedItem
            {
                itemDef = itemDef,
                oldItemDef = oldItemDef,
                amount = 1
            });
        }

        private void InitNotifications()
        {
            this.notifications = new MonsterPartNotification[]
            {
                CreateNotification(new Vector3(200f, 300f, 0f), new Vector3(300f, 270f, 0f)),
                CreateNotification(new Vector3(180f, 180f, 0f), new Vector3(280f, 150f, 0f)),
                CreateNotification(new Vector3(180f, 420f, 0f), new Vector3(280f, 290f, 0f))
            };
        }

        private MonsterPartNotification CreateNotification(Vector3 startPos, Vector3 endPos)
        {
            GameObject newPrefab = GameObject.Instantiate(Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<GameObject>("ItemGetPopup"));
            newPrefab.transform.parent = this.transform;
            newPrefab.transform.localScale = Vector3.one * 1.5f;
            MonsterPartNotification notif = newPrefab.AddComponent<MonsterPartNotification>();
            notif.activePosition = startPos;
            notif.inactivePosition = endPos;
            return notif;
        }
    }
}