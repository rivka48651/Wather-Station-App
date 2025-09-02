using Microsoft.AspNetCore.Mvc;
using Bl;
using Bl.Serves;
using Bl.Api;
using Bl.Models;

namespace Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MetorologServiceController : ControllerBase
    {
        IBl bl = new BlManager();

        //טעינת נתונים
        [HttpGet]
        [Route("AddStationToDictionery")]//הוספת התחנות למילון
        public void AddState()
        {
           bl.measure.addToDictionery();
        }

        //טעינה ויצוא
        [HttpGet]
        [Route("AddMeasToStation")]//הוספת המדידה לכל  תחנה
        public void AddMeasToState()
        {
            bl.state.AddMeasToStation();
        }






        //שליפת התחנות עם המדידות 
        [HttpGet]
        [Route("ViewStationsWithMeas")]
        public List<BStation> ViewListBStation()
        {
            bl.measure.addToDictionery();
            bl.state.AddMeasToStation();
            List<BStation> lst4 = bl.state.ViewListBStation();
            if (lst4 != null)
            {
                return lst4;
            }
            throw new Exception("sorry mistake");
        }


        //הוספת סיכום לטבלת סיכומים
        [HttpPost]
        [Route("AddSummeryToTable")]//
        public void AddSummeryToTable(string numOfState)
        {
            bl.measure.addToDictionery();
            bl.state.AddMeasToStation();
            if (numOfState == null)
                throw new Exception("cannot add summery for null station");
            else
            {
                bl.summery.CreateBSummery(numOfState);
            }
        }

       
    }
}
