using AutoMapper;
using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace HRMS.Controllers
{

    public class PermissionController : BaseApiController
    {
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Permission> _RepoPermission;
        public PermissionController(Repository.IUnitOfWork<HRMSContext> unitofwork, Repository.IGenericRepository<DAL.Permission> RepoPermission)
        {
            _UnitOfWork = unitofwork;
            _RepoPermission = RepoPermission;
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Permission>>> GetALL()
        {
            var countrie = await _RepoPermission.All.Include(a=>a.AddedByNavigation).Include(a=>a.ToEmployee).Include(a=>a.MenuItems).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperPermission();
            var employeeDTO = mapper.Map<IList<DTO.Permission>>(countrie);
            return Ok(employeeDTO);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Permission>> GetPermissionById(int Id)
        {
            var countrie = await _RepoPermission.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).Include(a => a.MenuItems).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperPermission();
            var CountriesToReturn = mapper.Map<DTO.Permission>(countrie);
            return Ok(CountriesToReturn);
        }
        //[HttpGet("{id}")]
        //public async Task<ActionResult<IList<DTO.Permission>>> GetByEmployeeId(int id)
        //{
        //    var _Perm = await _RepoPermission.All.Include(a => a.AddedByNavigation).Include(a => a.MenuItems).Where(a => a.ToEmployeeId == id).ToListAsync();
        //    var mapper = MapperConfig.InitializeAutomapperPermission();
        //    var permissionToReturn = mapper.Map<DTO.Permission>(_Perm);
        //    return Ok(permissionToReturn);
        //}
        [HttpPost]
        public async Task<ActionResult<DTO.Permission>> Insert(DTO.Permission permissiondto)
        {
            var permission = new DAL.Permission
            {
                CanDelete = permissiondto.CanDelete,
                CanEdit = permissiondto.CanEdit,
                CanInsert = permissiondto.CanInsert,
                CanView = permissiondto.CanView,
                ToEmployeeId = permissiondto.ToEmployeeId,
                MenuItemsId = permissiondto.MenuItemsId,
                CreationDate = DateTime.Now,
                AddedBy = permissiondto.AddedBy,

            };
 

            _RepoPermission.Add(permission);

            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperPermission();
                var permissionToReturn = mapper.Map<DTO.Permission>(permission);
                return Ok(permissionToReturn);
            }
            return BadRequest("can not add permission");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Permission>> Update(int id, DTO.Permission permissiondto)
        {
            var permission = await _RepoPermission.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (permission == null)
            {

                return NotFound();
            }
            permission.CanDelete = permissiondto.CanDelete;
            permission.CanEdit = permissiondto.CanEdit;
            permission.CanInsert = permissiondto.CanInsert;
            permission.CanView = permissiondto.CanView;
            permission.ToEmployeeId = permissiondto.ToEmployeeId;
            permission.MenuItemsId = permissiondto.MenuItemsId;
            _RepoPermission.Update(permission);
            _UnitOfWork.Save();
            var mapper = MapperConfig.InitializeAutomapperPermission();
            var permissionToReturn = mapper.Map<DTO.Permission>(permission);
            return Ok(permissionToReturn);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Permission>>> Delete(int id)
        {
            var permission = await _RepoPermission.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (permission == null)
            {

                return NotFound();
            }
            _RepoPermission.Remove(permission);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
    }
}
