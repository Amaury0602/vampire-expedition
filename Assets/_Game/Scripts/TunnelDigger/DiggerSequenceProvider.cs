using Economy;
using Menus;
using Sequences;
using UnityEngine;

namespace TunnelDigger
{
    public static class DiggerSequenceProvider
    {
        public static Sequence BootSequence(MenuDatabase menuDatabase, Transform menuRoot, int gameSceneBuildIndex, EconomySettings economy)
        {
            Sequence sequence = new Sequence(new LoadLevelContext())
                .Add(new InitInputHandler())
                .Add(new InitEconomyHandler(economy))
                .Add(new InitMenusHandler(menuDatabase, menuRoot))
                .Add(new LoadSceneHandler(gameSceneBuildIndex))
                .Add(new SetActiveSceneHandler())
                .Add(new InitDiggerGameHandler());

            return sequence;
        }

        public static Sequence RunSequence()
        {
            Sequence sequence = new Sequence()
                .Add(new PrepareRunHandler())
                .Add(new RunHandler())
                .Add(new WaitHandler(1f));

            return sequence;
        }
    }
}
