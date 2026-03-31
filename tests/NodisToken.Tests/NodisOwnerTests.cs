using Microsoft.VisualStudio.TestTools.UnitTesting;
using Neo.Extensions;
using Neo.SmartContract.Testing.TestingStandards;

namespace NodisToken.Tests
{
    [TestClass]
    public class NodisOwnerTests : OwnableTests<Neo.SmartContract.Testing.NodisToken>
    {
        /// <summary>
        /// Initialize Test
        /// </summary>
        public NodisOwnerTests() : base(Neo.SmartContract.Testing.NodisToken.Nef, Neo.SmartContract.Testing.NodisToken.Manifest)
        {
            TestCleanup.TestInitialize(typeof(Neo.SmartContract.Testing.NodisToken));
        }

        [TestMethod]
        public void TestUpdate()
        {
            // Ok
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.Update(Neo.SmartContract.Testing.NodisToken.Nef.ToArray(), null);

            // No Ok
            Engine.SetTransactionSigners(Engine.ValidatorsAddress);
            Assert.Throws<Exception>(() => Contract.Update(Neo.SmartContract.Testing.NodisToken.Nef.ToArray(), null));
        }
    }
}
