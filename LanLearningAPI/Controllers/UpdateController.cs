using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using ViewModel;

namespace LanLearningAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UpdateController : ControllerBase
    {
        [HttpPut]

        public int UpdateAAdmin(Admin admin)
        {
            AdminDB db = new AdminDB();
            db.Update(admin);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateADifficulty(Difficulty difficulty)
        {
            DifficultyDB db = new DifficultyDB();
            db.Update(difficulty);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAGame(Game game)
        {
            GameDB db = new GameDB();
            db.Update(game);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAGameForLesson(GameForLesson gameForLesson)
        {
            GameForLessonDB db = new GameForLessonDB();
            db.Update(gameForLesson);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateALanguage(Language language)
        {
            LanguageDB db = new LanguageDB();
            db.Update(language);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateALesson(Lesson lesson)
        {
            LessonDB db = new LessonDB();
            db.Update(lesson);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAPerson(Person person)
        {
            PersonDB db = new PersonDB();
            db.Update(person);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAPoints(Points points)
        {
            PointsDB db = new PointsDB();
            db.Update(points);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateARoles(Roles roles)
        {
            RolesDB db = new RolesDB();
            db.Update(roles);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAUser(User user)
        {
            UserDB db = new UserDB();
            db.Update(user);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAUserStatus(UserStatus userStatus)
        {
            UserStatusDB db = new UserStatusDB();
            db.Update(userStatus);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAWordComp(WordComp wordComp)
        {
            WordCompDB db = new WordCompDB();
            db.Update(wordComp);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAWord(Word word)
        {
            WordDB db = new WordDB();
            db.Update(word);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]

        public int UpdateAWordFam(WordFam wordFam)
        {
            WordFamDB db = new WordFamDB();
            db.Update(wordFam);
            int x = db.SaveChanges();
            return x;
        }
    }
}
