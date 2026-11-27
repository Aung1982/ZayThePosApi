using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExMPosApi.Models
{
    //[BindProperties]
    public class GetRequest
    {
        public string rkey { get; set; }
                    public string qury { get; set; }
 }
}
