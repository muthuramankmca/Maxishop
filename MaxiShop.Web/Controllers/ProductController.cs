using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MaxiShop.Application.DTO.Category;
using MaxiShop.Application.Services;
using MaxiShop.Application.Common;
using MaxiShop.Application.Services.Interface;
using MaxiShop.Domain.Contracts;
using MaxiShop.Domain.Models;
using MaxiShop.Infrastructure.DbContexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using MaxiShop.Application.ApplicationConstants;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Runtime.InteropServices;
namespace MaxiShop.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly IProductService _productService;
        protected APIResponse _apiResponse;

        public ProductController(IProductService productService)
        {
            _productService = productService;
            _apiResponse = new APIResponse();
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]

        public async Task<ActionResult<APIResponse>> Create([FromBody] CreateProductDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.AddError(ModelState.ToString());
                    return Ok(_apiResponse);
                }
                var entity = await _productService.CreateAsync(dto);
                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.IsSuccess = true;
                _apiResponse.displayMessage = CommonMessage.CreateOperationSuccess;
                _apiResponse.Result = entity;
            }
            catch (Exception ex)
            {
                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.displayMessage = CommonMessage.CreateOperationFailed;
                _apiResponse.AddError(CommonMessage.SystemError);

            }
            return Ok(_apiResponse);
        }
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut]

        public async Task<ActionResult<APIResponse>> Update([FromBody] UpdateProductDto dto)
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
                var productd = await _productService.GetByIdAsync(dto.Id);
                if (productd == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.IsSuccess = false;
                    return Ok(_apiResponse);
                }
                await _productService.UpdateAsync(dto);
                _apiResponse.StatusCode = HttpStatusCode.NoContent;
                _apiResponse.IsSuccess = true;
                _apiResponse.displayMessage = CommonMessage.UpdateOperationSuccess;
            }
            catch (Exception ex)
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
                var products = await _productService.GetAllAsync();
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;
                _apiResponse.Result = products;


            }
            catch (Exception ex)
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
                var products = await _productService.GetByIdAsync(ID);
                if (products == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.displayMessage = CommonMessage.RecordNotFound;
                    return Ok(_apiResponse);
                }
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;
                _apiResponse.Result = products;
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

                var result = await _productService.GetByIdAsync(ID);

                if (result == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.displayMessage = CommonMessage.DeletedOperationFailed;
                    _apiResponse.AddError(ModelState.ToString());
                }

                await _productService.DeleteAsync(ID);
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
