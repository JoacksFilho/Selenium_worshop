using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Threading;
using Newtonsoft.Json.Linq;

class Program
{
    static void Main()
    {
    
        //var options = new ChromeOptions();
        //options.AddArgument("--headless=new"); // usar "--headless" em versões antigas
        //options.AddArgument("--no-sandbox");
        //options.AddArgument("--disable-gpu");

        var allsafeUri = new Uri("https://allsafebrasil.com/");

        using (var driver = new ChromeDriver(/*options*/))
        {
                    
            driver.Navigate().GoToUrl(allsafeUri);

            var quotationXPathByText = "//a[contains(text(), 'Cotar agora')]";

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var button = wait.Until(d => d.FindElement(By.XPath(quotationXPathByText)));

            //driver.Navigate().GoToUrl(carrinhoUri);

            button.Click();

            driver.FindElement(By.Name("documento")).SendKeys("931.724.590-04");

            driver.FindElement(By.Name("email")).SendKeys("teste@teste.com.br");

            driver.FindElement(By.Name("telefone")).SendKeys("11972847956");

            var nextButtonXPath = "//button[contains(., 'Avançar')]";

            var nextButton = wait.Until(d => d.FindElement(By.XPath(nextButtonXPath)));

            nextButton.Click();

            var comboButton = wait.Until(d =>
                        d.FindElement(By.XPath("//button[contains(., 'Tipo de Veículo')]")));

            comboButton.Click();

            var xpathVeiculoLeve = "//div[@role='option' and contains(., 'Veículo Leve')]";

            var opcaoVeiculoLeve = wait.Until(d => d.FindElement(By.XPath(xpathVeiculoLeve)));

            opcaoVeiculoLeve.Click();

            var tipoUsoCombo = wait.Until(d => d.FindElement(By.XPath("//button[contains(., 'Tipo de uso')]")));

            tipoUsoCombo.Click();

            var xpathTipoUso = "//div[@role='option' and contains(., 'Particular')]";

            var opcaoTipoUso = wait.Until(d => d.FindElement(By.XPath(xpathTipoUso)));

            opcaoTipoUso.Click();
          
            driver.FindElement(By.Name("placa")).SendKeys("HXL8025");

            nextButtonXPath = "//button[contains(., 'Avançar')]";

            nextButton = wait.Until(d => d.FindElement(By.XPath(nextButtonXPath)));

            nextButton.Click();

            driver.FindElement(By.Name("cep")).SendKeys("13506051");

            driver.FindElement(By.Name("numero")).SendKeys("52");

            nextButtonXPath = "//button[contains(., 'Avançar')]";

            nextButton = wait.Until(d => d.FindElement(By.XPath(nextButtonXPath)));

            nextButton.Click();

            driver.Close();
        }

        var uriAllSafe = new Uri("https://carrinho.allsafebrasil.com/api/manager");

        var allsafePayload = new
        {
            status = "FluxoOnline.DadosPessoais",
            order_id = "BE3GSA4SMO",
            data = new object[]
                {
                    new
                    {
                        cliente = new
                        {
                            email = "teste2@gmail.com",
                            telefone = "11972856563",
                            nome = "JOACKS DE PAULA LEMOS FILHO",
                            dataNascimento = "1994/07/10",
                            tipo = "Pessoa Física",
                            cpf = "44216759890"
                        }
                    },
                    new
                    {
                        etapaFormulario = "FluxoOnline.DadosPessoais"
                    }
                }
        };


        using var client = new HttpClient();

        var result = client.PostAsJsonAsync(uriAllSafe, allsafePayload).Result.Content.ReadAsStringAsync();

        var getVehicleUri = "https://carrinho.allsafebrasil.com/api/vehicle?plate=MOB9239&vehicle_type=CARRO";

        var result2 = client.GetAsync(getVehicleUri).Result.Content.ReadAsStringAsync();        

        var allsafeVehiclePayload = new
        {
            status = "FluxoOnline.DadosVeiculo",
            order_id = "BE3GSA4SMO",
            data = new
            {
                veiculo = new
                {
                    ano = "2005",
                    categoriaVeiculo = "Veículo Leve",
                    codigoFipe = "003285-9",
                    marca = "Ford",
                    modelo = "EcoSport 4WD 2.0/ 2.0 Flex 16V 5p",
                    placa = "MOB9239",
                    tipoUso = "Particular",
                    tipoVeiculo = "CARRO",
                    chassi = "9BFZE13F658618887",
                    valorFipe = "R$ 25.414,00"
                },
                etapaFormulario = "FluxoOnline.DadosVeiculo"
            }
        };


        result = client.PostAsJsonAsync(uriAllSafe, allsafeVehiclePayload).Result.Content.ReadAsStringAsync();  

        var resultParsed = JObject.Parse(result.Result);

        var quoteUri = "https://carrinho.allsafebrasil.com/api/plan?plate=HXL8025&vehicle_type=CARRO&state=SP&usage_type=Particular&category=Ve%C3%ADculo%20Leve&model_year_value=&version_model_value=";

        var quoteRequest = client.GetAsync(quoteUri).Result.Content.ReadAsStringAsync();

    }
}
