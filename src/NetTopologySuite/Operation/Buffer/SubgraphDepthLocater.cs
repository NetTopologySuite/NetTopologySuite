using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using NetTopologySuite.GeometriesGraph;
using Position = NetTopologySuite.Geometries.Position;

namespace NetTopologySuite.Operation.Buffer
{
    /// <summary>
    /// Locates a subgraph inside a set of subgraphs,
    /// in order to determine the outside depth of the subgraph.
    /// The input subgraphs are assumed to have had depths
    /// already calculated for their edges.
    /// </summary>
    internal class SubgraphDepthLocater
    {
        private readonly IList<BufferSubgraph> _subgraphs;
        private readonly LineSegment _seg = new LineSegment();

        /// <summary>
        ///
        /// </summary>
        /// <param name="subgraphs"></param>
        public SubgraphDepthLocater(IList<BufferSubgraph> subgraphs)
        {
            _subgraphs = subgraphs;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public int GetDepth(Coordinate p)
        {
            //ArrayList stabbedSegments = new ArrayList(FindStabbedSegments(p).CastPlatform());
            var stabbedSegments = new List<DepthSegment>(FindStabbedSegments(p));
            // if no segments on stabbing line subgraph must be outside all others.
            if (stabbedSegments.Count == 0)
                return 0;
            var ds = stabbedSegments.Min();
            return ds.LeftDepth;
        }

        /// <summary>
        /// Finds all non-horizontal segments intersecting the stabbing line.
        /// The stabbing line is the ray to the right of stabbingRayLeftPt.
        /// </summary>
        /// <param name="stabbingRayLeftPt">The left-hand origin of the stabbing line.</param>
        /// <returns>A List of {DepthSegments} intersecting the stabbing line.</returns>
        private IList<DepthSegment> FindStabbedSegments(Coordinate stabbingRayLeftPt)
        {
            var stabbedSegments = new List<DepthSegment>();
            foreach (var bsg in _subgraphs)
            {
                FindStabbedSegments(stabbingRayLeftPt, bsg.DirectedEdges, stabbedSegments);
            }
            return stabbedSegments;
        }

        /// <summary>
        /// Finds all non-horizontal segments intersecting the stabbing line
        /// in the list of dirEdges.
        /// The stabbing line is the ray to the right of stabbingRayLeftPt.
        /// </summary>
        /// <param name="stabbingRayLeftPt">The left-hand origin of the stabbing line.</param>
        /// <param name="dirEdges"></param>
        /// <param name="stabbedSegments">The current list of DepthSegments intersecting the stabbing line.</param>
        private void FindStabbedSegments(Coordinate stabbingRayLeftPt, IEnumerable<DirectedEdge> dirEdges, IList<DepthSegment> stabbedSegments)
        {
            /*
            * Check all forward DirectedEdges only.  This is still general,
            * because each Edge has a forward DirectedEdge.
            */
            foreach (var de in dirEdges)
            {
                if (!de.IsForward)
                    continue;
                FindStabbedSegments(stabbingRayLeftPt, de, stabbedSegments);
            }
        }

        /// <summary>
        /// Finds all non-horizontal segments intersecting the stabbing line
        /// in the input dirEdge.
        /// The stabbing line is the ray to the right of stabbingRayLeftPt.
        /// </summary>
        /// <param name="stabbingRayLeftPt">The left-hand origin of the stabbing line.</param>
        /// <param name="dirEdge"></param>
        /// <param name="stabbedSegments">The current list of DepthSegments intersecting the stabbing line.</param>
        private void FindStabbedSegments(Coordinate stabbingRayLeftPt, DirectedEdge dirEdge, IList<DepthSegment> stabbedSegments)
        {
            var pts = dirEdge.Edge.Coordinates;
            for (int i = 0; i < pts.Length - 1; i++)
            {
                _seg.P0 = pts[i];
                _seg.P1 = pts[i + 1];
                // ensure segment always points upwards
                if (_seg.P0.Y > _seg.P1.Y)
                    _seg.Reverse();

                // skip segment if it is left of the stabbing line
                double maxx = Math.Max(_seg.P0.X, _seg.P1.X);
                if (maxx < stabbingRayLeftPt.X) continue;

                // skip horizontal segments (there will be a non-horizontal one carrying the same depth info
                if (_seg.IsHorizontal) continue;

                // skip if segment is above or below stabbing line
                if (stabbingRayLeftPt.Y < _seg.P0.Y || stabbingRayLeftPt.Y > _seg.P1.Y) continue;

                // skip if stabbing ray is right of the segment
                if (Orientation.Index(_seg.P0, _seg.P1, stabbingRayLeftPt) == OrientationIndex.Right) continue;

                // stabbing line cuts this segment, so record it
                int depth = dirEdge.GetDepth(Position.Left);
                // if segment direction was flipped, use RHS depth instead
                if (!_seg.P0.Equals(pts[i]))
                    depth = dirEdge.GetDepth(Position.Right);
                var ds = new DepthSegment(_seg, depth);
                stabbedSegments.Add(ds);
            }
        }

        /// <summary>
        /// A segment from a directed edge which has been assigned a depth value
        /// for its sides.
        /// </summary>
        internal class DepthSegment : IComparable<DepthSegment>
        {
            private readonly LineSegment _upwardSeg;

            /// <summary>
            /// Gets or sets the depth to the left of this segment
            /// </summary>
            public int LeftDepth { get; }

            /// <summary>
            /// Initializes this DepthSegments
            /// </summary>
            /// <param name="seg">A line segment</param>
            /// <param name="depth">A depth value</param>
            public DepthSegment(LineSegment seg, int depth)
            {
                // Assert: input seg is upward (p0.y <= p1.y)
                _upwardSeg = new LineSegment(seg);
                LeftDepth = depth;
            }

            /// <summary>
            /// Gets a value indicating if the segment is pointing upward
            /// </summary>
            public bool IsUpward => _upwardSeg.P0.Y <= _upwardSeg.P1.Y;

            /// <summary>
            /// A comparison operation
            /// which orders segments left to right
            /// along some horizontal line.
            /// If segments don't touch the same line,
            /// or touch at the same point,
            /// they are compared in their Y extent.
            /// </summary>
            /// <remarks>
            /// Assumes the segments are normalized.
            /// <para/>
            /// The definition of ordering is:
            /// <list type="table">
            /// <item><term>-1</term><description>if DS1.seg is left of or below DS2.seg (DS1 &lt; DS2).</description></item>
            /// <item><term>1</term><description>if DS1.seg is right of or above DS2.seg (DS1 &gt; DS2).</description></item>
            /// <item><term>0</term><description>if the segments are identical</description></item>
            /// </list>
            /// </remarks>
            /// <param name="other">A DepthSegment</param>
            /// <returns>The comparison value</returns>
            public int CompareTo(DepthSegment other)
            {
                var otherSeg = other._upwardSeg;

                // If segments are disjoint in X, X values provides ordering.
                // This is the most common case.
                if (_upwardSeg.MinX > otherSeg.MaxX)
                    return 1;
                if (_upwardSeg.MaxX < otherSeg.MinX)
                    return -1;

                // The segments Y ranges should intersect since they lie on same stabbing line.
                // But check for this and provide a result based on Y ordering
                if (_upwardSeg.MinY > otherSeg.MaxY)
                    return 1;
                if (_upwardSeg.MaxY < otherSeg.MinY)
                    return -1;

                // Check if some segment point is left or right
                // of the other segment in its Y extent.
                int comp00 = ComparePointInYExtent(_upwardSeg.P0, otherSeg);
                if (comp00 != 0) return comp00;
                int comp01 = ComparePointInYExtent(_upwardSeg.P1, otherSeg);
                if (comp01 != 0) return comp01;

                // negate orientation for other/this checks
                int comp10 = -ComparePointInYExtent(otherSeg.P0, _upwardSeg);
                if (comp10 != 0) return comp10;
                int comp11 = -ComparePointInYExtent(otherSeg.P1, _upwardSeg);
                if (comp11 != 0) return comp11;

                // If point checks in Y range are indeterminate,
                // segments touch at a point
                // and lie above and below that point, or are horizontal.
                // Order according to their Y values.
                // (The ordering in this case doesn't matter, it just has to be consistent)
                if (_upwardSeg.MaxY > otherSeg.MaxY)
                    return 1;
                if (_upwardSeg.MaxY < otherSeg.MaxY)
                    return -1;

                // If both are horizontal order by X
                if (_upwardSeg.IsHorizontal && otherSeg.IsHorizontal)
                {
                    if (_upwardSeg.MinX < otherSeg.MinX)
                        return -1;
                    if (_upwardSeg.MinX > otherSeg.MinX)
                        return 1;
                }

                // assert: segments are equal
                return 0;
            }

            /// <summary>
            /// Compares a point to a segment for left/right position,
            /// as long as the point lies within the segment Y extent.
            /// Otherwise the point is not comparable.
            /// If the point is not comparable or it lies on the segment
            /// returns 0.
            /// </summary>
            private static int ComparePointInYExtent(Coordinate p, LineSegment seg)
            {
                // if point is comparable to segment
                if (p.Y >= seg.MinY && p.Y <= seg.MaxY)
                {
                    // flip sign, since orientation and order relation are opposite
                    switch (seg.OrientationIndex(p))
                    {
                        case 1:
                            return -1;
                        case -1:
                            return 1;
                    }

                    // collinear, so indeterminate
                }

                // not computable
                return 0;
            }

            //public int OLDcompareTo(object obj)
            //{
            //    var other = (DepthSegment)obj;

            //    // fast check if segments are trivially ordered along X
            //    if (_upwardSeg.MinX > other._upwardSeg.MaxX) return 1;
            //    if (_upwardSeg.MaxX < other._upwardSeg.MinX) return -1;

            //    /*
            //     * try and compute a determinate orientation for the segments.
            //     * Test returns 1 if other is left of this (i.e. this > other)
            //     */
            //    int orientIndex = _upwardSeg.OrientationIndex(other._upwardSeg);
            //    if (orientIndex != 0) return orientIndex;

            //    /*
            //     * If comparison between this and other is indeterminate,
            //     * try the opposite call order.
            //     * The sign of the result needs to be flipped.
            //     */
            //    orientIndex = -1 * other._upwardSeg.OrientationIndex(_upwardSeg);
            //    if (orientIndex != 0) return orientIndex;

            //    // otherwise, use standard lexicographic segment ordering
            //    return _upwardSeg.CompareTo(other._upwardSeg);
            //}

            public override string ToString()
            {
                return _upwardSeg.ToString();
            }
        }
    }
}
