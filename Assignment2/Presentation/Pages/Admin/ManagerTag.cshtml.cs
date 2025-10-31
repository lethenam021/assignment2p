using DataAccess.Models;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
namespace Presentation.Pages.Admin;

public class ManagerTagModel : PageModel
{
    private readonly ITagRepo _tags;
    private readonly IHubContext<AppHub> _hub;

    public ManagerTagModel(ITagRepo tags, IHubContext<AppHub> hub)
    {
        _tags = tags;
        _hub = hub;
    }

    public void OnGet() { }

    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OnPostAddTag([FromBody] AddTagRequest req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.name))
            return new JsonResult(new { success = false, message = "Name required." });

        var tag = new Tag { TagName = req.name.Trim() };

        await _tags.AddAsync(tag);  
        await _hub.Clients.All.SendAsync("TagAdded", new { id = tag.TagId, name = tag.TagName });
        return new JsonResult(new { success = true, data = new { id = tag.TagId, name = tag.TagName } });
    }

    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OnPostDeleteTag([FromBody] DeleteTagRequest req)
    {
        if (req == null) return new JsonResult(new { success = false });

        var tag = await _tags.GetAsync(req.id);
        if (tag == null) return new JsonResult(new { success = false, message = "Not found." });

        await _tags.DeleteAsync(tag.TagId);

        await _hub.Clients.All.SendAsync("TagDeleted", new { id = tag.TagId, name = tag.TagName });

        return new JsonResult(new { success = true });
    }

    public async Task<IActionResult> OnGetTagList()
    {
        var list = await _tags.AllAsync(); 
        return new JsonResult(list.Select(t => new { id = t.TagId, name = t.TagName ,note=t.Note}));
    }

    public class AddTagRequest { public string name { get; set; } = ""; }
    public class DeleteTagRequest { public int id { get; set; } }
}
