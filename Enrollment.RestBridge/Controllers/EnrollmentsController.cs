using System.Collections.Generic;
using System.ServiceModel;
using System.Web.Http;
using Enrollment.Contracts;

namespace Enrollment.RestBridge.Controllers
{
    [RoutePrefix("api/enrollments")]
    public class EnrollmentsController : ApiController
    {
        private IEnrollmentService GetService()
        {
            var factory = new ChannelFactory<IEnrollmentService>(
                new BasicHttpBinding(),
                new EndpointAddress("http://localhost:5000/EnrollmentService.svc"));
            return factory.CreateChannel();
        }

        [HttpPost, Route("")]
        public IHttpActionResult Post(EnrollmentRequest req)
        {
            var svc = GetService();
            var resp = svc.AddEnrollment(req);
            return Ok(resp);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var svc = GetService();
            var resp = svc.GetEnrollment(id);
            return Ok(resp);
        }

        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            var svc = GetService();
            var list = svc.GetAllEnrollments();
            return Ok(list);
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Put(int id, EnrollmentRequest req)
        {
            var svc = GetService();
            var resp = svc.UpdateEnrollment(id, req);
            return Ok(resp);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var svc = GetService();
            var resp = svc.DeleteEnrollment(id);
            return Ok(resp);
        }
    }
}