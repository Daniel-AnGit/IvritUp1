using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using ViewModel;

namespace LanLearningAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DeleteController : ControllerBase
    {

        [HttpDelete("id")]

        public int DeleteAAdmin(int id)
        {
            AdminDB db = new AdminDB();
            db.Delete(new Admin() { Id= id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteADifficulty(int id)
        {
            DifficultyDB db = new DifficultyDB();
            db.Delete(new Difficulty() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteAGame(int id)
        {
            GameDB db = new GameDB();
            db.Delete(new Game() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteAGameForLesson(int id)
        {
            GameForLessonDB db = new GameForLessonDB();
            db.Delete(new GameForLesson() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteALanguage(int id)
        {
            LanguageDB db = new LanguageDB();
            db.Delete(new Language() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteALesson(int id)
        {
            LessonDB db = new LessonDB();
            db.Delete(new Lesson() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteAPerson(int id)
        {
            PersonDB db = new PersonDB();
            db.Delete(new Person() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteAPoints(int id)
        {
            PointsDB db = new PointsDB();
            db.Delete(new Points() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteARoles(int id)
        {
            RolesDB db = new RolesDB();
            db.Delete(new Roles() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


        [HttpDelete("id")]

        public int DeleteAUser(int id)
        {
            UserDB db = new UserDB();
            db.Delete(new User() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteAUserStatus(int id)
        {
            UserStatusDB db = new UserStatusDB();
            db.Delete(new UserStatus() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteAWordComp(int id)
        {
            WordCompDB db = new WordCompDB();
            db.Delete(new WordComp() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteAWord(int id)
        {
            WordDB db = new WordDB();
            db.Delete(new Word() { Id = id });
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("id")]

        public int DeleteAWordFam(int id)
        {
            WordFamDB db = new WordFamDB();
            db.Delete(new WordFam() { Id = id });
            int x = db.SaveChanges();
            return x;
        }
    }
}
