using System.Collections.Generic;
using NUnit.Framework;
using Open.Topology.TestRunner;

namespace NetTopologySuite.Tests.XUnit
{
    public class ValidateCorpusTests : XmlCorpusRunner
    {
        public static IEnumerable<TestCaseData> Cases => CasesIn("validate");

        [TestCaseSource(nameof(Cases))]
        public void Run(string file, int index, CorpusEngine engine) => RunCase(file, index, engine);
    }
}
