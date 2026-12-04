using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using Unity.Services.Core;
using System.ComponentModel;

namespace Arc
{
    public class InAppManagerV5 : MonoBehaviour
    {
        public static InAppManagerV5 Instance;

        [Header("Products")]
        [SerializeField]
        private List<PurchasingPackage> m_PurchasingPackages = new();

        [SerializeField, NaughtyAttributes.ReadOnly]
        private List<string> m_PurchasedProducts = new();

        private StoreController m_StoreController;

        private bool m_IsInitialized;
        private bool m_IsPurchasing;

        private Action m_PurchaseCallbackSuccessHolder;
        private Action m_PurchaseCallbackFailureHolder;

        #region UNITY

        private async void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            await InitializePurchasing();
        }

        #endregion

        #region INITIALIZATION

        public async Task InitializePurchasing()
        {
            if (m_IsInitialized)
                return;

            try
            {
                // Initialize Unity Services if needed
                if (UnityServices.State != ServicesInitializationState.Initialized)
                {
                    await UnityServices.InitializeAsync();
                }

                m_StoreController = UnityIAPServices.StoreController();

                // EVENTS
                m_StoreController.OnStoreDisconnected += OnStoreDisconnected;

                m_StoreController.OnProductsFetched += OnProductsFetched;
                m_StoreController.OnProductsFetchFailed += OnProductsFetchFailed;

                m_StoreController.OnPurchasePending += OnPurchasePending;
                m_StoreController.OnPurchaseConfirmed += OnPurchaseConfirmed;
                m_StoreController.OnPurchaseFailed += OnPurchaseFailed;

                m_StoreController.OnPurchasesFetched += OnPurchasesFetched;
                m_StoreController.OnPurchasesFetchFailed += OnPurchasesFetchedFailed;

                Debug.Log("Connecting to store...");

                await m_StoreController.Connect();

                Debug.Log("Store connected");

                List<ProductDefinition> productDefinitions = new();

                foreach (var package in m_PurchasingPackages)
                {
                    productDefinitions.Add(
                        new ProductDefinition(
                            package.PackageID,
                            package.ProductType
                        )
                    );
                }

                m_StoreController.FetchProducts(productDefinitions);
            }
            catch (Exception e)
            {
                Debug.LogError($"IAP Initialization Failed: {e}");
            }
        }

        private void OnStoreDisconnected(StoreConnectionFailureDescription failureDescription)
        {
            Debug.LogWarning("Products fetch failed: " + failureDescription.message);
        }

        private void OnProductsFetched(List<Product> products)
        {
            Debug.Log("Products fetched successfully: " + products.Count);

            m_IsInitialized = true;

            // Restore / sync existing purchases
            m_StoreController.FetchPurchases();
        }

        private void OnProductsFetchFailed(ProductFetchFailed failure)
        {
            Debug.LogWarning("Products fetch failed: " + failure.FailureReason);
        }

        private void OnPurchasesFetched(Orders orders)
        {
            Debug.Log("Purchases fetched successfully " + orders.ConfirmedOrders.Count);

            m_PurchasedProducts.Clear();

            foreach (Order order in orders.ConfirmedOrders)
            {
                var product = order.CartOrdered.Items().First().Product;
                string productId = product.definition.id;

                if (product.definition.type == ProductType.NonConsumable || 
                    product.definition.type == ProductType.Subscription)
                {
                    if (!m_PurchasedProducts.Contains((productId)))
                    {
                        m_PurchasedProducts.Add(productId);
                        Debug.Log($"Restored permanent purchase: {productId}");
                    }
                }
                else if (product.definition.type == ProductType.Consumable)
                {
                    Debug.Log($"Found a consumable: {productId}. Ensure it was fulfilled.");
                }
            }
        }
        private void OnPurchasesFetchedFailed(PurchasesFetchFailureDescription failureDescription)
        {
            Debug.Log(failureDescription.message);
        }
        #endregion

        #region PURCHASE
        public static void Purchase(PurchasingPackageType packageType, Action callbackSuccess, Action callbackFailure)
        {
            if(Instance == null)
            {
                PrintNullInstanceError();
                callbackFailure?.Invoke();
                return;
            }

            PurchasingPackage package = Instance.m_PurchasingPackages.Find((x) => x.PurchasingPackageType == packageType);

            if(package != null)
            {
                Instance.PurchaseProduct(package.PackageID, callbackSuccess, callbackFailure);
            }
            else
            {
                Debug.LogWarning("Target package of type " + packageType + " is not in the list");
                callbackFailure?.Invoke();
            }
        }

