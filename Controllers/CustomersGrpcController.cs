using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using GrpcCustomersService;
using Microsoft.AspNetCore.Mvc;
using Turansche_Lorena_Lab2.Models;

namespace Turansche_Lorena_Lab2.Controllers
{
    public class CustomersGrpcController : Controller
    {
        private readonly GrpcChannel channel;
        public CustomersGrpcController()
        {
            
            channel = GrpcChannel.ForAddress("https://localhost:7071");
        }

        [HttpGet]
        public IActionResult Index()
        {
            var client = new GrpcCustomersService.CustomerService.CustomerServiceClient(channel);
          
            var response = client.GetAll(new GrpcCustomersService.Empty());
            return View(response);
        }

        public IActionResult Create()
        {
            return View();
        }

        
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var client = new GrpcCustomersService.CustomerService.CustomerServiceClient(channel);

           
            GrpcCustomersService.Customer customer = client.Get(new GrpcCustomersService.CustomerId() { Id = (int)id });

            if (customer == null) return NotFound();

            return View(customer);
        }

        [HttpPost]
        public IActionResult Create(Turansche_Lorena_Lab2.Models.Customer customer)
        {
            if (ModelState.IsValid)
            {
                var client = new GrpcCustomersService.CustomerService.CustomerServiceClient(channel);

                var grpcCustomer = new GrpcCustomersService.Customer
                {
                    CustomerId = customer.CustomerID,
                    Name = customer.Name,
                    Adress = customer.Adress,
                    Birthdate = customer.BirthDate.ToString("yyyy-MM-dd")
                };

                client.Insert(grpcCustomer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

    
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var client = new GrpcCustomersService.CustomerService.CustomerServiceClient(channel);

           
            GrpcCustomersService.Empty response = client.Delete(new GrpcCustomersService.CustomerId()
            {
                Id = id
            });

            return RedirectToAction(nameof(Index));
        }
       
        public IActionResult Edit(int? id)
        {
             if (id == null) return NotFound();

   var client = new GrpcCustomersService.CustomerService.CustomerServiceClient(channel); 
    
  
             var customer = client.Get(new GrpcCustomersService.CustomerId { Id = (int)id }); 
    
   if (customer == null) return NotFound(); 

    return View(customer);
}

       
      
        [HttpPost]
        public IActionResult Edit(int id, GrpcCustomersService.Customer customer)
        {
           
            if (id != customer.CustomerId) return NotFound();

             if (ModelState.IsValid) 
    {
                 var client = new GrpcCustomersService.CustomerService.CustomerServiceClient(channel); 
        
       
                client.Update(customer); 
        
         return RedirectToAction(nameof(Index)); 
    }
           return View(customer); 
}
    }
}