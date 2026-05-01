using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NETCORE.DataContext;
using NETCORE.EFModels;

namespace NETCORE.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly NETCORE.DataContext.CoreStudentsContext _context;

        public IndexModel(NETCORE.DataContext.CoreStudentsContext context)
        {
            _context = context;
        }

        public IList<Student> Student { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Student = await _context.Student
                .Include(s => s.Group).ToListAsync();
        }
    }
}
