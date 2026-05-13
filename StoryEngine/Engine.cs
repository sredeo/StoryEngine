using System;
using System.Collections.Generic;
using System.Linq;

namespace StoryEngine
{
    public class GameState
    {
        public StoryDefinition Story { get; set; }
        public Dictionary<string, int> Properties { get; set; } = new Dictionary<string, int>();
        public StoryBlock CurrentBlock { get; set; }

        public void Initialize(StoryDefinition story)
        {
            Story = story;
            Properties.Clear();
            foreach (var prop in story.Properties)
            {
                Properties[prop.Key] = prop.Initial;
            }
            CurrentBlock = GetBlock(story.StartBlock);
        }

        public StoryBlock GetBlock(string id)
        {
            return Story.Blocks.FirstOrDefault(b => b.Id == id);
        }

        public StatePropertyDefinition GetPropertyDef(string key)
        {
            return Story.Properties.FirstOrDefault(p => p.Key == key);
        }
    }

    public static class ConditionEvaluator
    {
        public static bool Evaluate(ConditionDefinition condition, GameState state)
        {
            if (condition == null) return true;

            if (condition.Type == "COMPARISON")
            {
                int currentVal = state.Properties.ContainsKey(condition.Property) ? state.Properties[condition.Property] : 0;
                switch (condition.Operator)
                {
                    case ">=": return currentVal >= condition.Value;
                    case "<=": return currentVal <= condition.Value;
                    case ">": return currentVal > condition.Value;
                    case "<": return currentVal < condition.Value;
                    case "==": return currentVal == condition.Value;
                    case "!=": return currentVal != condition.Value;
                    default: return false;
                }
            }
            else if (condition.Type == "AND")
            {
                return condition.Conditions != null && condition.Conditions.All(c => Evaluate(c, state));
            }
            else if (condition.Type == "OR")
            {
                return condition.Conditions != null && condition.Conditions.Any(c => Evaluate(c, state));
            }

            return true;
        }
    }
}