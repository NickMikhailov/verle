using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Verle.Data.Models;

public class Product
{
    [Key]
    public long Id { get; set; }
}
