using UnityEngine;
using System.Collections.Generic;

public class OrderSystem : MonoBehaviour
{
    [System.Serializable]
    public class Order
    {
        public string id;
        public Recipe recipe;
        public float patience;
        public float timeLeft;
    }

    [Header("Settings")]
    public int maxConcurrentOrders = 2;
    public float basePatience = 90f;

    [Header("Database")]
    public List<Recipe> possibleRecipes;

    [Header("Runtime")]
    public List<Order> activeOrders = new();

    public delegate void OrderEvent(Order order);
    public static event OrderEvent OnOrderCreated;
    public static event OrderEvent OnOrderCompleted;
    public static event OrderEvent OnOrderFailed;

    private float orderTimer = 0f;
    public float spawnEverySeconds = 20f;

    void Update()
    {
        // spawn new orders
        orderTimer += Time.deltaTime;
        if (orderTimer >= spawnEverySeconds)
        {
            orderTimer = 0;
            SpawnOrder();
        }

        // update timers
        for (int i = activeOrders.Count - 1; i >= 0; i--)
        {
            var o = activeOrders[i];
            o.timeLeft -= Time.deltaTime;

            if (o.timeLeft <= 0)
                FailOrder(o);
        }
    }

    public void SpawnOrder()
    {
        if (activeOrders.Count >= maxConcurrentOrders) return;
        if (possibleRecipes.Count == 0) return;

        Recipe selected = possibleRecipes[Random.Range(0, possibleRecipes.Count)];
        Order newOrder = new Order()
        {
            id = System.Guid.NewGuid().ToString(),
            recipe = selected,
            patience = basePatience,
            timeLeft = basePatience
        };

        activeOrders.Add(newOrder);

        OnOrderCreated?.Invoke(newOrder);
        Debug.Log($"Novo pedido: {selected.displayName}");
    }

    public void Deliver(Recipe deliveredRecipe)
    {
        // Very simple MVP validation (same recipe = success)
        Order matched = activeOrders.Find(o => o.recipe == deliveredRecipe);

        if (matched != null)
        {
            CompleteOrder(matched);
        }
        else
        {
            Debug.Log("Pedido errado entregue!");
        }
    }

    private void CompleteOrder(Order order)
    {
        activeOrders.Remove(order);
        OnOrderCompleted?.Invoke(order);
        Debug.Log($"Pedido completo: {order.recipe.displayName}");
    }

    private void FailOrder(Order order)
    {
        activeOrders.Remove(order);
        OnOrderFailed?.Invoke(order);
        Debug.Log($"Pedido falhou: {order.recipe.displayName}");
    }
}
