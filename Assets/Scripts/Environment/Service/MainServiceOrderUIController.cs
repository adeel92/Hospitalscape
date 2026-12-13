using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using Isometric.Data;
using UnityEngine.Events;

namespace Isometric.Environment
{
    public class MainServiceOrderUIController : MonoBehaviour
    {
        [Serializable]
        private class OrderHolderInfo
        {
            public int Quantity;
            public GameObject Holder;
            public List<Transform> HoldingTransfroms;

            public UnityEvent OnNewOrder;
            public UnityEvent OnOrderUpdate;
            public UnityEvent OnOrderClose;
        }


        [SerializeField] List<OrderHolderInfo> m_OrderHoldersInfo;
        [SerializeField] float m_CleanPreviousOrderDelay;

        //Returns the positions of the UI orders
        public List<Vector3> SetOrders(List<DataConsumable> ordersConsumable, CustomerFirstOrderInfo firstOrder, OrderStatus orderStatus)
        {
            OrderHolderInfo orderHolderInfo = m_OrderHoldersInfo.Find((x) => x.Quantity == ordersConsumable.Count);
            if (orderHolderInfo != null)
            {
                List<Vector3> positions = new List<Vector3>();

                for (int i = 0; i < ordersConsumable.Count; i++)
                {
                    GameObject order = Instantiate(ordersConsumable[i].ConsumableOrderPrefab, orderHolderInfo.HoldingTransfroms[i]);
                    if(order.TryGetComponent(out StationVisualUpgradeApplier stationVisualUpgradeApplier))
                    {
                        stationVisualUpgradeApplier.ApplyVisualUpgrade();
                    }
                    if(order.TryGetComponent(out OrderItemVisualSelector orderItemVisualSelector))
                    {
                        orderItemVisualSelector.SelectVisual(firstOrder);
                    }
                    order.transform.localPosition = Vector3.zero;

                    positions.Add(order.transform.position);
                }

                orderHolderInfo.Holder.SetActive(true);

                switch (orderStatus)
                {
                    case OrderStatus.New:
                    Debug.Log($"ADEEL SETORDERS 1");
                    orderHolderInfo.OnNewOrder?.Invoke();
                    break;

                    case OrderStatus.Update:
                    Debug.Log($"ADEEL SETORDERS 2");
                    orderHolderInfo.OnOrderUpdate?.Invoke();
                    break;
                }

                return positions;
            }

            return null;
        }

        /* public List<Vector3> SetOrders(List<DataConsumable> ordersConsumable)
        {
            OrderHolderInfo orderHolderInfo = m_OrderHoldersInfo.Find((x) => x.Quantity == ordersConsumable.Count);
            if (orderHolderInfo != null)
            {
                List<Vector3> positions = new List<Vector3>();

                for (int i = 0; i < ordersConsumable.Count; i++)
                {
                    GameObject order = Instantiate(ordersConsumable[i].ConsumableOrderPrefab, orderHolderInfo.HoldingTransfroms[i]);
                    if(order.TryGetComponent(out StationVisualUpgradeApplier stationVisualUpgradeApplier))
                    {
                        stationVisualUpgradeApplier.ApplyVisualUpgrade();
                    }
                    order.transform.localPosition = Vector3.zero;

                    positions.Add(order.transform.position);
                }

                orderHolderInfo.Holder.SetActive(true);

                return positions;
            }

            return null;
        } */

        public void CleanPreviousOrders(OrderStatus orderStatus)
        {
            foreach (var holderInfo in m_OrderHoldersInfo)
            {
                if(orderStatus == OrderStatus.Complete)
                {
                    holderInfo.OnOrderClose?.Invoke();
                    CoroutineManager.LateAction(() =>
                    {
                        foreach (var holdingTransform in holderInfo.HoldingTransfroms)
                        {
                            for (int i = holdingTransform.childCount - 1; i >= 0; i--)
                            {
                                Destroy(holdingTransform.GetChild(i).gameObject);
                            }
                        }

                        holderInfo.Holder.SetActive(false); 
                    }, m_CleanPreviousOrderDelay);
                }
                else
                {
                    foreach (var holdingTransform in holderInfo.HoldingTransfroms)
                    {
                        for (int i = holdingTransform.childCount - 1; i >= 0; i--)
                        {
                            Destroy(holdingTransform.GetChild(i).gameObject);
                        }
                    }

                    holderInfo.Holder.SetActive(false);   
                }
            }
        }

        public enum OrderStatus
        {
            None,
            New, Update, Complete
        }
    }
}
