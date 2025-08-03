using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfDemo.DataAcces.Entities;


public class City
{
   
    public int Id { get; set; }
  
    public string Name { get; set; }
}
