using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.ApplicationConstants
{
    public class ApplicationConstant
    {
    }
    public class CommonMessage
    {
        public const string CreateOperationSuccess = "Record Created Successfully!";
        public const string UpdateOperationSuccess = "Record Updated Successfully!";
        public const string DeletedOperationSuccess = "Record Deleted Successfully!";

        public const string CreateOperationFailed = "Create Operation Failed!";
        public const string UpdateOperationFailed = "Update Operation Failed!";
        public const string DeletedOperationFailed = "Delete Operation Failed!";

        public const string RecordNotFound = "Record Not Found";
        public const string SystemError= "Somthing went wrong";
    }
}
