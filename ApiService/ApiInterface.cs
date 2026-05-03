using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using ViewModel;

namespace ApiService
{
    public interface ApiInterface
    {
        public Task<AdminList> SelectAllAdmins();
        public Task<int> InsertAAdmin(Admin admin);
        public Task<int> UpdateAAdmin(Admin admin);
        public Task<int> DeleteAAdmin(int id);

        public Task<DifficultyList> SelectAllDifficulties();
        public Task<int> InsertADifficulty(Difficulty difficulty);
        public Task<int> UpdateADifficulty(Difficulty difficulty);
        public Task<int> DeleteADifficulty(int id);

        public Task<GameList> SelectAllGames();
        public Task<int> InsertAGame(Game game);
        public Task<int> UpdateAGame(Game game);
        public Task<int> DeleteAGame(int id);

        public Task<GameForLessonList> SelectAllGameForLessons();
        public Task<int> InsertAGameForLesson(GameForLesson gameForLesson);
        public Task<int> UpdateAGameForLesson(GameForLesson gameForLesson);
        public Task<int> DeleteAGameForLesson(int id);

        public Task<LanguageList> SelectAllLanguages();
        public Task<int> InsertALanguage(Language language);
        public Task<int> UpdateALanguage(Language language);
        public Task<int> DeleteALanguage(int id);

        public Task<LessonList> SelectAllLessons();
        public Task<int> InsertALesson(Lesson lesson);
        public Task<int> UpdateALesson(Lesson lesson);
        public Task<int> DeleteALesson(int id);

        public Task<PersonList> SelectAllPersons();
        public Task<int> InsertAPerson(Person person);
        public Task<int> UpdateAPerson(Person person);
        public Task<int> DeleteAPerson(int id);

        public Task<PointsList> SelectAllPoints();
        public Task<int> InsertAPoints(Points points);
        public Task<int> UpdateAPoints(Points points);
        public Task<int> DeleteAPoints(int id);

        public Task<RolesList> SelectAllRoles();
        public Task<int> InsertARoles(Roles roles);
        public Task<int> UpdateARoles(Roles roles);
        public Task<int> DeleteARoles(int id);

        public Task<UserList> SelectAllUsers();
        public Task<int> InsertAUser(User user);
        public Task<int> UpdateAUser(User user);
        public Task<int> DeleteAUser(int id);

        public Task<UserStatusList> SelectAllUserStatuses();
        public Task<int> InsertAUserStatus(UserStatus userStatus);
        public Task<int> UpdateAUserStatus(UserStatus userStatus);
        public Task<int> DeleteAUserStatus(int id);

        public Task<WordCompList> SelectAllWordComps();
        public Task<int> InsertAWordComp(WordComp wordComp);
        public Task<int> UpdateAWordComp(WordComp wordComp);
        public Task<int> DeleteAWordComp(int id);

        public Task<WordList> SelectAllWords();
        public Task<int> InsertAWord(Word word);
        public Task<int> UpdateAWord(Word word);
        public Task<int> DeleteAWord(int id);

        public Task<WordFamList> SelectAllWordFams();
        public Task<int> InsertAWordFam(WordFam wordFam);
        public Task<int> UpdateAWordFam(WordFam wordFam);
        public Task<int> DeleteAWordFam(int id);

    }
}
