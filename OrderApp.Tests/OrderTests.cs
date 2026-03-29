using NUnit.Framework;
using System;
using System.Threading.Tasks;
using Moq;
using OrderApp.Interfaces;
using OrderApp.Models;

namespace OrderApp.Tests
{
    [TestFixture]
    public class OrderTests
    {
        private Mock<IOrderService> _orderServiceMock;
        private IOrder _order;

        [SetUp]
        public void Setup()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _order = new Order(_orderServiceMock.Object, 1000m);
        }


        //Functional Tests
        [Test]
        public void Should_Buy_When_Price_Lessthan_Threshold()
        {
            _order.RespondToTick("iPhone-15", 950m);
            _orderServiceMock.Verify(x => x.Buy("iPhone-15", 1, 950m), Times.Once());
        }

        [Test]
        public void Should_Not_Buy_When_Price_Morethan_Threshold()
        {
            _order.RespondToTick("iPhone-15", 1050m);
            _orderServiceMock.Verify(x => x.Buy(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
        }

        [Test]
        public void Should_Not_Buy_When_Price_Equals_Threshold()
        {
            _order.RespondToTick("iPhone-15", 1000m);
            _orderServiceMock.Verify(x => x.Buy(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }


        //Event Tests
        [Test]
        public void Should_Raise_PlacedEvent_When_Order_Is_Placed()
        {
            bool raised = false;
            _order.Placed += e => raised = true;
            _order.RespondToTick("iPhone-15", 900m);

            Assert.IsTrue(raised);
        }

        [Test]
        public void Should_Not_Raise_PlacedEvent_When_No_Order()
        {
            bool raised = false;

            _order.Placed += e => raised = true;

            _order.RespondToTick("iPhone-15", 1100m);

            Assert.IsFalse(raised);
        }

        [Test]
        public void Should_Raise_Placed_Event_Only_Once()
        {
            int count = 0;

            _order.Placed += e => count++;

            Parallel.For(0, 20, i =>
            {
                _order.RespondToTick("iPhone-15", 900m);
            });

            Assert.AreEqual(1, count);
        }

        // Error Handling Tests
        [Test]
        public void Should_Raise_Error_Event_When_Buy_Throws_Exception()
        {
            _orderServiceMock
                .Setup(x => x.Buy(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>()))
                .Throws(new Exception("Failure"));

            bool raised = false;

            _order.Errored += e => raised = true;

            _order.RespondToTick("iPhone-15", 900m);

            Assert.IsTrue(raised);
        }

        [Test]
        public void Should_Not_Attempt_Second_Buy_After_Error()
        {
            _orderServiceMock
                .Setup(x => x.Buy(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>()))
                .Throws(new Exception("Failure"));

            _order.RespondToTick("iPhone-15", 900m);
            _order.RespondToTick("iPhone-15", 800m);

            _orderServiceMock.Verify(x => x.Buy(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>()), Times.Once);
        }

        //Thread Safety Tests 
        [Test]
        public void Should_Buy_Only_Once_In_MultiThreaded_Scenario()
        {
            Parallel.For(0, 50, i =>
            {
                _order.RespondToTick("iPhone-15", 950m);
            });

            _orderServiceMock.Verify(x => x.Buy("iPhone-15", 1, 950m), Times.Once);
        }

        [Test]
        public void Should_Raise_Placed_Event_Only_Once_In_MultiThreaded_Scenario()
        {
            int count = 0;

            _order.Placed += e => count++;

            Parallel.For(0, 50, i =>
            {
                _order.RespondToTick("iPhone-15", 900m);
            });

            Assert.AreEqual(1, count);
        }

        // Idempotency Tests
        [Test]
        public void Should_Only_Buy_Once_When_Called_Multiple_Times()
        {
            _order.RespondToTick("iPhone-15", 900m);
            _order.RespondToTick("iPhone-15", 800m);

            _orderServiceMock.Verify(x => x.Buy("iPhone-15", 1, 900m), Times.Once);
        }

        [Test]
        public void Should_Not_Buy_After_Order_Already_Placed()
        {
            _order.RespondToTick("iPhone-15", 900m);
            _order.RespondToTick("iPhone-15", 500m);

            _orderServiceMock.Verify(x => x.Buy(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>()), Times.Once);
        }

    }
}