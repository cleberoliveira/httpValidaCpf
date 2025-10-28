using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Text.Json;


namespace httpValidaCpf
{
    public class ValidaCpf
    {
        [Function("ValidaCpf")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            // Remover a linha abaixo
            // response.Headers.Add("Content-Type", "application/json; charset=utf-8");

            string? cpf = req.Query["cpf"];

            if (string.IsNullOrEmpty(cpf))
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                await response.WriteStringAsync("Por favor, forneça um CPF válido");
                return response;
            }

            cpf = cpf.Trim().Replace(".", "").Replace("-", "");

            if (cpf.Length != 11 || !cpf.All(char.IsDigit))
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                await response.WriteStringAsync("CPF deve conter 11 dígitos numéricos");
                return response;
            }

            bool isValid = ValidateCpf(cpf);
            var result = new { isValid = isValid };

            // O método WriteAsJsonAsync já define o Content-Type corretamente
            await response.WriteAsJsonAsync(result);
            return response;
        }

        private bool ValidateCpf(string cpf)
        {
            int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            cpf = cpf.Trim().Replace(".", "").Replace("-", "");
            if (cpf.Length != 11)
                return false;

            for (int j = 0; j < 10; j++)
                if (j.ToString().PadLeft(11, char.Parse(j.ToString())) == cpf)
                    return false;

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            string digito = resto.ToString();
            tempCpf = tempCpf + digito;
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            digito = digito + resto.ToString();

            return cpf.EndsWith(digito);
        }
    }
}

