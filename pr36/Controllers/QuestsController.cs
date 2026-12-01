using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using pr36.Models;

namespace pr36.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestsController : ControllerBase
    {
        static List<Quest> quests = new()
{
    new() { Id=1, Title="Пропавший амулет", Difficulty=1, Reward=100, Location="Деревня", IsDangerous=false },
    new() { Id=2, Title="Лесные разбойники", Difficulty=2, Reward=250, Location="Лес", IsDangerous=true },
    new() { Id=3, Title="Тайна старой башни", Difficulty=3, Reward=500, Location="Башня", IsDangerous=true },
    new() { Id=4, Title="Сундук капитана", Difficulty=2, Reward=450, Location="Порт", IsDangerous=false },
    new() { Id=5, Title="Огненный голем", Difficulty=4, Reward=900, Location="Горы", IsDangerous=true },
    new() { Id=6, Title="Зелье для мага", Difficulty=1, Reward=150, Location="Город", IsDangerous=false },
    new() { Id=7, Title="Ледяная пещера", Difficulty=5, Reward=1500, Location="Север", IsDangerous=true },
    new() { Id=8, Title="Забытый храм", Difficulty=3, Reward=650, Location="Джунгли", IsDangerous=true }
};

        static List<Player> players = new()
{
    new() { Id=1, Nickname="Лис", Level=1 },
    new() { Id=2, Nickname="Рыцарь_77", Level=3 },
    new() { Id=3, Nickname="Тень", Level=5 }
};
        // Коллекция заявок игроков на приключения
        // Изначально пустая, заполняется при успешном начале задания
        static List<QuestStartRequest> requests = new();

        [HttpGet]
        public IActionResult GetAllQuests()

        {
            return Ok(quests);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetQuestById(int id)
        {
            var q = quests.FirstOrDefault(x => x.Id == id);
            if (q == null)
                return NotFound("Не найден...");

            return Ok(q);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] int difficulty)
        {
            
            var result = quests.Where(x => x.Difficulty == difficulty);
            return Ok(result);
        }

        [HttpGet("filter")]
        public IActionResult Filter([FromQuery] int minReward,[FromQuery] bool dangerous)
        {
            var q = quests.Where(x => x.Reward >= minReward
                && x.IsDangerous == dangerous);
            return Ok(q);
        }

        [HttpGet("random")]
        public IActionResult GetRandom()
        {
            if (quests.Count == 0)
                return NotFound();

            Random random = new Random();
            int n = random.Next(0, quests.Count);
            var q = quests[n];

            return Ok(q);
        }

        [HttpGet("requests")]
        public IActionResult GetAllRequests()
        {
            return Ok(requests);
        }

        [HttpPost]
        public IActionResult AddRequests([FromBody] QuestStartRequest newR)
            {
            requests.Add(newR);

            return Ok(newR);
        }
    }
}
