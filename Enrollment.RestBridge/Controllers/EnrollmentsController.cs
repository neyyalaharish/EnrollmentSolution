using System.ServiceModel;
using System.Web.Http;
using Enrollment.Contracts;

namespace Enrollment.RestBridge.Controllers
{
    [RoutePrefix("api/enrollments")]
    public class EnrollmentsController : ApiController
    {
        // Simple REST facade that calls the SOAP service
        [HttpPost, Route("")]
        public IHttpActionResult Post(EnrollmentRequest req)
        {
            var client = new ChannelFactory<IEnrollmentService>(new BasicHttpBinding(), new EndpointAddress("http://localhost:5000/EnrollmentService.svc"));
            var svc = client.CreateChannel();
            var resp = svc.AddEnrollment(req);
            return Ok(resp);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var client = new ChannelFactory<IEnrollmentService>(new BasicHttpBinding(), new EndpointAddress("http://localhost:5000/EnrollmentService.svc"));
            var svc = client.CreateChannel();
            var resp = svc.GetEnrollment(id);
            return Ok(resp);
        }
    }
}
