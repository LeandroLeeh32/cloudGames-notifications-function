using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace CloudGames_Notifications_Function.Functions
{
    public class BootstrapFunction
    {
        [Function("BootstrapFunction")]
        public HttpResponseData Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);

            response.WriteString("CloudGames Notifications Function Running");

            return response;
        }
    }
}
