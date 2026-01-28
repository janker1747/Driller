using System.Collections.Generic;

public class ResourceBuffer
{
    private readonly Queue<ResourceData> _buffer = new Queue<ResourceData>();

    public void AddBuffer(IResourse res)
    {
        var rock = res as Rock;
        if (rock != null)
        {
            var data = new ResourceData(rock.Name, rock.Cost, rock.gameObject);
            _buffer.Enqueue(data);
        }
    }

    public ResourceData GetBuffer()
    {
        return _buffer.Count > 0 ? _buffer.Dequeue() : null;
    }

    public bool HasResources => _buffer.Count > 0;
    public int Count => _buffer.Count;
}