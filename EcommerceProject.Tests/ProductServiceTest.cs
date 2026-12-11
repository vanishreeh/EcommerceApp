using Moq;
using NUnit.Framework;
using ProductAPP.Dao;
using ProductAPP.Exceptions;
using ProductAPP.Model;
using ProductAPP.Services;

namespace EcommerceProject.Tests
{
    public class ProductServiceTest
    {
        private Mock<IProductDao> _mockDao = null;
        private ProductService _service = null;

        [SetUp]
        public void SetUp()
        {
            //create mock for dao
            _mockDao = new Mock<IProductDao>();
            _service=new ProductService(_mockDao.Object);


        }

        private Product GetValidProduct()
        {
            return new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 55000,
                CategoryId = 1
            };
        }
        //TestCase_001
        [Test]
        public void GetAllProducts_Returns_ProductList()
        {
            //Arrange
            var expectedResult=new List<Product>
            {
                GetValidProduct(),
                new Product
                {
                ProductId = 2,
                ProductName = "Keyboard",
                Price = 5000,
                CategoryId = 1
                }
            
            };
            _mockDao.Setup(dao => dao.GetAllProducts())
                    .Returns(expectedResult);

            //Act
            var actualResult= _service.GetAllProducts();
            //Assert
            Assert.That(actualResult, Has.Count.EqualTo(2));
            Assert.That(actualResult[0].ProductName, Is.EqualTo("Laptop"));

            _mockDao.Verify(
                dao => dao.GetAllProducts(), Times.Once);

        }

        [Test]
        public void GetProductById_ValidId_ReturnsProduct()
        {
            //Arrange
            var expectedProduct = GetValidProduct();
            _mockDao.Setup(dao => dao.GetProductById(1))
                   .Returns(expectedProduct);

            //Act
           var actualValue= _service.GetProductById(10);
            //Assert
            Assert.That(actualValue,Is.EqualTo(expectedProduct));

            _mockDao.Verify(
                dao => dao.GetProductById(1), Times.Once);
        }
        [Test]
        public void GetProductById_WhenDaoReturnsNull_ThrowsProductNotFoundException()
        {
            // Arrange
            int productId = 42;
            _mockDao
                .Setup(dao => dao.GetProductById(productId))
                .Returns((Product?)null);

            // Act & Assert
            var ex = Assert.Throws<ProductNotFoundException>(() =>
                _service.GetProductById(productId));

            Assert.That(ex!.Message, Does.Contain(productId.ToString()));
            _mockDao.Verify(dao => dao.GetProductById(productId), Times.Once);
        }

    }
}
