using NetTopologySuite.Tests.XUnit;

// The corpus cases that fail under the NG pass, as declared for the pass named "NG".
//
// The runner executes the whole corpus twice: once under the overlay and relate implementations
// this library installs by default, and once under the NG ones. Both passes are needed because
// the corpus never says which implementation it expects, and for 130 of its cases the answer
// differs. Without the second pass the 130 entries in KnownFailuresList.cs rest on a measurement
// recorded in #903 that nothing repeats; with it, the claim that they pass under NG is something
// the suite checks on every run.
//
// This pass fails 36 cases where the default one fails 164. They are declared the same way, with
// the same guard against drifting off their case, and they carry the same FailureCase category -
// so a run on the default filter sees neither pass's failures, and a run that drops the filter
// sees both.
//
// ---- 6 cases: these pass under the default implementations and fail under NG ------------------
//
// The reason this library's defaults are what the runner installs. Four of the six are in general
// and validate - the only two directories upstream's own CoreGeometryXMLTest runs - so switching
// the runner to NG would break cases that upstream asserts on, to fix cases upstream does not
// look at. All six answer differently rather than throwing.

[assembly: KnownCorpusFailure(
    "general/TestOverlayAAPrec.xml", 13,
    "mAA - shells close together - 1",
    "passes under the GeometryOverlay.Legacy and GeometryRelate.Legacy this library installs by default, and fails under NG",
    "#903", "NG")]
[assembly: KnownCorpusFailure(
    "general/TestOverlayAAPrec.xml", 44,
    "AA - Polygon with hole with outward sliver cut by polygon - 1",
    "passes under the GeometryOverlay.Legacy and GeometryRelate.Legacy this library installs by default, and fails under NG",
    "#903", "NG")]
[assembly: KnownCorpusFailure(
    "general/TestOverlayLLPrec.xml", 1,
    "LL - narrow V - 2",
    "passes under the GeometryOverlay.Legacy and GeometryRelate.Legacy this library installs by default, and fails under NG",
    "#903", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestOverlay.xml", 0,
    "http://trac.osgeo.org/geos/ticket/275",
    "passes under the GeometryOverlay.Legacy and GeometryRelate.Legacy this library installs by default, and fails under NG",
    "#903", "NG")]
[assembly: KnownCorpusFailure(
    "misc/geos-bug838-union.xml", 0,
    "Union of two valid polygons resulting in an invalid geometry in JTS 1.15. See ht",
    "passes under the GeometryOverlay.Legacy and GeometryRelate.Legacy this library installs by default, and fails under NG",
    "#903", "NG")]
[assembly: KnownCorpusFailure(
    "validate/TestRelatePL.xml", 17,
    "P/L-2: a point and a zero-length line - 7",
    "passes under the GeometryOverlay.Legacy and GeometryRelate.Legacy this library installs by default, and fails under NG",
    "#903", "NG")]

// ---- 30 cases: these fail under either implementation ----------------------------------------
//
// The same thirty that KnownFailuresList.cs declares for the default pass, with the reasons the
// maintainer established in #904 by running them through JTS. Declaring them here as well is what
// keeps this pass honest: a case that fails whatever is installed is not evidence for either
// implementation, and leaving it out would make the NG pass look better than it is.

[assembly: KnownCorpusFailure(
    "failure/TestBufferFailure.xml", 1,
    "http://lists.osgeo.org/pipermail/postgis-users/2013-January/036334.html Buffer r",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestOverlayNGFailure.xml", 0,
    "TopologyException on union of valid geometries https://github.com/libgeos/geos/i",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestOverlayNGFailure.xml", 1,
    "Incorrect intersection and difference results https://github.com/libgeos/geos/is",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestOverlayNGFailure.xml", 2,
    "Incorrect result in union and intersection https://github.com/libgeos/geos/issue",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestOverlayNGFailure.xml", 3,
    "Union produces incorrect result. https://github.com/shapely/shapely/issues/1871",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestOverlayNGFailure.xml", 4,
    "Union and intersection produce incorrect result. https://github.com/JuliaGeo/Lib",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestReducePrecisionFailure.xml", 1,
    "",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestReducePrecisionFailure.xml", 2,
    "simplified version of #2",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestReducePrecisionFailure.xml", 3,
    "",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "failure/TestReducePrecisionFailure.xml", 4,
    "Canonical version of #2",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 20,
    "#21 Polygon - gid: 2521",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 33,
    "#34 Polygon - gid: 2534",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 38,
    "#39 Polygon - gid: 2539",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 40,
    "#41 Polygon - gid: 2541",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 41,
    "#42 Polygon - gid: 2542",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 54,
    "#55 Polygon - gid: 2555",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 76,
    "#77 Polygon - gid: 2577",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 77,
    "#78 Polygon - gid: 2578",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 81,
    "#82 Polygon - gid: 2582",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 86,
    "#87 Polygon - gid: 2587",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 91,
    "#92 Polygon - gid: 2592",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 93,
    "#94 Polygon - gid: 2594",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 94,
    "#95 Polygon - gid: 2595",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 97,
    "#98 Polygon - gid: 2598",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestBufferExternal2.xml", 98,
    "#99 Polygon - gid: 2599",
    "the buffer output is bit-identical to JTS; the expected value in the corpus predates JTS buffer changes and is stale, measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestOverlay.xml", 1,
    "http://trac.osgeo.org/geos/ticket/488 TopologyException unioning two valid polyg",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestOverlay.xml", 2,
    "https://trac.osgeo.org/geos/ticket/368",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestOverlay.xml", 3,
    "https://trac.osgeo.org/geos/ticket/522",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "misc/TestOverlay.xml", 4,
    "https://trac.osgeo.org/geos/ticket/737",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
[assembly: KnownCorpusFailure(
    "robust/TestRobustRelateFloat.xml", 0,
    "A/P - Point is on boundary of polygon. Orientation algorithms including CGAlgori",
    "fails the same way in JTS master, so not specific to this port; measured by the maintainer in #904",
    "#904", "NG")]
