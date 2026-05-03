using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using ViewModel;

namespace LanLearningAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SelectController : ControllerBase
    {

        [HttpGet]
        [ActionName("AdminSelector")]

        public AdminList SelectAllAdmins()
        {
            AdminDB db = new AdminDB();
            AdminList admins = db.SelectAll();
            return admins;
        }

        [HttpGet]
        [ActionName("DifficultySelector")]

        public DifficultyList SelectAllDifficulties()
        {
            DifficultyDB db = new DifficultyDB();
            DifficultyList difficulties = db.SelectAll();
            return difficulties;
        }

        [HttpGet]
        [ActionName("GameSelector")]

        public GameList SelectAllGames()
        {
            GameDB db = new GameDB();
            GameList games = db.SelectAll();
            return games;
        }

        [HttpGet]
        [ActionName("GameForLessonSelector")]

        public GameForLessonList SelectAllGameForLessons()
        {
            GameForLessonDB db = new GameForLessonDB();
            GameForLessonList gameForLessons = db.SelectAll();
            return gameForLessons;
        }

        [HttpGet]
        [ActionName("LanguageSelector")]

        public LanguageList SelectAllLanguages()
        {
            LanguageDB db = new LanguageDB();
            LanguageList languages = db.SelectAll();
            return languages;
        }

        [HttpGet]
        [ActionName("LessonSelector")]

        public LessonList SelectAllLessons()
        {
            LessonDB db = new LessonDB();
            LessonList lessons = db.SelectAll();
            return lessons;
        }

        [HttpGet]
        [ActionName("PersonSelector")]

        public PersonList SelectAllPersons()
        {
            PersonDB db = new PersonDB();
            PersonList persons = db.SelectAll();
            return persons;
        }

        [HttpGet]
        [ActionName("PointsSelector")]

        public PointsList SelectAllPoints()
        {
            PointsDB db = new PointsDB();
            PointsList points = db.SelectAll();
            return points;
        }

        [HttpGet]
        [ActionName("RolesSelector")]

        public RolesList SelectAllRoles()
        {
            RolesDB db = new RolesDB();
            RolesList roles = db.SelectAll();
            return roles;
        }

        [HttpGet]
        [ActionName("UserSelector")]

        public UserList SelectAllUsers()
        {
            UserDB db = new UserDB();
            UserList users = db.SelectAll();
            return users;
        }

        [HttpGet]
        [ActionName("UserStatusSelector")]

        public UserStatusList SelectAllUserStatuses()
        {
            UserStatusDB db = new UserStatusDB();
            UserStatusList userStatuses = db.SelectAll();
            return userStatuses;
        }

        [HttpGet]
        [ActionName("WordCompSelector")]

        public WordCompList SelectAllWordComps()
        {
            WordCompDB db = new WordCompDB();
            WordCompList wordComp = db.SelectAll();
            return wordComp;
        }

        [HttpGet]
        [ActionName("WordSelector")]

        public WordList SelectAllWords()
        {
            WordDB db = new WordDB();
            WordList words = db.SelectAll();
            return words;
        }

        [HttpGet]
        [ActionName("WordFamSelector")]

        public WordFamList SelectAllWordFams()
        {
            WordFamDB db = new WordFamDB();
            WordFamList wordFam = db.SelectAll();
            return wordFam;
        }


    }
}
