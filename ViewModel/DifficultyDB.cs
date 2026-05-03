using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class DifficultyDB : BaseDB
    {
        public DifficultyList SelectAll()
        {
            command.CommandText = $"SELECT * FROM DifficultyTBL";
            DifficultyList pList = new DifficultyList(base.Select());
            return pList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Difficulty dif = entity as Difficulty;
            dif.Status = reader["status"].ToString();
            base.CreateModel(entity);
            return dif;
        }
        public override BaseEntity NewEntity()
        {
            return new Difficulty();
        }

        
        static private DifficultyList list = new DifficultyList();

        public static Difficulty SelectById(int id)
        {
            DifficultyDB db = new DifficultyDB();
            list = db.SelectAll();

            Difficulty g = list.Find(item => item.Id == id);
            return g;
        }

        //
        private static Dictionary<int, Difficulty> cache;

        public static void WarmCache()
        {
            if (cache != null) return;

            var db = new DifficultyDB();
            var all = db.SelectAll();
            cache = all.ToDictionary(x => x.Id);
        }

        public static Difficulty GetByIdCached(int id)
        {
            return cache[id];
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Difficulty c = entity as Difficulty;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM DifficultyTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Difficulty c = entity as Difficulty;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  DifficultyTBL (status) VALUES (@cstatus)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cstatus", c.Status));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Difficulty c = entity as Difficulty;
            if (c != null)
            {
                string sqlStr = $"UPDATE DifficultyTBL  SET Status=@status WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@status", c.Status));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }


    }
}
