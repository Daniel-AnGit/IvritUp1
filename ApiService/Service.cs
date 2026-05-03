using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Model;
using ViewModel;

namespace ApiService
{
    public class Service : ApiInterface
    {
        string uri;
        public HttpClient client;
        public Service()
        {
            uri = "http://localhost:5200";
            client = new HttpClient();
        }   

        #region Delete
        public async Task<int> DeleteAAdmin(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAAdmin/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteADifficulty(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteADifficulty/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAGame(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAGame/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAGameForLesson(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAGameForLesson/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteALanguage(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteALanguage/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteALesson(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteALesson/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAPerson(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAPerson/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAPoints(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAPoints/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteARoles(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteARoles/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAUser(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAUser/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAUserStatus(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAUserStatus/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAWord(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAWord/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAWordComp(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAWordComp/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> DeleteAWordFam(int id)
        {
            return (await client.DeleteAsync(uri + $"/api/Delete/DeleteAWordFam/id?id={id}")).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Insert
        public async Task<int> InsertAAdmin(Admin admin)
        {
            return (await client.PostAsJsonAsync<Admin>(uri + "/api/Insert/InsertAAdmin", admin)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertADifficulty(Difficulty difficulty)
        {
            return (await client.PostAsJsonAsync<Difficulty>(uri + "/api/Insert/InsertADifficulty", difficulty)).IsSuccessStatusCode ? 1 : 0;
        }                                                        

        public async Task<int> InsertAGame(Game game)
        {
            return (await client.PostAsJsonAsync<Game>(uri + "/api/Insert/InsertAGame", game)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAGameForLesson(GameForLesson gameForLesson)
        {
            return (await client.PostAsJsonAsync<GameForLesson>(uri + "/api/Insert/InsertAGameForLesson", gameForLesson)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertALanguage(Language language)
        {
            return (await client.PostAsJsonAsync<Language>(uri + "/api/Insert/InsertALanguage", language)).IsSuccessStatusCode ? 1 : 0;
        }                                                   

        public async Task<int> InsertALesson(Lesson lesson)
        {
            return (await client.PostAsJsonAsync<Lesson>(uri + "/api/Insert/InsertALesson", lesson)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAPerson(Person person)
        {
            return (await client.PostAsJsonAsync<Person>(uri + "/api/Insert/InsertAPerson", person)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAPoints(Points points)
        {
            return (await client.PostAsJsonAsync<Points>(uri + "/api/Insert/InsertAPoints", points)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertARoles(Roles roles)
        {
            return (await client.PostAsJsonAsync<Roles>(uri + "/api/Insert/InsertARoles", roles)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAUser(User user)
        {
            return (await client.PostAsJsonAsync<User>(uri + "/api/Insert/InsertAUser", user)).IsSuccessStatusCode ? 1 : 0;
        }                                                     

        public async Task<int> InsertAUserStatus(UserStatus userStatus)
        {
            return (await client.PostAsJsonAsync<UserStatus>(uri + "/api/Insert/InsertAUserStatus", userStatus)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAWord(Word word)
        {
            return (await client.PostAsJsonAsync<Word>(uri + "/api/Insert/InsertAWord", word)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAWordComp(WordComp wordComp)
        {
            return (await client.PostAsJsonAsync<WordComp>(uri + "/api/Insert/InsertAWordComp", wordComp)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAWordFam(WordFam wordFam)
        {
            return (await client.PostAsJsonAsync<WordFam>(uri + "/api/Insert/InsertAWordFam", wordFam)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Select
        public async Task<AdminList> SelectAllAdmins()
        {
            return await client.GetFromJsonAsync<AdminList>(uri + "/api/Select/AdminSelector");
        }

        public async Task<DifficultyList> SelectAllDifficulties()
        {
            return await client.GetFromJsonAsync<DifficultyList>(uri + "/api/Select/DifficultySelector");
        }

        public async Task<GameForLessonList> SelectAllGameForLessons()
        {
            return await client.GetFromJsonAsync<GameForLessonList>(uri + "/api/Select/GameForLessonSelector");
        }

        public async Task<GameList> SelectAllGames()
        {
            return await client.GetFromJsonAsync<GameList>(uri + "/api/Select/GameSelector");
        }

        public async Task<LanguageList> SelectAllLanguages()
        {
            return await client.GetFromJsonAsync<LanguageList>(uri + "/api/Select/LanguageSelector");
        }

        public async Task<LessonList> SelectAllLessons()
        {
            return await client.GetFromJsonAsync<LessonList>(uri + "/api/Select/LessonSelector");
        }

        public async Task<PersonList> SelectAllPersons()
        {
            return await client.GetFromJsonAsync<PersonList>(uri + "/api/Select/PersonSelector");
        }

        public async Task<PointsList> SelectAllPoints()
        {
            return await client.GetFromJsonAsync<PointsList>(uri + "/api/Select/PointsSelector");
        }

        public async Task<RolesList> SelectAllRoles()
        {
            return await client.GetFromJsonAsync<RolesList>(uri + "/api/Select/RolesSelector");
        }

        public async Task<UserList> SelectAllUsers()
        {
            return await client.GetFromJsonAsync<UserList>(uri + "/api/Select/UserSelector");
        }

        public async Task<UserStatusList> SelectAllUserStatuses()
        {
            return await client.GetFromJsonAsync<UserStatusList>(uri + "/api/Select/UserStatusSelector");
        }

        public async Task<WordCompList> SelectAllWordComps()
        {
            return await client.GetFromJsonAsync<WordCompList>(uri + "/api/Select/WordCompSelector");
        }

        public async Task<WordFamList> SelectAllWordFams()
        {
            return await client.GetFromJsonAsync<WordFamList>(uri + "/api/Select/WordFamSelector");
        }

        public async Task<WordList> SelectAllWords()
        {
            return await client.GetFromJsonAsync<WordList>(uri + "/api/Select/WordSelector");
        }
        #endregion

        #region Update
        public async Task<int> UpdateAAdmin(Admin admin)
        {
            return (await client.PutAsJsonAsync<Admin>(uri + "/api/Update/UpdateAAdmin", admin)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateADifficulty(Difficulty difficulty)
        {
            return (await client.PutAsJsonAsync<Difficulty>(uri + "/api/Update/UpdateADifficulty", difficulty)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAGame(Game game)
        {
            return (await client.PutAsJsonAsync<Game>(uri + "/api/Update/UpdateAGame", game)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAGameForLesson(GameForLesson gameForLesson)
        {
            return (await client.PutAsJsonAsync<GameForLesson>(uri + "/api/Update/UpdateAGameForLesson", gameForLesson)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateALanguage(Language language)
        {
            return (await client.PutAsJsonAsync<Language>(uri + "/api/Update/UpdateALanguage", language)).IsSuccessStatusCode ? 1 : 0;
     
        }

        public async Task<int> UpdateALesson(Lesson lesson)
        {
            return (await client.PutAsJsonAsync<Lesson>(uri + "/api/Update/UpdateALesson", lesson)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAPerson(Person person)
        {
            return (await client.PutAsJsonAsync<Person>(uri + "/api/Update/UpdateAPerson", person)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAPoints(Points points)
        {
            return (await client.PutAsJsonAsync<Points>(uri + "/api/Update/UpdateAPoints", points)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateARoles(Roles roles)
        {
            return (await client.PutAsJsonAsync<Roles>(uri + "/api/Update/UpdateARoles", roles)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAUser(User user)
        {
            return (await client.PutAsJsonAsync<User>(uri + "/api/Update/UpdateAUser", user)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAUserStatus(UserStatus userStatus)
        {
            return (await client.PutAsJsonAsync<UserStatus>(uri + "/api/Update/UpdateAUserStatus", userStatus)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAWord(Word word)
        {
            return (await client.PutAsJsonAsync<Word>(uri + "/api/Update/UpdateAWord", word)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAWordComp(WordComp wordComp)
        {
            return (await client.PutAsJsonAsync<WordComp>(uri + "/api/Update/UpdateAWordComp", wordComp)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAWordFam(WordFam wordFam)
        {
            return (await client.PutAsJsonAsync<WordFam>(uri + "/api/Update/UpdateAWordFam", wordFam)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion
    }
}
