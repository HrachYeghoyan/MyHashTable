using System;
using System.Collections;
using System.Collections.Generic;

public class MyHashTble<Tkey, TValue>
{

    private LinkedList<Entry>[]? buckets; // Array of buckets; each bucket is a linked list of entries
    private int count;  // Total number of key-value pairs in the hash table
    private int capacity;  // Total capacity of the hash table
    private const double LoadFactorThreshold = 0.75; // When the load factor exceeds this threshold, the table is resized
    private const int InitialCapacity = 17;     // Initial number of buckets when the table is first created
    public class Entry // Class to represent a key-value pair (entry) in the hash table
    {
        public Tkey? Key { get; set; } // The key
        public TValue? Value { get; set; } // The value
    

        public Entry(Tkey key, TValue value)  // constructor 
        {
            Key = key;
            Value = value;
        }
    }

    public MyHashTble(int _capacity = InitialCapacity )   // Single constructor with optional parameter
    {
          if (_capacity < 0)
            throw new ArgumentException("Capacity cannot be negative.");
        capacity = FindNextPime(_capacity); // Ensure better distribution with prime number
        buckets = new LinkedList<Entry>[capacity];
        count = 0;
    }
   
    private int FindNextPime(int min) // Finds the next prime number greater than or equal to 'min'
    {
        if (min <= 2) return 2;
        int num = min | 1; // Make it odd if it's even
        while (!IsPrime(num))
        {
            num += 2; // Check next odd number
        }
        return num;
    }

    private bool IsPrime(int number)  // Determines whether a number is prime
    {
        if (number < 2) return false;
        if (number == 2 || number == 3) return true;
        if (number % 2 == 0 || number % 3 == 0) return false;
        for (int i = 5; i * i <= number; i += 6)
        {
            if (number % i == 0 || number % (i + 2) == 0)
                return false;
        }
        return true;
    }

    private int GetBucketIndex(Tkey key) // Gets index in the bucket array based on the key's hash code
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));
        return Math.Abs(key.GetHashCode() % capacity);
    }

    private void Resize()  // Resizes the hash table to a new larger prime capacity
    {
        var oldBuckets = buckets;
        capacity = FindNextPime(capacity * 2);
        buckets = new LinkedList<Entry>[capacity];
        count = 0;

        foreach (var bucket in oldBuckets!) // Rehash all entries from old buckets into new buckets
        {
            if (bucket != null)
            {
                foreach (var entry in bucket)
                {
                    Add(entry.Key!, entry.Value!);
                }
            }
        }
    }

    public void Add(Tkey key, TValue value)  // Adds a new key-value pair to the hash table
    {
        if ((double)(count + 1) / capacity > LoadFactorThreshold)
        {
            Resize(); // Resize if load factor exceeded
        }
        int index = GetBucketIndex(key);
        if (buckets?[index] == null)
        {
            buckets![index] = new LinkedList<Entry>();
        }
        foreach (var c in buckets[index])
        {
            if (c.Key!.Equals(key))
            {
                throw new ArgumentException($"That key {key} already have");
            }
            buckets[index].AddFirst(new Entry(key, value)); // Add new entry at beginning
            count++;
        }
    }
    public TValue Get(Tkey key) // Retrieves the value associated with a key, throws if not found
    {
        int index = GetBucketIndex(key);
        if (buckets?[index] != null)
        {
            foreach (var item in buckets[index])
            {
                if (item.Key!.Equals(key))
                {
                    return item.Value!;
                }
            }
        }
        throw new KeyNotFoundException($"The given Key {key} not founded");
    }

    public TValue Search(Tkey key)  // Tries to find a value for a key, returns default if not found
    {
        int index = GetBucketIndex(key);
        if (buckets?[index] != null)
        {
            foreach (var item in buckets[index])
            {
                if (item.Key!.Equals(key))
                {
                    return item.Value!;
                }
            }
        }
        return default(TValue)!;
    }

    public bool Remove(Tkey key)  // Removes a key-value pair by key
    {
        int index = GetBucketIndex(key);
        if (buckets![index] != null)
        {
            var node = buckets[index].First;
            while (node != null)
            {
                if (node.Value.Key!.Equals(key))
                {
                    buckets[index].Remove(node);
                    count--;
                    return true;
                }
                node = node.Next;
            }
        }
        return false;
    }
    public void Clear() // Clears all entries in the hash table
    {
        buckets = new LinkedList<Entry>[capacity];
        count = 0;
    }

    public bool ContainsKey(Tkey key) // Checks if the table contains a specific key
    {
        int index = GetBucketIndex(key);
        if (buckets![index] != null)
        {
            foreach (var item in buckets[index])
            {
                if (item.Key!.Equals(key))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public int Count => count; // Gets the number of elements in the hash table

    public IEnumerable<Tkey> Keys  // Returns an IEnumerable of all keys
    {
        get
        {
            foreach (var bucket in buckets!)
            {
                if (bucket != null)
                {
                    foreach (var item in bucket)
                    {
                        yield return item.Key!;
                    }
                }
            }
        }
    }
    public IEnumerable<TValue> Values  // Returns an IEnumerable of all values
    {
        get
        {
            foreach (var bucket in buckets!)
            {
                if (bucket != null)
                {
                    foreach (var item in bucket)
                    {
                        yield return item.Value!;
                    }
                }
            }
        }
    }
    public int GetCollision() // Calculates total number of collisions (buckets with more than 1 entry)
    {
        int collision = 0;
        foreach (var bucket in buckets!)
        {
            if (bucket != null && bucket.Count > 1)
            {
                collision += bucket.Count - 1;
            }
        }
        return collision;

    }
    
}