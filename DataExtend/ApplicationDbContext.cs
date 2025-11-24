using WebRest.Code;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;


namespace WebRestBlazor.Data
{
    public partial class ApplicationDbContext
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
           // Debugger.Launch();
            base.OnModelCreating(builder);
            builder.ToUpperCaseTables();
            builder.ToUpperCaseColumns();
            builder.ToUpperCaseForeignKeys();
            builder.ToUpperCaseIndexes();
        }
    }
}