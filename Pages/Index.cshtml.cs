using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ToDoListRazorDZ.Data;
using ToDoListRazorDZ.Models;

namespace ToDoListRazorDZ.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationContext _context;

        public IndexModel(ApplicationContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ToDoTask NewTask { get; set; }

        [BindProperty]
        public string Update { get; set; }


        public IList<ToDoTask> Tasks { get; set; }

        public async Task OnGetAsync()
        {
            Tasks = await _context.Tasks.ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                _context.Tasks.Add(NewTask);
                await _context.SaveChangesAsync();
                return RedirectToPage();
            }
            await OnGetAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostToggleCompletionAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(int taskId)
        {
            var taskToUpdate = await _context.Tasks.FindAsync(taskId);

            if (taskToUpdate != null)
            {
                taskToUpdate.Description = Update;
            }

            await _context.SaveChangesAsync();

            return RedirectToPage();

        }
    }
}
