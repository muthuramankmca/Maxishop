using MaxiShop.Domain.Contracts;
using MaxiShop.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using MaxiShop.Application.Common;
using MaxiShop.Application.DTO;
using MaxiShop.Application.Services;
using MaxiShop.Application.Services.Interface;
using MaxiShop.Application.DTO.Category;
using MaxiShop.Application.Common;
using MaxiShop.Application.ApplicationConstants;


namespace MaxiShop.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class BrandController : ControllerBase
    {

        private readonly IBrandService _BrandService;

        protected APIResponse _apiResponse;
        public BrandController(IBrandService brandService)
        {
            _BrandService = brandService;
            _apiResponse = new APIResponse();
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> Create([FromBody] CreateBrandDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.AddError(ModelState.ToString());
                    return Ok(_apiResponse);

                }
                var entity = await _BrandService.CreateAsync(dto);
                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.IsSuccess = true;
                _apiResponse.displayMessage = CommonMessage.CreateOperationSuccess;
                _apiResponse.Result = entity;

            }
            catch (Exception)
            {
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.displayMessage = CommonMessage.CreateOperationFailed;
                _apiResponse.AddError(CommonMessage.SystemError);
            }
            return Ok(_apiResponse);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut]
        public async Task<ActionResult<APIResponse>> Update([FromBody] UpdateBrandDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {

                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.displayMessage = CommonMessage.UpdateOperationFailed;
                    _apiResponse.AddError(ModelState.ToString());
                    return Ok(_apiResponse);

                }

                var categories = await _BrandService.GetByIdAsync(dto.Id);
                if (categories == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.displayMessage = CommonMessage.UpdateOperationFailed;
                    return Ok(_apiResponse);

                }
                await _BrandService.UpdateAsync(dto);

                _apiResponse.StatusCode = HttpStatusCode.NoContent;
                _apiResponse.IsSuccess = true;
                _apiResponse.displayMessage = CommonMessage.UpdateOperationSuccess;
            }
            catch (Exception)
            {
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.displayMessage = CommonMessage.UpdateOperationFailed;
                _apiResponse.AddError(CommonMessage.SystemError);
            }



            return Ok(_apiResponse);
        }




        [HttpGet]
        public async Task<ActionResult<APIResponse>> Getdata()
        {
            try
            {
                var categories = await _BrandService.GetAllAsync();
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;
                _apiResponse.Result = categories;
            }
            catch (Exception)
            {
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.AddError(CommonMessage.SystemError);
            }
            return Ok(_apiResponse);

        }

        [HttpGet]
        [Route("ViewByID")]
        public async Task<ActionResult<APIResponse>> GetdataByID(int ID)
        {
            try
            {
                var categories = await _BrandService.GetByIdAsync(ID);
                if (categories == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.displayMessage = CommonMessage.RecordNotFound;

                    return Ok(_apiResponse);
                }

                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;
                _apiResponse.Result = categories;


            }
            catch (Exception ex)
            {
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.AddError(CommonMessage.SystemError);
            }
            return Ok(_apiResponse);
        }




        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<APIResponse>> DeleteByID(int ID)
        {


            try
            {
                if (ID == 0)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.displayMessage = CommonMessage.DeletedOperationFailed;
                }

                var result = await _BrandService.GetByIdAsync(ID);

                if (result == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.displayMessage = CommonMessage.DeletedOperationFailed;
                    _apiResponse.AddError(ModelState.ToString());
                }

                await _BrandService.DeleteAsync(ID);
                _apiResponse.StatusCode = HttpStatusCode.NoContent;
                _apiResponse.IsSuccess = true;
                _apiResponse.displayMessage = CommonMessage.DeletedOperationSuccess;

            }
            catch (Exception)
            {
                _apiResponse.StatusCode = HttpStatusCode.NoContent;
                _apiResponse.displayMessage = CommonMessage.DeletedOperationFailed;
                _apiResponse.AddError(CommonMessage.SystemError);

            }

            return Ok(_apiResponse);
        }
    }

}

