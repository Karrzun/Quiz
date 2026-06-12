using System.Collections.Generic;

namespace SeanWelton.Games.Quiz
{
    public static class QuestionPoolBuilder
    {
        public static List<QuestionSO> BuildQuestionPool(GameModeSO gameMode)
        {
            List<QuestionSO> pool = new();

            foreach (QuestionDatabaseSO database in gameMode.AvailableDatabases)
            {
                if (database == null)
                    continue;

                pool.AddRange(database.Questions);
            }

            return pool;
        }
    }
}