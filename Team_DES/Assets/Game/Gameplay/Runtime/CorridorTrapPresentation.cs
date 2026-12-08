using System;
using System.Collections.Generic;
using TwinEdge.Audio;
using TwinEdge.Levels;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.Rendering;
using static TwinEdge.Gameplay.CorridorTrapDefinition;
using static TwinEdge.Gameplay.CorridorTrapPhysics;

namespace TwinEdge.Gameplay
{
    /// <summary>Owns the high-water pools for a corridor instance and the shared procedural geometry.</summary>
    public sealed class CorridorTrapPresentation : IDisposable
    {
        readonly Transform root;
        readonly Stack<CorridorTrapView>[] views = new Stack<CorridorTrapView>[7];
        readonly Stack<Transform> arrows = new();
        readonly Stack<Transform> sparks = new();
        readonly HashSet<CorridorTrapView> rentedViews = new();
        readonly HashSet<Transform> rentedArrows = new();
        readonly List<(Transform View, double End)> impacts = new();
        bool disposed;
        bool Available => !disposed && root;
        readonly bool audio;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal int AudioRequests { get; private set; }
        internal int AudioAccepted { get; private set; }
        internal int TileViewsCreated { get; private set; }
        internal int ArrowViewsCreated { get; private set; }
        internal int ImpactViewsCreated { get; private set; }
#endif
        readonly Func<float> effectIntensity;
        readonly MaterialPropertyBlock properties = new();
        readonly Mesh box, ring, shadow, plume, spike, grille, rock, arrow;
        readonly Material stone, iron, accent;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int Emission = Shader.PropertyToID("_EmissionColor");

        public CorridorTrapPresentation(Transform parent, CorridorTrapAssets assets, bool audio = true,
            Func<float> effectIntensity = null)
        {
            if (!assets) throw new ArgumentNullException(nameof(assets));
            root = new GameObject("Corridor trap presentation").transform;
            root.SetParent(parent, false);
            this.audio = audio;
            this.effectIntensity = effectIntensity ?? (() => MatchTransitionPresentation.EffectIntensity);
            stone = assets.stone;
            iron = assets.iron;
            accent = assets.accent;
            spike = Part(assets.spikes, "단철가시");
            grille = Part(assets.fire, "단철격자");
            rock = Part(assets.fallingRock, "RollingRock");
            arrow = Part(assets.arrow, "MOV_TRAP_ARROW_01");
            box = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            ring = RadialMesh("Corridor ring", .94f);
            shadow = RadialMesh("Corridor shadow", .001f);
            plume = FlameMesh();
            for (int i = 0; i < views.Length; i++) views[i] = new Stack<CorridorTrapView>();
        }

        static Mesh Part(GameObject model, string name)
        {
            foreach (var part in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if (part.name != name || !part.sharedMesh) continue;
                return part.sharedMesh;
            }
            throw new InvalidOperationException($"Missing corridor visual mesh {name} in {model.name}.");
        }

        internal CorridorTrapView Rent(CorridorTrapKind kind)
        {
            if (!Available) return null;
            var pool = views[(int)kind];
            while (pool.Count > 0 && !pool.Peek().Root) pool.Pop();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (pool.Count == 0) TileViewsCreated++;
#endif
            var view = pool.Count == 0 ? new CorridorTrapView(this, kind, root) : pool.Pop();
            rentedViews.Add(view);
            view.Root.gameObject.SetActive(true);
            return view;
        }

        internal void Return(CorridorTrapKind kind, CorridorTrapView view)
        {
            if (!rentedViews.Remove(view) || !Available || !view.Root) return;
            view.Root.gameObject.SetActive(false);
            views[(int)kind].Push(view);
        }

