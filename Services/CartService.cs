using System;
using System.Collections.Generic;
using System.Linq;
using blazorwasm_shopping_cart.Models;

namespace blazorwasm_shopping_cart.Services
{
    public class CartService
    {
        private readonly List<CartItem> _items = new();

        // notify subscribers what changed with details
        public event EventHandler<CartChangedEventArgs>? OnChange;

        public List<CartItem> GetItems() => _items.ToList();

        public void AddToCart(Product product, int quantity = 1)
        {
            Console.WriteLine($"AddToCart called: {product.Name}, quantity: {quantity}");
            var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
                Console.WriteLine($"Updated existing item, new quantity: {existing.Quantity}");
                NotifyCartChanged(CartChangeType.Updated, product.Id, existing.Quantity, existing);
            }
            else
            {
                var newItem = new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Image = product.Image,
                    Price = product.Price,
                    Quantity = quantity
                };
                _items.Add(newItem);
                Console.WriteLine($"Added new item: {newItem.ProductName}");
                NotifyCartChanged(CartChangeType.Added, product.Id, quantity, newItem);
            }
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    _items.Remove(item);
                    NotifyCartChanged(CartChangeType.Removed, productId, 0, item);
                    return;
                }
                else
                {
                    item.Quantity = quantity;
                    NotifyCartChanged(CartChangeType.Updated, productId, quantity, item);
                    return;
                }
            }

            // nothing changed -> no notification
        }

        public void Remove(int productId)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null) _items.Remove(item);

            if (item != null) NotifyCartChanged(CartChangeType.Removed, productId, 0, item);
        }

        public decimal GetTotal()
        {
            return _items.Sum(i => i.Price * i.Quantity);
        }

        public void Clear()
        {
            _items.Clear();

            NotifyCartChanged(CartChangeType.Cleared, null, null, null);
        }

        private void NotifyCartChanged(CartChangeType changeType, int? productId, int? quantity, CartItem? item)
        {
            try
            {
                Console.WriteLine($"CartService: NotifyCartChanged called - {changeType}, ProductId: {productId}");
                var snapshot = _items.Select(i => new CartItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Image = i.Image,
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList();

                var args = new CartChangedEventArgs(changeType, productId, quantity, item, snapshot);
                Console.WriteLine($"CartService: Invoking OnChange event, subscriber count: {OnChange?.GetInvocationList().Length ?? 0}");
                OnChange?.Invoke(this, args);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CartService: Error in NotifyCartChanged: {ex.Message}");
            }
        }
    }

    // small enum to describe the type of change
    public enum CartChangeType
    {
        Added,
        Updated,
        Removed,
        Cleared
    }

    // event args with details and a snapshot of current items
    public class CartChangedEventArgs : EventArgs
    {
        public CartChangedEventArgs(CartChangeType changeType, int? productId, int? quantity, CartItem? item, List<CartItem> itemsSnapshot)
        {
            ChangeType = changeType;
            ProductId = productId;
            Quantity = quantity;
            Item = item;
            ItemsSnapshot = itemsSnapshot;
        }

        public CartChangeType ChangeType { get; }
        public int? ProductId { get; }
        public int? Quantity { get; }
        public CartItem? Item { get; }
        public IReadOnlyList<CartItem> ItemsSnapshot { get; }
    }
}
