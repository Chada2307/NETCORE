using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NETCORE.DataContext;
using NETCORE.EFModels;

namespace NETCORE.Pages.Groups
{
    public class DetailsModel : PageModel
    {
        private readonly NETCORE.DataContext.CoreStudentsContext _context;

        public DetailsModel(NETCORE.DataContext.CoreStudentsContext context)
        {
            _context = context;
        }

        public Group Group { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var group = await _context.Group.FirstOrDefaultAsync(m => m.GroupId == id);

            if (group is not null)
            {
                Group = group;

                return Page();
            }

            return NotFound();
        }
    }
}
