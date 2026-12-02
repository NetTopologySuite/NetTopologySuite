using System;
using NetTopologySuite.Geometries;

namespace Open.Topology.TestRunner
{
    /// <summary>
    /// The overlay and relate implementations a corpus pass installs.
    /// </summary>
    /// <remarks>
    /// The corpus nowhere states which implementation it expects, and for 130 of its cases the
    /// answer depends on that choice. A pass therefore has to name the pair it installed, so that
    /// a case which fails is attributed to an implementation rather than to the library at large.
    /// </remarks>
    public sealed class CorpusEngine
    {
        private CorpusEngine(string name, GeometryOverlay overlay, GeometryRelate relate)
        {
            Name = name;
            Overlay = overlay;
            Relate = relate;
        }

        /// <summary>
        /// What this library installs for a caller who asks for nothing, which is also what JTS
        /// installs by default: <c>OVERLAY_NG_DEFAULT</c> and <c>RELATE_NG_DEFAULT</c> are both
        /// <c>false</c> in JTS master.
        /// </summary>
        public static CorpusEngine Default { get; } =
            new CorpusEngine("default", GeometryOverlay.Legacy, GeometryRelate.Legacy);

        /// <summary>
        /// The newer implementations, which a caller has to ask for by name.
        /// </summary>
        public static CorpusEngine NG { get; } =
            new CorpusEngine("NG", GeometryOverlay.NG, GeometryRelate.NG);

        /// <summary>The name this pass carries in a test name.</summary>
        public string Name { get; }

        /// <summary>The overlay implementation this pass installs.</summary>
        public GeometryOverlay Overlay { get; }

        /// <summary>The relate implementation this pass installs.</summary>
        public GeometryRelate Relate { get; }

        /// <summary>
        /// The pass of the given <see cref="Name"/>.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown for a name no pass carries, rather than answered with the default pass: a
        /// manifest entry naming a pass that does not exist would otherwise be read as belonging
        /// to the other one and quietly exclude the wrong case.
        /// </exception>
        public static CorpusEngine Named(string name)
        {
            if (string.Equals(name, Default.Name, StringComparison.Ordinal))
                return Default;

            if (string.Equals(name, NG.Name, StringComparison.Ordinal))
                return NG;

            throw new ArgumentOutOfRangeException(nameof(name), name, "No corpus pass carries this name.");
        }

        /// <inheritdoc/>
        public override string ToString() => Name;
    }
}
