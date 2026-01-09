using emsignerGatewayNetcore.model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace emsignerGatewayNetcore.controller
{
    public class emsignerController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostEnvironment;

        // Constructor with dependency injection
        public emsignerController(IConfiguration configuration, IWebHostEnvironment hostEnvironment)
        {
            _configuration = configuration;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult emSignerRequest()
        {
            #region Resources
            emSignerRequest emSignerRequest = new emSignerRequest();

            // ✅ FIXED: Use relative path from configuration
            string requestTemplatePath = Path.Combine(
                _hostEnvironment.ContentRootPath,
                _configuration["eMudhra:RequestTemplatePath"]
            );
            string jsonRequest = System.IO.File.ReadAllText(requestTemplatePath);

            Rootobject myObject = JsonConvert.DeserializeObject<Rootobject>(jsonRequest);

            // Update AuthToken and callback URLs from configuration
            myObject.AuthToken = _configuration["eMudhra:AuthToken"];
            myObject.SUrl = _configuration["eMudhra:CallbackBaseUrl"] + _configuration["eMudhra:SuccessUrl"];
            myObject.FUrl = _configuration["eMudhra:CallbackBaseUrl"] + _configuration["eMudhra:FailureUrl"];
            myObject.CUrl = _configuration["eMudhra:CallbackBaseUrl"] + _configuration["eMudhra:CancelUrl"];

            // Generate unique reference number
            myObject.ReferenceNumber = DateTime.Now.ToString("yyyyMMddHHmmssffffff");

            jsonRequest = JsonConvert.SerializeObject(myObject);

            // ✅ FIXED: Use relative certificate path from configuration
            string certificatePath = Path.Combine(
                _hostEnvironment.ContentRootPath,
                _configuration["eMudhra:CertificatePath"]
            );

            // Generate and store session key
            byte[] sessionKey = certificateEncryption.GetNewSessionKey();
            HttpContext.Session.SetString("SessionKey", Convert.ToBase64String(sessionKey));

            // Encrypt session key with public certificate
            string base64PublicKeyEncryption = certificateEncryption.EncryptWithPublicKey(sessionKey, certificatePath);
            emSignerRequest.Parameter1 = base64PublicKeyEncryption;

            // Encrypt JSON data with session key
            string base64InputData = Convert.ToBase64String(
                certificateEncryption.EncryptDataAES(
                    certificateEncryption.ConvertStringToByteArray(jsonRequest),
                    sessionKey
                )
            );
            emSignerRequest.Parameter2 = base64InputData;

            // Generate and encrypt hash
            string base64SignedHash = Convert.ToBase64String(certificateEncryption.Generatehash256(jsonRequest));
            string signedHash = Convert.ToBase64String(
                certificateEncryption.EncryptDataAES(
                    Convert.FromBase64String(base64SignedHash),
                    sessionKey
                )
            );
            emSignerRequest.Parameter3 = signedHash;

            // ✅ FIXED: Pass gateway URL from configuration to view
            ViewBag.GatewayUrl = _configuration["eMudhra:GatewayUrl"];

            #endregion
            return View(emSignerRequest);
        }

        public IActionResult emSignerResponse(IFormFile file)
        {
            emSignerResponse response = null;
            response = new emSignerResponse();
            try
            {
                HttpContext.Session.SetString("pdfBase64", "");
                HttpContext.Session.SetString("refNumber", "");

                string returnValue = Request.Form["Returnvalue"];
                string referenceNumber = Request.Form["Referencenumber"];
                string txnNumber = Request.Form["Transactionnumber"];
                string errorMessage = Request.Form["ErrorMessage"];
                string status = Request.Form["ReturnStatus"];
                string fileType = Request.Form["FileType"];
                string sessionKey = HttpContext.Session.GetString("SessionKey");

                if (status == "Success")
                {
                    #region Decrypt the Hash Response
                    IBufferedCipher cipher = CipherUtilities.GetCipher("AES/CBC/PKCS7");
                    cipher.Init(false, new KeyParameter(Convert.FromBase64String(sessionKey)));
                    byte[] decResponse = cipher.DoFinal(Convert.FromBase64String(returnValue));
                    string base64Response = Convert.ToBase64String(decResponse);
                    #endregion Decrypt the Hash Responses

                    HttpContext.Session.SetString("pdfBase64", base64Response);
                    HttpContext.Session.SetString("refNumber", referenceNumber);
                    response.Status = Status.Success;
                }
                else
                {
                    response.Status = Status.Failed;
                    response.ErrorMessage = errorMessage;
                }
            }
            catch (Exception ex)
            {
                response.Status = Status.Failed;
                response.ErrorMessage = ex.Message;
            }
            return View(response);
        }

        public ActionResult DownloadPDF()
        {
            string pdfBase64 = HttpContext.Session.GetString("pdfBase64");
            string refNumber = HttpContext.Session.GetString("refNumber");

            if (!string.IsNullOrEmpty(pdfBase64))
            {
                byte[] pdfBytes = Convert.FromBase64String(pdfBase64);
                Response.Headers.Add("Content-Disposition", "attachment; filename=" + refNumber + ".pdf");
                return File(pdfBytes, "application/pdf");
            }
            else
            {
                Response.Headers.Add("Content-Disposition", "inline; filename=empty_" + refNumber + ".pdf");
                return File("", "application/pdf");
            }
        }
    }
}
