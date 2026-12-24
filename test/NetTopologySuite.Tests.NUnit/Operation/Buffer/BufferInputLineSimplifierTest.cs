using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.Operation.Buffer;
using NUnit.Framework;

namespace NetTopologySuite.Tests.NUnit.Operation.Buffer
{
    /// <summary>
    /// Tests endpoint preservation in buffer input simplification.
    /// </summary>
    public class BufferInputLineSimplifierTest
    {
        private readonly WKTReader _reader = new WKTReader();

        [TestCase("LINESTRING (56 -70, 97 -19, 127 -49, 127 -50)", 0.01)]
        [TestCase("LINESTRING (56 -70, 97 -19, 127 -49.9, 127 -50)", 0.001)]
        public void TestBufferDoesNotCreateHole(string wkt, double simplifyFactor)
        {
            var line = _reader.Read(wkt);
            var parameters = new BufferParameters { SimplifyFactor = simplifyFactor };
            CheckNoHoles(line, parameters);
            CheckNoHoles(line.Reverse(), parameters);
        }

        private static void CheckNoHoles(Geometry line, BufferParameters parameters)
        {
            var result = BufferOp.Buffer(line, 100, parameters);
            Assert.That(result, Is.InstanceOf<Polygon>());
            Assert.That(result.IsValid);
            Assert.That(((Polygon)result).NumInteriorRings, Is.EqualTo(0));
            Assert.That(result.Covers(line));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TestOpenLineEndSegmentsPreserved(double tolerance)
        {
            var line = _reader.Read("LINESTRING (56 -70, 97 -19, 127 -49, 127 -50)");
            CheckEndSegments(line.Coordinates, tolerance);
            CheckEndSegments(line.Reverse().Coordinates, tolerance);
        }

        private static void CheckEndSegments(Coordinate[] input, double tolerance)
        {
            var result = BufferInputLineSimplifier.Simplify(input, tolerance);
            Assert.That(result.Length, Is.GreaterThanOrEqualTo(2));
            Assert.That(result[0], Is.EqualTo(input[0]));
            Assert.That(result[1], Is.EqualTo(input[1]));
            Assert.That(result[result.Length - 2], Is.EqualTo(input[input.Length - 2]));
            Assert.That(result[result.Length - 1], Is.EqualTo(input[input.Length - 1]));
        }

        [Test]
        public void TestShortLinesPreserved()
        {
            Coordinate[][] lines =
            {
                new Coordinate[0],
                new[] { new Coordinate(0, 0) },
                new[] { new Coordinate(0, 0), new Coordinate(1, 0) },
                new[] { new Coordinate(0, 0), new Coordinate(1, -0.1), new Coordinate(2, 0) }
            };
            foreach (var input in lines)
                Assert.That(BufferInputLineSimplifier.Simplify(input, 1), Is.EqualTo(input));
        }

        [Test]
        public void TestOpenLineInteriorStillSimplified()
        {
            var input = _reader.Read("LINESTRING (0 0, 1 0, 2 -0.1, 3 0, 4 0)").Coordinates;
            var result = BufferInputLineSimplifier.Simplify(input, 0.2);
            Assert.That(result.Length, Is.EqualTo(4));
            CheckEndSegments(input, 0.2);
        }

        [Test]
        public void TestRingEndSegmentsCanStillBeSimplified()
        {
            var input = _reader.Read("LINEARRING (0 0, 5 -0.1, 10 0, 10 10, 0 10, -0.1 5, 0 0)").Coordinates;
            var result = BufferInputLineSimplifier.Simplify(input, 0.2);
            Assert.That(result.Length, Is.EqualTo(5));
            Assert.That(result[0], Is.EqualTo(result[result.Length - 1]));
            Assert.That(result[1], Is.EqualTo(new Coordinate(10, 0)));
            Assert.That(result[result.Length - 2], Is.EqualTo(new Coordinate(0, 10)));
        }
    }
}
