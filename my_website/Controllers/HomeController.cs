using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using my_website.data;
using my_website.Models;

namespace my_website.Controllers;

public class HomeController : Controller
{
    private readonly PersonalInfoRepository _repo;


    public HomeController(PersonalInfoRepository repo)
    {
      
         _repo = repo;
    }

 
    public IActionResult Index()
    {
         var personalInfos = _repo.GetAll();
        return View(personalInfos);
    }



    public IActionResult Privacy()
    {
        return View();
    }

    // [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    // public IActionResult Error()
    // {
    //     return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    // }
}
