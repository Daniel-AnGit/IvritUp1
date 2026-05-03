using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using ViewModel;

namespace LanLearningAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]

    public class InsertController : ControllerBase
    {
        [HttpPost]

        public int InsertAAdmin(Admin admin)
        {
            AdminDB db = new AdminDB();
            db.Insert(admin);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertADifficulty(Difficulty difficulty)
        {
            DifficultyDB db = new DifficultyDB();
            db.Insert(difficulty);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAGame(Game game)
        {
            GameDB db = new GameDB();
            db.Insert(game);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAGameForLesson(GameForLesson gameForLesson)
        {
            GameForLessonDB db = new GameForLessonDB();
            db.Insert(gameForLesson);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertALanguage(Language language)
        {
            LanguageDB db = new LanguageDB();
            db.Insert(language);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertALesson(Lesson lesson)
        {
            LessonDB db = new LessonDB();
            db.Insert(lesson);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAPerson(Person person)
        {
            PersonDB db = new PersonDB();
            db.Insert(person);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertARoles(Roles role)
        {
            RolesDB db = new RolesDB();
            db.Insert(role);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAUser(User user)
        {
            UserDB db = new UserDB();
            db.Insert(user);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAPoints(Points point)
        {
            PointsDB db = new PointsDB();
            db.Insert(point);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAUserStatus(UserStatus userStatus)
        {
            UserStatusDB db = new UserStatusDB();
            db.Insert(userStatus);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAWordComp(WordComp wordComp)
        {
            WordCompDB db = new WordCompDB();
            db.Insert(wordComp);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAWord(Word word)
        {
            WordDB db = new WordDB();
            db.Insert(word);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]

        public int InsertAWordFam(WordFam wordFam)
        {
            WordFamDB db = new WordFamDB();
            db.Insert(wordFam);
            int x = db.SaveChanges();
            return x;
        }

       


    }
}
