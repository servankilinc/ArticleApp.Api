using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.OperationClaim;
using Core.RequestResponseDto.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IOperationClaimService _operationClaimService;
        private readonly IMapper _mapper;

        public RoleController(IOperationClaimService operationClaimService, IMapper mapper)
        {
            _operationClaimService = operationClaimService;
            _mapper = mapper;
        }



        [HttpGet("getUsersByAuthority")]
        public IActionResult GetUsersByAuthority(int id)
        {
            var result_claim = _operationClaimService.GetUsersByAuthority(id);

            if (!result_claim.Success)
            {
                return BadRequest(result_claim.Message);
            }

            return Ok(_mapper.Map<UserResponseIntro>(result_claim.Data));
        }


         
        [HttpGet("getCalimsByUser")]
        public IActionResult GetCalimsByUser(int userId)
        {
            var result_claims = _operationClaimService.GetCalimsByUser(userId);

            if (!result_claims.Success)
            {
                return BadRequest(result_claims.Message);
            }

            return Ok(result_claims);
        }


        [HttpPost("addAuthorityToUser")]
        public IActionResult AddAuthorityToUser(UserRequestForCalim userRequestForCalim)
        {
            var result_adding = _operationClaimService.AddAuthorityToUser(userRequestForCalim);

            if (!result_adding.Success)
            {
                return BadRequest(result_adding.Message);
            }

            return Ok(result_adding.Message);
        }


        [HttpPost("deleteAuthorityToUser")]
        public IActionResult Update(UserRequestForCalim userRequestForCalim)
        {
            var result_deleting = _operationClaimService.DeleteAuthorityToUser(userRequestForCalim);

            if (!result_deleting.Success)
            {
                return BadRequest(result_deleting.Message);
            }

            return Ok(result_deleting.Message);
        } 




        [HttpGet("getAll")]
        public IActionResult Index()
        {
            var result_claims = _operationClaimService.GetAll();

            if (!result_claims.Success)
            {
                return BadRequest(result_claims.Message);
            }

            return Ok( _mapper.Map<List<ClaimResponse>>(result_claims.Data) );
        }


        [HttpGet("get")]
        public IActionResult GetById(int id)
        {
            var result_claim = _operationClaimService.GetById(id);

            if (!result_claim.Success)
            {
                return BadRequest(result_claim.Message);
            }

            return Ok(_mapper.Map<ClaimResponse>(result_claim.Data));
        }
        
        



        [HttpPost("add")]
        public IActionResult Add(ClaimRequest claimRequest)
        {
            var result_addClaim = _operationClaimService.Add(_mapper.Map<OperationClaim>(claimRequest) );

            if (!result_addClaim.Success)
            {
                return BadRequest(result_addClaim.Message);
            }

            return Ok(result_addClaim);
        }


        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var result_deleteClaim = _operationClaimService.Delete(id);

            if (!result_deleteClaim.Success)
            {
                return BadRequest(result_deleteClaim.Message);
            }

            return Ok(result_deleteClaim);
        }

        [HttpPut("update")]
        public IActionResult Update(ClaimRequestUpdate claimRequestUpdate)
        {
            var result_updateClaim = _operationClaimService.Update(_mapper.Map<OperationClaim>(claimRequestUpdate));

            if (!result_updateClaim.Success)
            {
                return BadRequest(result_updateClaim.Message);
            }

            return Ok(result_updateClaim);
        }

    }
}
