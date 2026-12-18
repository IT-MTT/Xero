using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using XeroAPI.Model;


namespace XeroAPI.Controllers
{



    [Route("api/[controller]")]
    [ApiController]
    public class XeroController : ControllerBase
    {

        string YOURCLIENTID = "";
        string YOURCLIENTSECRET = "";
        string WEBHOOKSIGNINGKEY = "";


        private readonly ISharedStateService _stateService;

        public XeroController(ISharedStateService stateService)
        {
            _stateService = stateService;
        }



        [HttpPost]
        [Route("contacts")]
        public async Task<IActionResult> contacts()
        {

            try
            {
                using var client = new HttpClient();

                var result=GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                // Send GET request
                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/contacts?summaryOnly=True");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"contacts request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("uploadattachment")]
        public async Task<IActionResult> uploadattachment(string ContactID)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var result = GetTokensFromCookie(this.HttpContext);
                    if (result.AccessToken == null)
                    {
                        return new JsonResult("Token is not valid request is not able to proceed");
                    }
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                    client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                    string binaryPath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\bin\\Debug\\net10.0\\", "").Replace("\\bin\\Release\\net10.0\\", "") + "\\Images\\download.jfif";
                    byte[] rawImageContent = System.IO.File.ReadAllBytes(binaryPath);

                    // Wrap the raw bytes
                    var byteContent = new ByteArrayContent(rawImageContent);

                    // Set the Content-Type header to image/jfif
                    // Set the Content-Length header to byte array rawImageContent length
                    byteContent.Headers.ContentType = new MediaTypeHeaderValue("image/jfif");
                    byteContent.Headers.ContentLength = rawImageContent.Length;
                    // Send the POST request
                    var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Contacts/" + ContactID + "/Attachments/Image002932.png", byteContent);
                    return Ok(response.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("retrievinghistory")]
        public async Task<IActionResult> retrievinghistory()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                // Send GET request
                Guid myGuid = Guid.NewGuid();
                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Contacts/" + myGuid + "/History");
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"contacts history request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();

                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPut]
        [Route("AddNotes")]
        public async Task<IActionResult> AddNotes()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                HistoryRecord objHistoryRecord = new HistoryRecord();
                objHistoryRecord.Details = "Note added by your favourite app!";
                var objNotesRequest = new NotesRequest
                {
                    HistoryRecords = new List<HistoryRecord>()
                };
                objNotesRequest.HistoryRecords.Add(objHistoryRecord);
                Guid myGuid = Guid.NewGuid();
                var requestBody = new StringContent(
                    JsonConvert.SerializeObject(objNotesRequest),
                    Encoding.UTF8,
                    "application/json"
                );
                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/Contacts/" + myGuid + "/History", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"contacts History request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();

                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpGet]
        [Route("SingleInvoice")]
        public async Task<IActionResult> SingleInvoice(string Identifier)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices/" + Identifier);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Single Invoice request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                InvoiceResponse obj = JsonConvert.DeserializeObject<InvoiceResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("Invoices")]
        public async Task<IActionResult> Invoices()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices?page=1&pageSize=250");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                InvoiceResponse obj = JsonConvert.DeserializeObject<InvoiceResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("InvoicesByTypeandStatus")]
        public async Task<IActionResult> Invoices(string Type, string Status)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices?where=Type==\"" + Type + "\" AND Status==\"" + Status + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices by Type and status request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("InvoicesByInvoiceIds")]
        public async Task<IActionResult> InvoicesByInvoiceIds(string InvoiceIdsCommaSeparated)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices?IDs=" + InvoiceIdsCommaSeparated);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices by Invoice Ids request  failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("InvoicesByStatuses")]
        public async Task<IActionResult> InvoicesByStatuses(string StatusesCommaSeparated)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices?Statuses=" + StatusesCommaSeparated);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices by Invoice Statuses request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpGet]
        [Route("InvoicesByInvoiceNumbers")]
        public async Task<IActionResult> InvoicesByInvoiceNumbers(string InvoiceNumbersCommaSeparated)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices?InvoiceNumbers=" + InvoiceNumbersCommaSeparated);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices by Invoice Numbers request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }


        [HttpGet]
        [Route("InvoicesByContactIDs")]
        public async Task<IActionResult> InvoicesByContactIDs(string ContactIDsCommaSeparated)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices?ContactIDs=" + ContactIDsCommaSeparated);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices by Contact IDs request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("InvoicesByContactIDsStatuses")]
        public async Task<IActionResult> InvoicesByContactIDsStatuses(string ContactIDsCommaSeparated, string StatusesCommaSeparated)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/invoices?Statuses=" + StatusesCommaSeparated + "&ContactIDs=" + ContactIDsCommaSeparated);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices by Contact IDs Statuses request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpGet]
        [Route("InvoicesSummaryOnly")]
        public async Task<IActionResult> InvoicesSummaryOnly()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/invoices?summaryOnly=True");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices by Contact IDs Statuses request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("InvoicesByPageNumber")]
        public async Task<IActionResult> InvoicesByPageNumber(int PageNumber)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices?page=" + PageNumber);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoices by Page Number request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                InvoiceResponse obj = JsonConvert.DeserializeObject<InvoiceResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("OnlineInvoiceUrl")]
        public async Task<IActionResult> OnlineInvoiceUrl(string InvoiceID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices/" + InvoiceID + "/OnlineInvoice");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Online Invoice Url request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                OnlineInvoiceResponse obj = JsonConvert.DeserializeObject<OnlineInvoiceResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("CreateInvoice")]
        public async Task<IActionResult> CreateInvoice()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId().ToString());

                PostInvoiceRequest objPostInvoiceRequest = new PostInvoiceRequest();
                //example for test purpose can uncomment
                //objPostInvoiceRequest.Type = "ACCREC";
                //objPostInvoiceRequest.Contact = new Contact();
                //objPostInvoiceRequest.Contact.ContactID = "eaa28f49-6028-4b6e-bb12-d8f6278073fc";
                //objPostInvoiceRequest.DueDate = DateTime.UtcNow.AddDays(10);
                //objPostInvoiceRequest.LineItems = new List<LineItem>();
                //LineItem objLineItem = new LineItem();
                //objLineItem.Quantity = "4";
                //objLineItem.Description = "Services as agreed";
                //objLineItem.UnitAmount = "100.00";
                //objLineItem.AccountCode = "200";
                //objPostInvoiceRequest.LineItems.Add(objLineItem);
                //objPostInvoiceRequest.Status = "AUTHORISED";
                




                


                var requestBody = new StringContent(
                    JsonConvert.SerializeObject(objPostInvoiceRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Invoices", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Create Invoice request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("CreateInvoicesWithFullDetail")]
        public async Task<IActionResult> CreateInvoicesWithFullDetail()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                PostInvoicesRequest objPostInvoiceRequest = new PostInvoicesRequest();

                var requestBody = new StringContent(
                    JsonConvert.SerializeObject(objPostInvoiceRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Invoices", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Create Invoices With Full Detail request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("CreateInvoicesWithFullDetailSummarizeErrors")]
        public async Task<IActionResult> CreateInvoicesWithFullDetailSummarizeErrors()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                PostInvoicesRequest objPostInvoiceRequest = new PostInvoicesRequest();

                var requestBody = new StringContent(
                    JsonConvert.SerializeObject(objPostInvoiceRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Invoices?SummarizeErrors=false", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Create Invoices With Full Detail request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                InvoicesResponse invoicesresponse = JsonConvert.DeserializeObject<InvoicesResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("uploadattachmentinvoice")]
        public async Task<IActionResult> uploadattachmentinvoice(string InvoiceID)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var result = GetTokensFromCookie(this.HttpContext);
                    if (result.AccessToken == null)
                    {
                        return new JsonResult("Token is not valid request is not able to proceed");
                    }
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                    client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());
                    string binaryPath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\bin\\Debug\\net10.0\\", "").Replace("\\bin\\Release\\net10.0\\", "") + "\\Images\\download.jfif";
                    byte[] rawImageContent = System.IO.File.ReadAllBytes(binaryPath);

                    // Wrap the raw bytes
                    var byteContent = new ByteArrayContent(rawImageContent);

                    // Set the Content-Type header to image/jfif
                    // Set the Content-Length header to byte array rawImageContent length
                    byteContent.Headers.ContentType = new MediaTypeHeaderValue("image/jfif");
                    byteContent.Headers.ContentLength = rawImageContent.Length;
                    // Send the POST request
                    var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Invoices/" + InvoiceID + "/Attachments/Image002932.png", byteContent);
                    return Ok(response.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }


        [HttpPost]
        [Route("DeleteADraftInvoice")]
        public async Task<IActionResult> DeleteADraftInvoice(string InvoiceNumber)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                StatusInvoiceRequest objStatusInvoiceRequest = new StatusInvoiceRequest();

                var requestBody = new StringContent(
                    JsonConvert.SerializeObject(objStatusInvoiceRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Invoices/" + InvoiceNumber, requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Delete draft invoice request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("VoidingAnApprovedInvoice")]
        public async Task<IActionResult> VoidingAnApprovedInvoice(string InvoiceNumber)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                StatusInvoiceRequest objStatusInvoiceRequest = new StatusInvoiceRequest();

                var requestBody = new StringContent(
                    JsonConvert.SerializeObject(objStatusInvoiceRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Invoices/" + InvoiceNumber, requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"voiding approved invoice request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("UpdatingInvoiceAsSent")]
        public async Task<IActionResult> UpdatingInvoiceAsSent(string InvoiceID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                UpdateInvoiceAsSentRequest objUpdateInvoiceAsSentRequest = new UpdateInvoiceAsSentRequest();

                var requestBody = new StringContent(
                    JsonConvert.SerializeObject(objUpdateInvoiceAsSentRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Invoices/" + InvoiceID, requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"updating invoice as sent request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("SendingEmail")]
        public async Task<IActionResult> SendingEmail(string InvoiceID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var requestBody = new StringContent(
                    "{}",
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Invoices/" + InvoiceID + "/Email", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Sending Email request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }


        [HttpGet]
        [Route("InvoiceHistory")]
        public async Task<IActionResult> GetInvoiceHistory(string InvoiceID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());



                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Invoices/" + InvoiceID + "/History");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Invoice's History request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPut]
        [Route("InvoiceNote")]
        public async Task<IActionResult> InvoiceNote(string InvoiceID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                NotesRequest obj = new NotesRequest();
                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );


                var response = await client.PutAsJsonAsync("https://api.xero.com/api.xro/2.0/Invoices/" + InvoiceID + "/History", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Add Notes to a Invoice request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetSinglePayment")]
        public async Task<IActionResult> GetSinglePayment(string PaymentID)
        {
            try
            {

                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments/" + PaymentID);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payment request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                PaymentResponse OBJ = JsonConvert.DeserializeObject<PaymentResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentsByPageNumberandSize")]
        public async Task<IActionResult> GetPaymentsByPageNumberandSize(int PageNumber = 1, int PageSize = 1000)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?page=" + PageNumber + "&pageSize=" + PageSize);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments by page number and size request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentsByPaymentType")]
        public async Task<IActionResult> GetPaymentsByPaymentType(string PaymentType)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=PaymentType=\"" + PaymentType + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments by Payment Type request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentsByStatus")]
        public async Task<IActionResult> GetPaymentsByStatus(string Status)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=Status=\"" + Status + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments by Status request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentsForDate")]
        public async Task<IActionResult> GetPaymentsForDate(int year, int month, int day)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=Date=DateTime(" + year + "," + month + "," + day + ")");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments For Given Date request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentsGreaterDate")]
        public async Task<IActionResult> GetPaymentsGreaterDate(int year, int month, int day)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=Date>DateTime(" + year + "," + month + "," + day + ")");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments greater than given date request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpGet]
        [Route("GetPaymentsByInvoiceId")]
        public async Task<IActionResult> GetPaymentsByInvoiceId(string InvoiceID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=Invoice.InvoiceID=guid(\"" + InvoiceID + "\")");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments By Invoice Id request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpGet]
        [Route("GetPaymentsByReference")]
        public async Task<IActionResult> GetPaymentsByReference(string Reference)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=Reference=\"" + Reference + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments By Reference request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentsByPaymentIds")]
        public async Task<IActionResult> GetPaymentsByPaymentIds(string PaymentId1, string PaymentId2)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=PaymentID=guid(\"" + PaymentId1 + "\") OR PaymentID=guid(\"" + PaymentId2 + "\")");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments By PaymentIds request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentsByInvoiceIds")]
        public async Task<IActionResult> GetPaymentsByInvoiceIds(string InvoiceId1, string InvoiceId2)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=Invoice.InvoiceId=guid(\"" + InvoiceId1 + "\") OR Invoice.InvoiceId=guid(\"" + InvoiceId2 + "\")");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments By InvoiceIds request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentsByPaymentTypeandStatus")]
        public async Task<IActionResult> GetPaymentsByPaymentTypeandStatus(string PaymentType, string Status)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments?where=PaymentType==\"" + PaymentType + "\" AND Status==\"" + Status + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments By PaymentType and Status request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPayments")]
        public async Task<IActionResult> GetPayments()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("ttps://api.xero.com/api.xro/2.0/Payments/");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Payments request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                PaymentsResponse obj = JsonConvert.DeserializeObject<PaymentsResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpPut]
        [Route("PutSinglePayment")]
        public async Task<IActionResult> PutSinglePayment()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                SinglePayment obj = new SinglePayment();
                //Below example can uncomment for using test purpose
                //obj.Account = new PaymentAccountCode();
                //obj.Account.Code = "001";
                //obj.Amount = 32.06;
                //obj.Date = "2009-09-08";
                //obj.Invoice = new PaymentInvoiceID();
                //obj.Invoice.InvoiceID = "96df0dff-43ec-4899-a7d9-e9d63ef12b19";

                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );

                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/Payments/", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Put single Payment request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPut]
        [Route("PutMultiPayment")]
        public async Task<IActionResult> PutMultiPayment()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                MultiPayments obj = new MultiPayments();
                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );

                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/Payments/", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Put multiple Payments request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPut]
        [Route("PutPaymentsorRefundsForDifferentType")]
        public async Task<IActionResult> PutPaymentsorRefundsForDifferentType()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                PaymentsOrRefundForDifferentType obj = new PaymentsOrRefundForDifferentType();
                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );

                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/Payments/", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Put Payments or refunds for different type request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpPut]
        [Route("PutreconciledPayment")]
        public async Task<IActionResult> PutreconciledPayment()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                ReconciledPayment obj = new ReconciledPayment();
                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );

                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/Payments/", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Put reconciled Payment request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPut]
        [Route("PutMulticurrencyPayment")]
        public async Task<IActionResult> PutMulticurrencyPayment()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                MultiCurrencyPayment obj = new MultiCurrencyPayment();
                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );

                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/Payments/", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Put multicurrency Payment request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("DeletePayment")]
        public async Task<IActionResult> DeletePayment(string PaymentID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                PaymentStatus obj = new PaymentStatus();
                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );

                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/Payments/" + PaymentID, requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"delete a payment request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();

                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetPaymentHistory")]
        public async Task<IActionResult> GetPaymentHistory(string PaymentID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/Payments/" + PaymentID + "/History");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Retrieving history request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                PaymentHistory obj = JsonConvert.DeserializeObject<PaymentHistory>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpPut]
        [Route("AddNotestoaPayment")]
        public async Task<IActionResult> AddNotestoaPayment(string PaymentID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                NotesRequest obj = new NotesRequest();
                obj.HistoryRecords = new List<HistoryRecord>();
                obj.HistoryRecords.Add(new HistoryRecord() { Details = "Note added by your favourite app!" });
                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );


                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/Payments/" + PaymentID + "/History", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Add notes to a history request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpGet]
        [Route("GetCreditNote")]
        public async Task<IActionResult> GetCreditNote(string CreditNoteNumber)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes/" + CreditNoteNumber);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNote request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotesAgainstStatus")]
        public async Task<IActionResult> GetCreditNotesAgainstStatus(string Status)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Status=\"" + Status + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against Status request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotesAgainstDate")]
        public async Task<IActionResult> GetCreditNotesAgainstDate(int Day, int Month, int Year)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Date=DateTime(" + Year + "," + Month.ToString("D2") + "," + Day.ToString("D2"));

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against Date request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotesAgainstGreaterDate")]
        public async Task<IActionResult> GetCreditNotesAgainstGreaterDate(int Day, int Month, int Year)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Date>DateTime(" + Year + "," + Month.ToString("D2") + "," + Day.ToString("D2"));

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against Greater Date request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotesAgainstReference")]
        public async Task<IActionResult> GetCreditNotesAgainstReference(string Reference)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Reference=\"" + Reference + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against Reference request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotesAgainstContactID")]
        public async Task<IActionResult> GetCreditNotesAgainstContactID(string ContactID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Contact.ContactID=guid(\"" + ContactID + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against ContactID request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotesAgainstContactName")]
        public async Task<IActionResult> GetCreditNotesAgainstContactName(string ContactName)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());
                
                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Contact.Name=\"" + ContactName + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against ContactName request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotesAgainstContactNumber")]
        public async Task<IActionResult> GetCreditNotesAgainstContactNumber(string ContactNumber)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Contact.ContactNumber=\"" + ContactNumber + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against ContactNumber request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotesAgainstType")]
        public async Task<IActionResult> GetCreditNotesAgainstType(string Type)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Type=\"" + Type + "\"");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against Type request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpGet]
        [Route("GetCreditNotesAgainstStatusAndDate")]
        public async Task<IActionResult> GetCreditNotesAgainstStatusAndDate(string Status, int Year, int Month, int Day)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes?where=Status==\"" + Status + "\" AND Date=DateTime(" + Year + "," + Month.ToString("D2") + "," + Day.ToString("D2") + ")");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes Against Status And Date request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetCreditNotes")]
        public async Task<IActionResult> GetCreditNotes()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get CreditNotes request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                CreditNotesResponse obj = JsonConvert.DeserializeObject<CreditNotesResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpGet]
        [Route("GetSingleCreditNote")]
        public async Task<IActionResult> GetSingleCreditNote(string CreditNoteID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes/" + CreditNoteID);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Single CreditNote request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                CreditNoteResponse obj = JsonConvert.DeserializeObject<CreditNoteResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("PostCreditNote")]
        public async Task<IActionResult> PostCreditNote()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                PostCreditNote obj = new PostCreditNote();

                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );
                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/CreditNotes", requestBody);


                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Post CreditNote request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("PostDraftWithEnoughDetailCreditNote")]
        public async Task<IActionResult> PostDraftWithEnoughDetailCreditNote()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                PostDraftCreditNote obj = new PostDraftCreditNote();

                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );
                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/CreditNotes", requestBody);


                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Post Draft With Enough Detail CreditNote request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpPost]
        [Route("PostApprovedCreditNote")]
        public async Task<IActionResult> PostApprovedCreditNote()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                PostApprovedCreditNote obj = new PostApprovedCreditNote();

                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );
                var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/CreditNotes", requestBody);


                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Post Draft With Enough Detail CreditNote request failed: {response.StatusCode},{errorContent}");
                }

                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("uploadattachmentcreditnote")]
        public async Task<IActionResult> uploadattachmentcreditnote(string CreditNoteID)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var result = GetTokensFromCookie(this.HttpContext);
                    if (result.AccessToken == null)
                    {
                        return new JsonResult("Token is not valid request is not able to proceed");
                    }
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                    client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                    string binaryPath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\bin\\Debug\\net10.0\\", "").Replace("\\bin\\Release\\net10.0\\", "") + "\\Images\\download.jfif";
                    byte[] rawImageContent = System.IO.File.ReadAllBytes(binaryPath);

                    // Wrap the raw bytes
                    var byteContent = new ByteArrayContent(rawImageContent);

                    // Set the Content-Type header to image/jfif
                    // Set the Content-Length header to byte array rawImageContent length
                    byteContent.Headers.ContentType = new MediaTypeHeaderValue("image/jfif");
                    byteContent.Headers.ContentLength = rawImageContent.Length;
                    // Send the POST request
                    var response = await client.PostAsync("https://api.xero.com/api.xro/2.0/CreditNotes/" + CreditNoteID + "/Attachments/Image002932.png", byteContent);
                    return Ok(response.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPut]
        [Route("PutAllocationsCreditNote")]
        public async Task<IActionResult> PutAllocationsCreditNote(string CreditNoteID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                PutAllocateCreditNote obj = new PutAllocateCreditNote();

                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );
                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/CreditNotes/" + CreditNoteID + "/Allocations", requestBody);


                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Put Allocate CreditNote request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }


        [HttpGet]
        [Route("GetHistoryCreditNote")]
        public async Task<IActionResult> GetHistoryCreditNote(string CreditNoteID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://api.xero.com/api.xro/2.0/CreditNotes/" + CreditNoteID + "/History");


                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get History CreditNote request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                CreditNoteHistory obj = JsonConvert.DeserializeObject<CreditNoteHistory>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPut]
        [Route("PutNoteCreditNote")]
        public async Task<IActionResult> PutNoteCreditNote(string CreditNoteID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                NotesRequest obj = new NotesRequest();

                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );

                var response = await client.PutAsync("https://api.xero.com/api.xro/2.0/CreditNotes/" + CreditNoteID + "/History", requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Put Note CreditNote request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpDelete]
        [Route("DeleteCreditNotesAllocations")]
        public async Task<IActionResult> DeleteCreditNotesAllocations(string CreditNoteID, string AllocationID)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.DeleteAsync("https://api.xero.com/api.xro/2.0/CreditNotes/" + CreditNoteID + "/Allocations/" + AllocationID);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Delete CreditNotes Allocations request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                DeleteCreditNoteAllocationsResponse obj = JsonConvert.DeserializeObject<DeleteCreditNoteAllocationsResponse>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("ReceiveWebhook")]
        public async Task<IActionResult> ReceiveWebhook()
        {
            try
            {
                string signature = Request.Headers["x-xero-signature"].ToString();
                using var reader = new StreamReader(Request.Body);
                string rawJsonBody = await reader.ReadToEndAsync();
                if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(rawJsonBody))
                {
                    return BadRequest("Missing signature or body.");
                }
                WebhookData obj = JsonConvert.DeserializeObject<WebhookData>(rawJsonBody);
                // TODO: Validate HMAC signature against rawJsonBody here
                if (!(ComputeWebhookSignature(rawJsonBody) == signature))
                {
                    return Unauthorized("signature is not corrrect.");
                }
                return Ok(new { Message = "Webhook received successfully", Data = rawJsonBody });
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [NonAction]
        public string ComputeWebhookSignature(string payload)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(WEBHOOKSIGNINGKEY);
            byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hashBytes = hmac.ComputeHash(payloadBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        [HttpGet]
        [Route("LoginXero")]
        public async Task<IActionResult> LoginXero(string State)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                client.DefaultRequestHeaders.Add("xero-tenant-id", UseTenantId());

                var response = await client.GetAsync("https://login.xero.com/identity/connect/authorize?response_type=code&client_id=" + YOURCLIENTID + "&redirect_uri=http://localhost:5000/LoginXeroRedirectUri&scope=openid profile email accounting.invoices&state=" + State);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"LoginXero request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [HttpPost]
        [Route("LoginXeroRedirectUri")]
        public async Task<IActionResult> LoginXeroRedirectUri()
        {
            try
            {
                using var reader = new StreamReader(Request.Body);
                string rawJsonBody = await reader.ReadToEndAsync();
                return new JsonResult(rawJsonBody);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpPost]
        [Route("GetTokenXero")]
        public async Task<IActionResult> GetTokenXero(string Code)
        {
            // 1. Define your API parameters
            string tokenEndpoint = "https://identity.xero.com/connect/token";
            
            using var httpClient = new HttpClient();



            // 2. Prepare the form data payload (standard for OAuth2 token endpoints)
            var postData = new Dictionary<string, string>
            {
                { "grant_type", "authorization_code" },
                { "code", Code },
                { "redirect_uri", "http://localhost:5000/LoginXeroRedirectUri" }
            };

            var requestContent = new FormUrlEncodedContent(postData);

            try
            {
                // 3. Make the POST request to the token endpoint
                HttpResponseMessage response = await httpClient.PostAsync(tokenEndpoint, requestContent);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Token request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                AccessTokenResponse obj = JsonConvert.DeserializeObject<AccessTokenResponse>(json);
                SaveTokensToCookie(this.HttpContext, obj.access_token, obj.refresh_token);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }



        [HttpGet]
        [Route("GetXeroConnections")]
        public async Task<IActionResult> GetXeroConnections()
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                
                var response = await client.GetAsync("https://api.xero.com/connections");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Xero Connections request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                List<XeroConnections> list = JsonConvert.DeserializeObject<List<XeroConnections>>(json);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }


        [HttpPost("savetenantId")]
        public IActionResult SaveTenantId([FromBody] string tenantId)
        {
            _stateService.SavedValue = tenantId;
            return Ok(new { message = "Value saved", tenantId });
        }


        [HttpGet]
        [Route("GetXeroRefreshAccessToken")]
        public async Task<IActionResult> GetXeroRefreshAccessToken()
        {
            var result = GetTokensFromCookie(this.HttpContext);
            if (result.RefreshToken == null)
            {
                return new JsonResult("RefreshToken is not valid request is not able to proceed");
            }

            // 1. Define your API parameters
            string tokenEndpoint = "https://identity.xero.com/connect/token";
            string clientId = YOURCLIENTID;
            
            using var httpClient = new HttpClient();

            // 2. Prepare the form data payload (standard for OAuth2 token endpoints)
            var postData = new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", result.RefreshToken },
                { "client_id", clientId }
            };

            var requestContent = new FormUrlEncodedContent(postData);

            try
            {
                // 3. Make the POST request to the token endpoint
                HttpResponseMessage response = await httpClient.PostAsync(tokenEndpoint, requestContent);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Get Xero Refresh Access Token request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                AccessTokenResponse obj = JsonConvert.DeserializeObject<AccessTokenResponse>(json);
                SaveTokensToCookie(this.HttpContext, obj.access_token, obj.refresh_token);
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }

        [HttpDelete]
        [Route("RemoveXeroConnections")]
        public async Task<IActionResult> RemoveXeroConnections(string connectionId)
        {
            try
            {
                using var client = new HttpClient();
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
                
                var response = await client.DeleteAsync("https://api.xero.com/connections/" + connectionId);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Remove Xero Connection request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }


        [NonAction]
        public string UseTenantId()
        {
            var val = _stateService.SavedValue;
            return val;
        }



        [HttpPost]
        [Route("RevokeXeroToken")]
        public async Task<IActionResult> RevokeXeroToken(string yourclientid,string yourclientsecret, string connectionId)
        {
            try
            {
                using var client = new HttpClient();
                string combined = $"{yourclientid}:{yourclientsecret}";
                // Convert to bytes using UTF-8
                byte[] bytes = Encoding.UTF8.GetBytes(combined);
                // Encode to Base64
                var result = GetTokensFromCookie(this.HttpContext);
                if (result.AccessToken == null)
                {
                    return new JsonResult("Token is not valid request is not able to proceed");
                }
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);



                RevokeXeroToken obj = new RevokeXeroToken();

                var requestBody = new StringContent(
                  JsonConvert.SerializeObject(obj),
                  Encoding.UTF8,
                  "application/json"
              );
                var response = await client.PostAsync("https://identity.xero.com/connect/revocation",requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new JsonResult($"Revoke Token request failed: {response.StatusCode},{errorContent}");
                }
                var json = await response.Content.ReadAsStringAsync();
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                var error = new { msgCode = "Error", message = ex.Message };
                return new JsonResult(error);
            }
        }
        [NonAction]
        public (string AccessToken, string RefreshToken) GetTokensFromCookie(HttpContext context)
        {
            if (context.Request.Cookies.TryGetValue("XeroAuthTokens", out string encryptedData))
            {
                var dataProtectionProvider = DataProtectionProvider.Create("MyApp");
                var protector = dataProtectionProvider.CreateProtector("MyPurpose");
                // Decrypt the data using your Data Protection provider
                string decryptedData = protector.Unprotect(encryptedData);

                var parts = decryptedData.Split("||");
                if (parts.Length == 2)
                {
                    return (parts[0], parts[1]);
                }
            }

            return (null, null);
        }

        [NonAction]
        public void SaveTokensToCookie(HttpContext context, string accessToken, string refreshToken)
        {
            var cookieOptions = new CookieOptions
            {
                // Prevents client-side scripts from accessing the cookie (XSS protection)
                HttpOnly = true,

                // Ensures the cookie is only transmitted over HTTPS
                Secure = true,

                // Protects against Cross-Site Request Forgery (CSRF)
                SameSite = SameSiteMode.Strict,

                // Set expiration (Refresh tokens usually last longer, e.g., 60 days for Xero)
                Expires = DateTimeOffset.UtcNow.AddDays(60)
            };

            // Option A: Encrypt and store them as a combined string (Recommended)
            // You should use Data Protection API (IDataProtector) to encrypt this string first!
            var dataProtectionProvider = DataProtectionProvider.Create("MyApp");
            var protector = dataProtectionProvider.CreateProtector("MyPurpose");
            string rawTokenData = $"{accessToken}||{refreshToken}";
            string encryptedData = protector.Protect(rawTokenData); // Implement encryption

            context.Response.Cookies.Append("XeroAuthTokens", encryptedData, cookieOptions);
        }

    }
}