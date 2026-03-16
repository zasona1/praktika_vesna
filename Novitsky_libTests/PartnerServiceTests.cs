using Microsoft.VisualStudio.TestTools.UnitTesting;
using NovitskyPartnersLib.Models;
using NovitskyPartnersLib.Services;
using System;
using System.Linq;
namespace NovitskyPartnersLib.Tests.Services
{
    [TestClass]
    public class PartnerServiceTests
    {
        private PartnerService _service;
        private Partner _testPartner;

        [TestInitialize]
        public void Setup()
        {
            _service = new PartnerService();

            var types = _service.GetPartnerTypes();
            if (types.Count == 0)
            {
                Assert.Inconclusive("В базе данных нет типов партнеров");
            }

            _testPartner = new Partner
            {
                PartnerTypeId = types.First().Id,
                Name = "ТЕСТОВЫЙ ПАРТНЕР " + DateTime.Now.Ticks,
                DirectorName = "Тестов Тест Тестович",
                Email = $"test_{DateTime.Now.Ticks}@test.ru",
                Phone = "+7(999)999-99-99",
                Address = "Тестовый адрес",
                Rating = 5
            };
        }

        [TestCleanup]
        public void Cleanup()
        {
            try
            {
                if (_testPartner != null && _testPartner.Id > 0)
                {
                    _service.DeletePartner(_testPartner.Id);
                }
            }
            catch { }

            _service?.Dispose();
        }

        [TestMethod]
        public void TestConnection_ShouldReturnTrue()
        {
            var result = _service.TestConnection();

            Assert.IsTrue(result, "Подключение к базе данных должно быть успешным");
        }

        [TestMethod]
        public void GetPartnerTypes_ShouldReturnList()
        {
            var types = _service.GetPartnerTypes();

            Assert.IsNotNull(types);
            Assert.IsTrue(types.Count > 0, "Должны быть загружены типы партнеров");
            Assert.IsTrue(types.Any(t => !string.IsNullOrEmpty(t.Name)));
        }

        [TestMethod]
        public void GetAllPartners_ShouldReturnList()
        {
            var partners = _service.GetAllPartners();

            Assert.IsNotNull(partners);
            Assert.IsTrue(partners.Count > 0, "Должны быть загружены партнеры");

            var firstPartner = partners.FirstOrDefault();
            if (firstPartner != null)
            {
                Assert.IsNotNull(firstPartner.PartnerType, "Должен быть загружен тип партнера");
            }
        }

        [TestMethod]
        public void AddPartner_ShouldAddNewPartner()
        {
            _service.AddPartner(_testPartner);

            Assert.IsTrue(_testPartner.Id > 0, "ID должен быть присвоен после добавления");

            var addedPartner = _service.GetPartnerById(_testPartner.Id);
            Assert.IsNotNull(addedPartner);
            Assert.AreEqual(_testPartner.Name, addedPartner.Name);
            Assert.AreEqual(_testPartner.DirectorName, addedPartner.DirectorName);
            Assert.AreEqual(_testPartner.Email, addedPartner.Email);
            Assert.AreEqual(_testPartner.Rating, addedPartner.Rating);
        }

        [TestMethod]
        public void GetPartnerById_ExistingId_ReturnsPartner()
        {
            _service.AddPartner(_testPartner);

            var partner = _service.GetPartnerById(_testPartner.Id);

            Assert.IsNotNull(partner);
            Assert.AreEqual(_testPartner.Id, partner.Id);
            Assert.AreEqual(_testPartner.Name, partner.Name);
        }

        [TestMethod]
        public void GetPartnerById_NonExistingId_ReturnsNull()
        {
            var partner = _service.GetPartnerById(-1);

            Assert.IsNull(partner);
        }

        [TestMethod]
        public void UpdatePartner_ShouldUpdateExistingPartner()
        {
            _service.AddPartner(_testPartner);

            _testPartner.Name = "ОБНОВЛЕННЫЙ ТЕСТОВЫЙ ПАРТНЕР";
            _testPartner.Rating = 8;
            _testPartner.DirectorName = "Петров Петр Петрович";
            _service.UpdatePartner(_testPartner);

            var updatedPartner = _service.GetPartnerById(_testPartner.Id);
            Assert.IsNotNull(updatedPartner);
            Assert.AreEqual("ОБНОВЛЕННЫЙ ТЕСТОВЫЙ ПАРТНЕР", updatedPartner.Name);
            Assert.AreEqual(8, updatedPartner.Rating);
            Assert.AreEqual("Петров Петр Петрович", updatedPartner.DirectorName);
        }

        [TestMethod]
        public void DeletePartner_ShouldRemovePartner()
        {
            _service.AddPartner(_testPartner);
            var partnerId = _testPartner.Id;

            _service.DeletePartner(partnerId);

            var deletedPartner = _service.GetPartnerById(partnerId);
            Assert.IsNull(deletedPartner);
        }

        [TestMethod]
        public void GetPartnerSales_ExistingPartner_ReturnsSales()
        {
            _service.AddPartner(_testPartner);

            var context = new NovitskyPartnersLib.Data.PartnersDbContext();
            var product = context.Products.FirstOrDefault();

            if (product != null)
            {
                var sale = new Sale
                {
                    PartnerId = _testPartner.Id,
                    ProductId = product.Id,
                    Quantity = 10,
                    SaleDate = DateTime.Now
                };
                context.Sales.Add(sale);
                context.SaveChanges();
            }

            var sales = _service.GetPartnerSales(_testPartner.Id);

            Assert.IsNotNull(sales);
        }

        [TestMethod]
        public void GetPartnerSales_NonExistingPartner_ReturnsEmptyList()
        {
            var sales = _service.GetPartnerSales(-1);

            Assert.IsNotNull(sales);
            Assert.AreEqual(0, sales.Count);
        }

        [TestMethod]
        public void GetAllPartners_IncludesSalesAndProducts()
        {
            var partners = _service.GetAllPartners();

            Assert.IsNotNull(partners);

            var partnerWithSales = partners.FirstOrDefault(p => p.Sales != null);
            if (partnerWithSales != null)
            {
                var saleWithProduct = partnerWithSales.Sales.FirstOrDefault(s => s.Product != null);
                if (saleWithProduct != null)
                {
                    Assert.IsNotNull(saleWithProduct.Product.Name);
                    Assert.IsTrue(saleWithProduct.Product.Price > 0);
                }
            }
        }

        [TestMethod]
        public void PartnerDiscount_CalculatedCorrectly_FromDatabase()
        {
            _service.AddPartner(_testPartner);

            var context = new NovitskyPartnersLib.Data.PartnersDbContext();
            var product = context.Products.FirstOrDefault();

            if (product != null)
            {
                context.Sales.Add(new Sale
                {
                    PartnerId = _testPartner.Id,
                    ProductId = product.Id,
                    Quantity = 5,
                    SaleDate = DateTime.Now
                });
                context.Sales.Add(new Sale
                {
                    PartnerId = _testPartner.Id,
                    ProductId = product.Id,
                    Quantity = 5,
                    SaleDate = DateTime.Now
                });
                context.SaveChanges();
            }

            var partner = _service.GetPartnerById(_testPartner.Id);

            Assert.IsNotNull(partner);
            if (partner.Sales != null && partner.Sales.Any())
            {
                var total = partner.TotalSalesAmount;
                var discount = partner.DiscountPercent;

                Assert.IsTrue(total > 0);
                if (total >= 10000 && total < 50000)
                {
                    Assert.AreEqual(5, discount);
                }
            }
        }
    }
}