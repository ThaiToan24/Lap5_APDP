using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLap5
{
    internal class PaymentServiceTest
    {
        public class PaymentServiceTests
        {
            [Fact]
            public void MakePayment_ShouldReturnTrue_WhenPaymentIsSuccessful()
            {
                var mockGateway = new Mock<IPaymentGateway>();
                mockGateway.Setup(g => g.ProcessPayment(It.IsAny<string>(), It.IsAny<decimal>())).Returns(true);

                var service = new PaymentService(mockGateway.Object);

                // Act
                var result = service.MakePayment("123456", 100); // account hợp lệ

                // Assert
                Assert.True(result);
            }

            [Fact]
            public void MakePayment_ShouldThrowException_ForInvalidAccountNumber()
            {
                var mockGateway = new Mock<IPaymentGateway>();
                var service = new PaymentService(mockGateway.Object);

                Assert.Throws<ArgumentException>(() => service.MakePayment("12345", 100)); // account không hợp lệ
            }
        }
    }
}
