using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAIP_11__autorization_
{
    public class DesignerContext : DbContext
    {
        public DesignerContext() : base("DbConnection") { }
        public DbSet<Designer> Designers { get; set; }
    }
}
