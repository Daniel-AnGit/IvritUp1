using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class WordFamDB : BaseDB
    {
        public WordFamList SelectAll()
        {
            command.CommandText = $"SELECT * FROM WordFamTBL";
            WordFamList groupList = new WordFamList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            WordFam wf = entity as WordFam;
            wf.Desc = reader["desc"].ToString();
            base.CreateModel(entity);
            return wf;
        }
        public override BaseEntity NewEntity()
        {
            return new WordFam();
        }
        static private WordFamList list = new WordFamList();

        public static WordFam SelectById(int id)
        {
            WordFamDB db = new WordFamDB();
            list = db.SelectAll();

            WordFam g = list.Find(item => item.Id == id);
            return g;
        }

        //

        private static Dictionary<int, WordFam> cache;

        public static void WarmCache()
        {
            if (cache != null) return;

            var db = new WordFamDB();
            var all = db.SelectAll();
            cache = all.ToDictionary(x => x.Id);
        }

        public static WordFam GetByIdCached(int id)
        {
            return cache[id];
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordFam c = entity as WordFam;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM WordFamTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordFam c = entity as WordFam;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  WordFamTBL ([desc]) VALUES (@cdesc)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cdesc", c.Desc));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordFam c = entity as WordFam;
            if (c != null)
            {
                string sqlStr = $"UPDATE WordFamTBL  SET [desc]=@desc WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@desc", c.Desc));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }

           
        }

       
    }
}
