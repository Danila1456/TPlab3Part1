using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace lab3.Controllers  
{
    public class CustomController : IController
    {
        public void Execute(RequestContext requestContext)
        {
            // Правильное получение параметров
            string actionName = requestContext.RouteData.Values["action"]?.ToString();
            string idValue = requestContext.RouteData.Values["id"]?.ToString();

            // Проверка условий: action=start и id=0
            if (actionName == "start" && idValue == "0")
            {
                // Создаём экземпляр вашего контроллера
                IController myHomeController = new MyHomeController();

                // Создаём новый контекст запроса
                var newContext = new RequestContext(
                    requestContext.HttpContext,
                    new RouteData()
                );

                // Задаём параметры маршрута
                newContext.RouteData.Values["controller"] = "MyHome";
                newContext.RouteData.Values["action"] = "MyIndex";

                // Выполняем переход
                myHomeController.Execute(newContext);
            }
            else
            {
                // Вывод сообщения об ошибке и полного URL
                string url = requestContext.HttpContext.Request.Url?.ToString() ?? "URL недоступен";
                string response = $"Ошибка: условия не выполнены. Ожидалось: action=start, id=0.<br/>Полный URL: {url}";
                requestContext.HttpContext.Response.Write(response);
            }
        }
    }
}