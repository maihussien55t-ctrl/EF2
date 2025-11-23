using EF2.Data;

namespace EF2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            var egyptAir = new Airline
            {
                Name = "EgyptAir",
                ContactPerson = "Ahmed Ali",
                Phones = "0123456789, 0113654789",
                Address = "Cairo"
            };

            context.Airlines.Add(egyptAir);
            context.SaveChanges();

            var aircraft = new AirCraft
            {
                Model = "Model01",
                Capacity = 180,
                AirlineId = egyptAir.Id   // ربط الطيارة بشركة الطيران
            };

            context.Aircrafts.Add(aircraft);
            context.SaveChanges();

            var trans = new Transaction
            {
                Description = "Tickets",
                Amount = 50000,
                Date = DateTime.Now,
                AirlineId = egyptAir.Id
            };

            context.Transactions.Add(trans);
            context.SaveChanges();
            var employees = context.Employees
    .Where(e => e.AirlineId == egyptAir.Id)
    .ToList();

            var allTrans = context.Transactions
    .Where(t => t.AirlineId == egyptAir.Id)
    .Select(t => new
    {
        t.Id,
        t.Description,
        t.Amount
    }).ToList();
            var countEmployees = context.Employees
    .GroupBy(e => e.AirlineId)
    .Select(g => new
    {
        AirlineId = g.Key,
        Count = g.Count()
    }).ToList();
            var mdl = context.Aircrafts.FirstOrDefault(a => a.Model == "Model01");

            if (mdl != null)
            {
                mdl.Capacity = 200;
                context.SaveChanges();

            }
            var oldTrans = context.Transactions
    .Where(t => t.Date.Year < 2020)
    .ToList();

            context.Transactions.RemoveRange(oldTrans);
            context.SaveChanges();






        }
    }
}
