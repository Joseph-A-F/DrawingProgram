using System.Numerics;

namespace DrawingProgram;

public class ProjectMeta
{
    public string Name { get; set; } = "New Project";
    public List<string> Layers { get; set; } = new List<string>();
}

public class LayerMeta
{
    public string Name { get; set; } = "Layer";
    public List<ChunkMeta> Chunks { get; set; } = new List<ChunkMeta>();
}

public class ChunkMeta
{
    public float X { get; set; }
    public float Y { get; set; }
    public string FileName { get; set; } = "";
}