        internal Transform RentArrow()
        {
            if (!Available) return null;
            while (arrows.Count > 0 && !arrows.Peek()) arrows.Pop();
            if (arrows.Count == 0)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                ArrowViewsCreated++;
#endif
                var holder = Node("Arrow in flight", root);
                var model = Piece("Team arrow", holder, arrow, iron);
                Vector3 axis = arrow.bounds.size;
                // The team's mesh is authored tip-down. Point its tip along the sweep.
                Quaternion align = Quaternion.FromToRotation(Vector3.down, Vector3.forward);
                Normalize(model, arrow, Vector3.one * (.85f / Mathf.Max(axis.x, axis.y, axis.z)), Vector3.zero, align);
                var fletching = Glow("Fletching highlight", holder);
                fletching.localPosition = Vector3.back * .29f;
                fletching.localScale = new Vector3(.04f, .04f, .13f);
                Tint(fletching, new Color(.82f, .33f, .09f), .65f);
                arrows.Push(holder);
            }
            var view = arrows.Pop();
            rentedArrows.Add(view);
            view.gameObject.SetActive(true);
            return view;
        }

        internal void ReturnArrow(Transform view)
        {
            if (!rentedArrows.Remove(view) || !Available || !view) return;
            view.gameObject.SetActive(false);
            arrows.Push(view);
        }

        internal void Play(AudioCueId cue, Vector3 point)
        {
            if (!audio || !Available) return;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            AudioRequests++;
            if (AudioService.Play(cue, point)) AudioAccepted++;
#else
            AudioService.Play(cue, point);
#endif
        }

        internal void Impact(Vector3 position, double now)
        {
            if (!Available || effectIntensity() <= 0) return;
            while (sparks.Count > 0 && !sparks.Peek()) sparks.Pop();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (sparks.Count == 0) ImpactViewsCreated++;
#endif
            Transform spark = sparks.Count > 0 ? sparks.Pop() : Glow("Arrow impact", root, "ring");
            spark.position = position;
            spark.localScale = Vector3.one * .18f;
            spark.gameObject.SetActive(true);
            Tint(spark, new Color(1, .63f, .23f), 2);
            impacts.Add((spark, now + .15));
        }

        internal void ExpireImpacts(double now)
        {
            for (int i = impacts.Count - 1; i >= 0; i--)
            {
                var impact = impacts[i];
                if (now < impact.End) continue;
                if (Available && impact.View)
                {
                    impact.View.gameObject.SetActive(false);
                    sparks.Push(impact.View);
                }
                impacts.RemoveAt(i);
            }
        }

        internal void ClearImpacts() => ExpireImpacts(double.PositiveInfinity);

        internal Transform Metal(string name, Transform parent) => Piece(name, parent, box, iron);
        internal Transform Spike(Transform parent) => Piece("Rising team spike", parent, spike, iron);
        internal Transform Grille(Transform parent) => Piece("Team fire grille", parent, grille, iron);
        internal Transform Rock(Transform parent) => Piece("Falling team rock", parent, rock, stone);

        internal Transform Glow(string name, Transform parent, string shape = "box") =>
            Piece(name, parent, shape switch { "ring" => ring, "flame" => plume, "shadow" => shadow, _ => box }, accent);

        internal static Transform Node(string name, Transform parent)
        {
            var node = new GameObject(name).transform;
            node.SetParent(parent, false);
            return node;
        }

        static Transform Piece(string name, Transform parent, Mesh mesh, Material material)
        {
            var item = Node(name, parent);
            item.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = item.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            return item;
        }

        internal static void NormalizeTo(Transform item, Vector3 size, Vector3 center)
        {
            var mesh = item.GetComponent<MeshFilter>().sharedMesh;
            var source = mesh.bounds.size;
            Vector3 scale = new(size.x / Mathf.Max(.001f, source.x), size.y / Mathf.Max(.001f, source.y),
                size.z / Mathf.Max(.001f, source.z));
            Normalize(item, mesh, scale, center, Quaternion.identity);
        }

        static void Normalize(Transform item, Mesh mesh, Vector3 scale, Vector3 center, Quaternion rotation)
        {
            item.localRotation = rotation;
            item.localScale = scale;
            item.localPosition = center - rotation * Vector3.Scale(mesh.bounds.center, scale);
        }

