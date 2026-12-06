using AutoMapper;
using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using DTO;

namespace HRMS.Controllers
{

    public class MenuItemController : BaseApiController
    {
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.MenuItem> _RepoMenuItem;
        public MenuItemController(Repository.IUnitOfWork<HRMSContext> unitofwork, Repository.IGenericRepository<DAL.MenuItem> RepoMenuItem)
        {
            _UnitOfWork = unitofwork;
            _RepoMenuItem = RepoMenuItem;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.MenuItem>> GetById(int Id)
        {
            var countrie = await _RepoMenuItem.All.Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperMenuItem();
            var CountriesToReturn = mapper.Map<DTO.MenuItem>(countrie);
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.MenuItem>>> GetALL()
        {
            var countrie = await _RepoMenuItem.All.ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperMenuItem();
            var employeeDTO = mapper.Map<IList<DTO.MenuItem>>(countrie);
            return Ok(employeeDTO);
        }
        [HttpPost]
        public async Task<ActionResult<DTO.MenuItem>> Insert(DTO.MenuItem MenuItemdto)
        {
            var MenuItem = new DAL.MenuItem
            {
                NavigateUrl= MenuItemdto.NavigateURL,
                Title= MenuItemdto.Title,
            };

          

            _RepoMenuItem.Add(MenuItem);

            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperMenuItem();
                var MenuItemToReturn = mapper.Map<DTO.MenuItem>(MenuItem);
                return Ok(MenuItemToReturn);
            }
            return BadRequest("can not add MenuItem");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.MenuItem>> Update(int id, DTO.MenuItem MenuItemdto)
        {
            var MenuItem = await _RepoMenuItem.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (MenuItem == null)
            {

                return NotFound();
            }
            MenuItem. NavigateUrl = MenuItemdto.NavigateURL;
            MenuItem.Title = MenuItemdto.Title;
            _RepoMenuItem.Update(MenuItem);
            _UnitOfWork.Save();
            var mapper = MapperConfig.InitializeAutomapperMenuItem();
            var MenuItemToReturn = mapper.Map<DTO.MenuItem>(MenuItem);
            return Ok(MenuItemToReturn);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.MenuItem>>> Delete(int id)
        {
            var MenuItem = await _RepoMenuItem.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (MenuItem == null)
            {

                return NotFound();
            }
            _RepoMenuItem.Remove(MenuItem);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
    }
}
