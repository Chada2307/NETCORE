using NETCORE.DataContext;
using NETCORE.EFModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CoreEFTest.Pages
{
    public class IndexModel : PageModel
    {
        private readonly CoreStudentsContext _context;

        public IndexModel(CoreStudentsContext context)
        {
            _context = context;
        }

        public IList<Student>
        Students
        { get; set; }

        public async Task OnGetAsync()
        {
            Students = await _context.Student
            .Include(s => s.Group)
            .ToListAsync();
        }
    }
}