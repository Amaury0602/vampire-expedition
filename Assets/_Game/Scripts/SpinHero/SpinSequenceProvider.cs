using Economy;
using Menus;
using Sequences;
using UnityEngine;

namespace SpinHero
{
    public static class SpinSequenceProvider
    {
        public static Sequence BootSequence(MenuDatabase menuDatabase, Transform menuRoot, int gameSceneBuildIndex, EconomySettings economy)
        {
            Sequence sequence = new Sequence(new LoadLevelContext())
                .Add(new InitInputHandler())
                .Add(new InitEconomyHandler(economy))
                .Add(new InitMenusHandler(menuDatabase, menuRoot))
                .Add(new LoadSceneHandler(gameSceneBuildIndex))
                .Add(new SetActiveSceneHandler())
                .Add(new InitSpinGameHandler());

            return sequence;
        }
    }
}
