using Microsoft.EntityFrameworkCore;
using NovitskyPartnersLib.Data;
using NovitskyPartnersLib.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NovitskyPartnersLib.Services
{
    public class PartnerService : IDisposable
    {
        private readonly PartnersDbContext _context;

        public PartnerService()
        {
            _context = new PartnersDbContext();
        }

        public List<Partner> GetAllPartners()
        {
            return _context.Partners
                .Include(p => p.PartnerType)
                .Include(p => p.Sales)
                .ThenInclude(s => s.Product)
                .OrderBy(p => p.Name)
                .ToList();
        }

        public Partner GetPartnerById(int id)
        {
            return _context.Partners
                .Include(p => p.PartnerType)
                .Include(p => p.Sales)
                .ThenInclude(s => s.Product)
                .FirstOrDefault(p => p.Id == id);
        }

        public void AddPartner(Partner partner)
        {
            partner.CreatedAt = DateTime.Now;
            _context.Partners.Add(partner);
            _context.SaveChanges();
        }

        public void UpdatePartner(Partner partner)
        {
            var existing = _context.Partners.Find(partner.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(partner);
                _context.SaveChanges();
            }
        }

        public void DeletePartner(int id)
        {
            var partner = _context.Partners.Find(id);
            if (partner != null)
            {
                _context.Partners.Remove(partner);
                _context.SaveChanges();
            }
        }

        public List<PartnerType> GetPartnerTypes()
        {
            return _context.PartnerTypes.OrderBy(t => t.Name).ToList();
        }

        public List<Sale> GetPartnerSales(int partnerId)
        {
            return _context.Sales
                .Include(s => s.Product)
                .Where(s => s.PartnerId == partnerId)
                .OrderByDescending(s => s.SaleDate)
                .ToList();
        }

        public bool TestConnection()
        {
            try
            {
                return _context.Database.CanConnect();
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}