        private void PurchaseProduct(
            string packageId,
            Action callbackSuccess = null,
            Action callbackFailure = null
        )
        {
            if (!m_IsInitialized)
            {
                Debug.LogWarning("IAP not initialized");
                callbackFailure?.Invoke();
                return;
            }

            if (m_IsPurchasing)
            {
                Debug.LogWarning("Purchase already in progress");
                return;
            }

            if(m_PurchasedProducts.Contains(packageId))
            {
                callbackSuccess?.Invoke();
                return;
            }

            if(HasAlreadyPurchased(packageId))
            {
                callbackSuccess?.Invoke();
                return;
            }

            Product product = m_StoreController?.GetProductById(packageId);

            if (product == null)
            {
                Debug.LogWarning("Product not found: " + packageId);
                callbackFailure?.Invoke();
                return;
            }

            if (!product.availableToPurchase)
            {
                Debug.LogWarning("Product not available:" + packageId);
                callbackFailure?.Invoke();
                return;
            }

            ResetPurchasingConditions();

            m_IsPurchasing = true;

            m_PurchaseCallbackSuccessHolder = callbackSuccess;
            m_PurchaseCallbackFailureHolder = callbackFailure;

            Debug.Log($"Purchasing product: {packageId}");

            m_StoreController?.PurchaseProduct(product);
        }

        private void OnPurchasePending(PendingOrder order)
        {
            try
            {
                m_PurchaseCallbackSuccessHolder?.Invoke();
                m_StoreController?.ConfirmPurchase(order);
            }
            catch (Exception e)
            {
                Debug.LogError($"Purchase processing failed: {e}");
            }
            finally
            {
                ResetPurchasingConditions();
            }
        }

        private void OnPurchaseConfirmed(Order order)
        {
            switch (order)
            {
                case FailedOrder failedOrder:
                    Debug.Log("Confirmation Failed");
                    break;
                case ConfirmedOrder confirmedOrder:
                    Debug.Log("Purchase Confirmed");
                    break;
            }
        }

        private void OnPurchaseFailed(FailedOrder failedOrder)
        {
            Debug.Log("Purchase failed:" + failedOrder);

            m_PurchaseCallbackFailureHolder?.Invoke();

            ResetPurchasingConditions();
        }

        #endregion


        #region HELPERS
        public static string GetLocalizedPrice(PurchasingPackageType packageType)
        {
            if(Instance == null)
            {
                PrintNullInstanceError();
                return "Buy";
            }

            if (!Instance.m_IsInitialized)
            {
                return "Buy";
            }

            PurchasingPackage purchasingPackage = Instance.m_PurchasingPackages.Find((x) => x.PurchasingPackageType == packageType);

            if(purchasingPackage != null)
            {
                return "Buy";
            }

            Product product = Instance.m_StoreController?.GetProducts().FirstOrDefault(product => product.definition.id == purchasingPackage.PackageID);

            if (product == null)
            {
                return "Buy";
            }

            return product.metadata.localizedPriceString;
        }

        public static bool HasAlreadyPurchased(PurchasingPackageType packageType)
        {
            if(Instance == null)
            {
                PrintNullInstanceError();
                return false;
            }

            if (!Instance.m_IsInitialized)
            {
                return false;
            }

            PurchasingPackage purchasingPackage = Instance.m_PurchasingPackages.Find((x) => x.PurchasingPackageType == packageType);
            if(purchasingPackage != null)
            {
                if(Instance.m_PurchasedProducts.Contains(purchasingPackage.PackageID) == false)
                {
                    return Instance.HasAlreadyPurchased(purchasingPackage.PackageID);
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }

        private bool HasAlreadyPurchased(string productId)
        {
            Product product = m_StoreController?.GetProductById(productId);

            // Consumables should not block repurchase
            if (product != null && product.definition.type == ProductType.Consumable)
            {
                Debug.Log($"Product {productId} is consumable. Skipping ownership check.");
                return false;
            }
            
            var purchases = m_StoreController.GetPurchases();

            foreach (var order in purchases)
            {
                // Confirmed purchases
                if (order is ConfirmedOrder confirmedOrder)
                {
                    foreach (var item in confirmedOrder.CartOrdered.Items())
                    {
                        if (item.Product.definition.id == productId)
                            return true;
                    }
                }

                // Pending purchases
                if (order is PendingOrder pendingOrder)
                {
                    foreach (var item in pendingOrder.CartOrdered.Items())
                    {
                        if (item.Product.definition.id == productId)
                            return true;
                    }
                }
            }

            return false;
        }


        private void ResetPurchasingConditions()
        {
            m_IsPurchasing = false;

            m_PurchaseCallbackSuccessHolder = null;
            m_PurchaseCallbackFailureHolder = null;
        }

        private static void PrintNullInstanceError()
        {
            Debug.LogWarning("Instance of " + nameof(InAppManagerV5) + " is null");
        }
        #endregion
    }
}