        internal float Intensity => Mathf.Clamp01(effectIntensity());

        internal void Tint(Transform item, Color color, float emission)
        {
            properties.Clear();
            properties.SetColor(BaseColor, color);
            properties.SetColor(Emission, color * emission);
            item.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
        }

        static Mesh RadialMesh(string name, float innerRadius)
        {
            const int sides = 48;
            var vertices = new Vector3[sides * 2];
            var triangles = new int[sides * 6];
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2 / sides;
                var direction = new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle));
                vertices[2 * i] = direction;
                vertices[2 * i + 1] = direction * innerRadius;
                int next = ((i + 1) % sides) * 2;
                int t = i * 6;
                triangles[t] = i * 2;
                triangles[t + 1] = next;
                triangles[t + 2] = i * 2 + 1;
                triangles[t + 3] = i * 2 + 1;
                triangles[t + 4] = next;
                triangles[t + 5] = next + 1;
            }
            var mesh = new Mesh { name = name, vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh FlameMesh()
        {
            const int sides = 9;
            float[] heights = { 0, .16f, .43f, .70f, 1 };
            float[] widths = { .37f, .50f, .31f, .18f, .012f };
            var vertices = new Vector3[sides * heights.Length];
            var triangles = new int[sides * (heights.Length - 1) * 6];
            for (int level = 0; level < heights.Length; level++)
            for (int side = 0; side < sides; side++)
            {
                float angle = (side + level * .23f) * Mathf.PI * 2 / sides;
                float y = heights[level];
                float radius = widths[level] * (.86f + .14f * Mathf.Sin(side * 2.57f + level));
                int vertex = level * sides + side;
                vertices[vertex] = new Vector3(Mathf.Sin(angle) * radius + y * y * .16f, y,
                    Mathf.Cos(angle) * radius - y * .065f);
                if (level == heights.Length - 1) continue;
                int next = level * sides + (side + 1) % sides;
                int triangle = vertex * 6;
                triangles[triangle] = vertex;
                triangles[triangle + 1] = next;
                triangles[triangle + 2] = vertex + sides;
                triangles[triangle + 3] = vertex + sides;
                triangles[triangle + 4] = next;
                triangles[triangle + 5] = next + sides;
            }
            var mesh = new Mesh { name = "Corridor flame", vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            return mesh;
        }

        internal static void Destroy(UnityEngine.Object item)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(item);
            else UnityEngine.Object.DestroyImmediate(item);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            rentedViews.Clear();
            rentedArrows.Clear();
            foreach (var pool in views) pool.Clear();
            arrows.Clear();
            sparks.Clear();
            impacts.Clear();
            if (root) Destroy(root.gameObject);
            Destroy(ring);
            Destroy(shadow);
            Destroy(plume);
        }
    }

    internal sealed class CorridorTrapView
    {
        static readonly Color Danger = new(1, .035f, .018f);
        static readonly Color Warning = new(1, .47f, .075f);
        static readonly Color Soot = new(.055f, .045f, .043f);
        readonly CorridorTrapPresentation owner;
        readonly CorridorTrapKind kind;
        readonly Transform marker, warning, attack, decoration;
        readonly Transform[] moving, flames;
        readonly BoxCollider[] volumes;
        internal readonly Transform Root;

        internal CorridorTrapView(CorridorTrapPresentation owner, CorridorTrapKind kind, Transform parent)
        {
            this.owner = owner;
            this.kind = kind;
            Root = CorridorTrapPresentation.Node(kind.ToString(), parent);
            marker = CorridorTrapPresentation.Node("Active danger perimeter", Root);
            warning = CorridorTrapPresentation.Node("Warning geometry", Root);
            attack = CorridorTrapPresentation.Node("Attack geometry", Root);
            decoration = CorridorTrapPresentation.Node("Optional effect detail", Root);
            for (int side = 0; side < 4; side++)
            {
                var edge = owner.Glow("Red tile edge", marker);
                edge.localEulerAngles = Vector3.up * (90 * side);
                edge.localPosition = edge.localRotation * new Vector3(0, .045f, 2.42f);
                edge.localScale = new Vector3(4.98f, .055f, .15f);
                owner.Tint(edge, Danger, 2.2f);
            }

            switch (kind)
            {
                case CorridorTrapKind.Spike:
                    moving = new Transform[16];
                    for (int i = 0; i < moving.Length; i++)
                    {
                        Vector3 pos = new((i % 4 - 1.5f) * 1.18f, .035f, (i / 4 - 1.5f) * 1.18f);
                        Glow(warning, "Spike socket", pos, new Vector3(.45f, .05f, .45f), Soot, 0);
                        moving[i] = CorridorTrapPresentation.Node("Spike lift", warning);
                        moving[i].localPosition = pos;
                        CorridorTrapPresentation.NormalizeTo(owner.Spike(moving[i]), new Vector3(.20f, SpikeHeight, .20f),
                            Vector3.up * (SpikeHeight * .5f));
                    }
                    volumes = new[] { Volume(attack) };
                    break;
                case CorridorTrapKind.Flame:
                    CorridorTrapPresentation.NormalizeTo(owner.Grille(warning), new Vector3(4.7f, .08f, 4.7f), Vector3.up * .04f);
                    flames = new Transform[9];
                    for (int i = 0; i < 9; i++)
                    {
                        var pos = new Vector3((i % 3 - 1) * 1.55f, .08f, (i / 3 - 1) * 1.55f);
                        Glow(warning, "Ember", pos, new Vector3(.30f, .06f, .18f), Warning, 1.7f);
                        flames[i] = CorridorTrapPresentation.Node("Rising flame", attack);
                        flames[i].localPosition = new Vector3(pos.x, 0, pos.z);
                        Glow(flames[i], "Flame core", Vector3.zero, new Vector3(1.57f, FlameHeight, 1.57f),
                            new Color(1, .18f, .024f), 1.1f, "flame");
                        Glow(flames[i], "Flame tongue", new Vector3(.18f, .01f, -.35f), new Vector3(.71f, FlameHeight * .65f, .72f),
                            new Color(1, .69f, .10f), 1.5f, "flame");
                    }
                    moving = Debris(10, "Hot ember", Warning);
                    volumes = new[] { Volume(attack) };
                    break;
                case CorridorTrapKind.Arrow:
                    moving = new Transform[3];
                    for (int i = 0; i < moving.Length; i++)
                    {
                        var launcher = CorridorTrapPresentation.Node("Wall firing port", warning);
                        moving[i] = launcher;
                        var lip = owner.Metal("Iron port lip", launcher);
                        lip.localScale = new Vector3(.24f, .21f, .09f);
                        Glow(launcher, "Recess", new Vector3(0, 0, .052f), new Vector3(.14f, .12f, .02f), Soot, 0);
                        for (int j = 0; j < 3; j++)
                            Glow(launcher, "Inward path", new Vector3(0, -1.115f, j * .6f + .35f),
                                new Vector3(.11f - j * .022f, .04f, .42f), Warning, 2);
                    }
                    volumes = Array.Empty<BoxCollider>();
                    break;
                case CorridorTrapKind.Falling:
                    var shadow = Glow(warning, "Impact shadow", Vector3.up * .034f,
                        new Vector3(2.25f, 1, 2.25f), Soot, 0, "shadow");
                    var falling = CorridorTrapPresentation.Node("Descending rock pivot", warning);
                    CorridorTrapPresentation.NormalizeTo(owner.Rock(falling), new Vector3(3.55f, 2.7f, 3.55f),
                        Vector3.up * 1.35f);
                    Glow(attack, "Impact ring", Vector3.up * .07f, new Vector3(2.25f, 1, 2.25f), Warning, 2, "ring");
                    var dust = Debris(12, "Stone dust", new Color(.58f, .45f, .30f));
                    moving = new Transform[dust.Length + 2];
                    moving[0] = shadow;
                    moving[1] = falling;
                    Array.Copy(dust, 0, moving, 2, dust.Length);
                    volumes = new[] { Volume(attack) };
                    break;
                case CorridorTrapKind.Collapse:
                    moving = new Transform[5];
                    for (int i = 0; i < moving.Length; i++)
                    {
                        moving[i] = Glow(warning, "Floor fracture", new Vector3((i - 2) * .81f, .039f, (i % 2 - .5f) * .56f),
                            new Vector3(.12f, .04f, 1.22f + i * .35f), Warning, 1.3f);
                        moving[i].localEulerAngles = Vector3.up * (32 + i * 43);
                    }
                    volumes = Array.Empty<BoxCollider>();
                    break;
                case CorridorTrapKind.Shock:
                    moving = new[]
                    {
                        Glow(warning, "Charged circle", Vector3.up * .04f, Vector3.one, Warning, 2, "ring"),
                        Glow(attack, "Expanding shock wave", Vector3.up * .10f, Vector3.one, new Color(.2f, .72f, 1), 3, "ring")
                    };
                    volumes = Array.Empty<BoxCollider>();
                    break;
                default:
                    Glow(warning, "Blade path", Vector3.up * .06f, new Vector3(BladeRadius, 1, BladeRadius), Warning, 1.8f, "ring");
                    var hub = owner.Metal("Blade hub", warning);
                    hub.localPosition = Vector3.up * .31f;
                    hub.localScale = new Vector3(.45f, .62f, .45f);
                    var rotor = CorridorTrapPresentation.Node("Twin blade rotor", warning);
                    moving = new[] { rotor };
                    volumes = new BoxCollider[2];
                    for (int i = 0; i < 2; i++)
                    {
                        var bounds = BladeBox(i == 0 ? 1 : -1);
                        var blade = owner.Metal("Iron blade", rotor);
                        blade.localPosition = bounds.center;
                        blade.localScale = bounds.size;
                        Glow(rotor, "Sharpened edge", bounds.center + Vector3.up * (BladeHeight * .45f),
                            new Vector3(.075f, .026f, bounds.size.z), new Color(.66f, .77f, .81f), .6f);
                        volumes[i] = Volume(rotor);
                        volumes[i].center = bounds.center;
                        volumes[i].size = bounds.size;
                    }
                    break;
            }
        }

        static BoxCollider Volume(Transform parent)
        {
            var shape = parent.gameObject.AddComponent<BoxCollider>();
            shape.isTrigger = true;
            shape.enabled = false;
            return shape;
        }

        Transform Glow(Transform parent, string name, Vector3 point, Vector3 size, Color color, float emission, string shape = "box")
        {
            var item = owner.Glow(name, parent, shape);
            item.localPosition = point;
            item.localScale = size;
            owner.Tint(item, color, emission);
            return item;
        }

        Transform[] Debris(int count, string label, Color color)
        {
            var pieces = new Transform[count];
            for (int i = 0; i < count; i++)
                pieces[i] = Glow(decoration, label, Vector3.zero, Vector3.one * .10f, color, .55f);
            return pieces;
        }

        internal void Show(CorridorTrapActivation activation, TrapCorridorLayoutV3.Tile tile, CorridorTrapPhase phase,
            double now, float ceiling)
        {
            Root.position = tile.worldCenter;
            marker.localScale = new Vector3(tile.floorBounds.size.x / 5, 1, tile.floorBounds.size.z / 5);
            bool live = phase == CorridorTrapPhase.Active;
            bool danger = live || phase == CorridorTrapPhase.Restoring;
            marker.gameObject.SetActive(danger);
            warning.gameObject.SetActive(phase == CorridorTrapPhase.Warning || live &&
                kind is not (CorridorTrapKind.Collapse or CorridorTrapKind.Shock));
            attack.gameObject.SetActive(live);
            foreach (var volume in volumes) volume.enabled = live;

            float w = Mathf.Clamp01((float)((now - activation.WarningStart) / (activation.ActiveStart - activation.WarningStart)));
            float a = Mathf.Clamp01((float)((now - activation.ActiveStart) / (activation.ActiveEnd - activation.ActiveStart)));
            float intensity = owner.Intensity;
            decoration.gameObject.SetActive(intensity > 0 && (kind == CorridorTrapKind.Flame || kind == CorridorTrapKind.Falling));
            switch (kind)
            {
                case CorridorTrapKind.Spike:
                    ConfigureVolume(tile, SpikeHeight);
                    float lift = live ? 0 : Mathf.Lerp(-SpikeHeight, -.12f, w * w);
                    foreach (var spike in moving)
                    {
                        var position = spike.localPosition;
                        position.y = lift;
                        spike.localPosition = position;
                    }
                    break;
                case CorridorTrapKind.Flame:
                    ConfigureVolume(tile, FlameHeight);
                    if (live)
                    {
                        for (int i = 0; i < flames.Length; i++)
                        {
                            float flicker = Mathf.Sin(a * 37 + i * 1.91f);
                            flames[i].localRotation = Quaternion.Euler(0, i * 137 + flicker * 18, 0);
                            flames[i].localScale = new Vector3(1 + flicker * .10f, 1 - Mathf.Abs(flicker) * .17f, 1);
                        }
                    }
                    AnimateDebris(0, live ? a : w, live ? 3.8f : .4f, intensity);
                    break;
                case CorridorTrapKind.Arrow:
                    for (int i = 0; i < moving.Length; i++)
                        moving[i].SetPositionAndRotation(activation.ArrowOrigin(tile, i), Quaternion.LookRotation(tile.arrowAxis));
                    break;
                case CorridorTrapKind.Falling:
                    ConfigureVolume(tile, FallingHeight);
                    moving[0].gameObject.SetActive(!live);
                    moving[0].localScale = new Vector3(1, 1, 1) * Mathf.Lerp(1.73f, 2.23f, w);
                    moving[1].gameObject.SetActive(!live || a < .15f);
                    float drop = w * (.55f + w * .45f);
                    moving[1].localPosition = Vector3.up * Mathf.Lerp(ceiling - tile.worldCenter.y - 2.7f, 0, drop);
                    AnimateDebris(2, live ? a : 1 - w, live ? 1.5f : ceiling - tile.worldCenter.y - .4f, intensity);
                    break;
                case CorridorTrapKind.Collapse:
                    warning.localPosition = Vector3.right * (Mathf.Sin(w * 62) * w * .08f);
                    break;
                case CorridorTrapKind.Shock:
                    moving[0].localScale = new Vector3(1, 1, 1) * Mathf.Lerp(.55f, 2.35f, w);
                    moving[1].localScale = new Vector3(1, 1, 1) * Mathf.Lerp(.28f, 2.47f, a);
                    break;
                case CorridorTrapKind.Blade:
                    float angle = live ? BladeAngle(activation, now) : (w - 1) * 16 * activation.BladeDirection;
                    moving[0].localRotation = Quaternion.Euler(0, angle, 0);
                    break;
            }
        }

        void ConfigureVolume(TrapCorridorLayoutV3.Tile tile, float height)
        {
            var box = TileVolume(tile, height);
            volumes[0].center = box.center - tile.worldCenter;
            volumes[0].size = box.size;
        }

        void AnimateDebris(int first, float progress, float height, float intensity)
        {
            for (int i = first; i < moving.Length; i++)
            {
                var part = moving[i];
                part.gameObject.SetActive((i - first) < (moving.Length - first) * intensity);
                float phase = Mathf.Repeat(progress + i * .237f, 1);
                Vector3 radial = Quaternion.Euler(0, i * 137.5f, 0) * Vector3.forward;
                part.localPosition = radial * (1 + phase) + Vector3.up * (.08f + phase * height);
                part.localRotation = Quaternion.Euler(phase * 210, i * 39, phase * 137);
            }
        }
    }
}
