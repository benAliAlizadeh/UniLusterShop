using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Shop_Application.Interfaces;
using Shop_Domain.ViewModels;
using Shop_Domain.ViewModels.SmsModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly HttpClient _client;
        private readonly IEmailSender _mail;

        public PaymentService(IConfiguration configuration, IHttpClientFactory httpClientFactory, IEmailSender mail)
        {
            _client = httpClientFactory.CreateClient("paymentClient");
            _mail = mail;
        }

        public async Task<PaymentResViewModel> Create(PaymentViewModel model)
        {
            try
            {

                var jsonBody = JsonConvert.SerializeObject(model);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var result = await _client.PostAsync("/v1.1/payment", content);
                string response = await result.Content.ReadAsStringAsync();

                if (((int)result.StatusCode) == 201 || ((int)result.StatusCode) == 200)
                {
                    var obj = JsonConvert.DeserializeObject<PaymentRes201ViewModel>(response);
                    return new()
                    {
                        status_code = 201,
                        id = obj.id,
                        link = obj.link
                    };
                }
                else
                {
                    var obj = JsonConvert.DeserializeObject<PaymentResErrorViewModel>(response);
                    return new()
                    {
                        status_code = (int)result.StatusCode,
                        error_code = obj.error_code,
                        error_message = obj.error_message
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        public async Task<ConfirmTheTransactionResVm> Verify(SendVerifyRequest model)
        {
            try
            {
                var jsonBody = JsonConvert.SerializeObject(model);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                var result = await _client.PostAsync("/v1.1/payment/verify", content);
                string response = await result.Content.ReadAsStringAsync();
                await _mail.SendEmailAsync("LusterShop2022@gmail.com", "returnPay", $"----Verify {result.StatusCode} {response}----");
                
                if (result.IsSuccessStatusCode)
                {
                    var obj = JsonConvert.DeserializeObject<ConfirmTheTransactionRes>(response);
                    await _mail.SendEmailAsync("LusterShop2022@gmail.com", "returnPay", $"----DeserializeObject----");

                    if (obj.status == 100 || obj.status == 101 || obj.status == 200)
                    {
                        return new()
                        {
                            ConfirmTheTransactionRes = obj,
                            ResErrorViewModel = null
                        };
                    }
                    else
                    {
                        PaymentResErrorViewModel er = new()
                        {
                            error_code = obj.status,
                            error_message = response
                        };

                        return new()
                        {
                            ResErrorViewModel = er,
                            ConfirmTheTransactionRes = null
                        };
                    }
                }
                else if ((int)result.StatusCode == 406)
                {
                    var obje = JsonConvert.DeserializeObject<PaymentResErrorViewModel>(response);

                    return new()
                    {
                        ResErrorViewModel = obje,
                        ConfirmTheTransactionRes = null
                    };
                }
                else
                {
                    PaymentResErrorViewModel er = new()
                    {
                        error_code = (int)result.StatusCode,
                        error_message = response
                    };

                    return new()
                    {
                        ResErrorViewModel = er,
                        ConfirmTheTransactionRes = null
                    };
                }


            }
            catch (Exception ex)
            {
                PaymentResErrorViewModel er = new()
                {
                    error_code = 0,
                    error_message = ex.Message
                };
                return new()
                {
                    ResErrorViewModel = er,
                    ConfirmTheTransactionRes = null
                };
            }

        }
    }
}
