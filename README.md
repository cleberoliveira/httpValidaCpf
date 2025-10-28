# Validador de CPF via Azure Functions
Microsserviço Serverless desenvolvido durante o [bootcamp AZ-204](https://web.dio.me/track/microsoft-certification-challenge-4-az-204) da DIO.me para validação de CPF.

## 📋 Sobre o Projeto

API REST desenvolvida com Azure Functions que valida números de CPF, verificando se o formato e os dígitos verificadores estão corretos.

## 🛠️ Tecnologias Utilizadas

- .NET 8.0
- Azure Functions
- C#
- Application Insights

## 🚀 Como Executar

1. Pré-requisitos:
   - .NET 8.0 SDK
   - Visual Studio Code ou Visual Studio 2022
   - Azure Functions Core Tools

2. Clone o repositório:
```bash
git clone https://github.com/cleberoliveira/httpValidaCpf
```

3. Execute localmente:
```bash
cd httpValidaCpf
func start --verbose
```

## 📌 Endpoints

### Validar CPF

```http
GET http://localhost:7071/api/ValidaCpf?cpf=[numero-cpf]
```

**Parâmetros:**
- `cpf`: Número do CPF a ser validado (apenas números)

**Respostas:**
- `200 OK`
  ```json
  {
    "isValid": true,
    "message": "CPF válido"
  }
  ```
- `400 Bad Request`
  ```json
  {
    "isValid": false,
    "message": "CPF inválido ou formato incorreto"
  }
  ```

## 👥 Autor

- Cléber Oliveira

## 📄 Licença

Este projeto está sob a licença MIT.

---
Desenvolvido como parte do bootcamp AZ-204 da [DIO.me](https://dio.me)