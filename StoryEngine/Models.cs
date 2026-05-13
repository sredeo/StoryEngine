using System.Collections.Generic;


namespace StoryEngine
{
    public class StoryDefinition
    {
        public string Title { get; set; } = "Poveste Noua";
        public string StartBlock { get; set; } = "start";
        public List<StatePropertyDefinition> Properties { get; set; } = new List<StatePropertyDefinition>();
        public List<StoryBlock> Blocks { get; set; } = new List<StoryBlock>();
    }

    public class StatePropertyDefinition
    {
        public string Key { get; set; } = "new.property";
        public string HudLabel { get; set; } = "Proprietate";
        public int Min { get; set; } = 0;
        public int Max { get; set; } = 100;
        public int Initial { get; set; } = 50;
        public bool VisibleInHud { get; set; } = true;
        public int HudOrder { get; set; } = 1;
        public string OnMinBlock { get; set; }
        public string OnMaxBlock { get; set; }
    }

    public class StoryBlock
    {
        public string Id { get; set; } = "start";
        public string Text { get; set; } = "Textul povestii aici...";
        public bool IsFinal { get; set; } = false;
        public string BackgroundImage { get; set; }
        public List<DecisionDefinition> Decisions { get; set; } = new List<DecisionDefinition>();
    }

    public class DecisionDefinition
    {
        public string Text { get; set; } = "Alegere";
        public string TargetBlock { get; set; }
        public string Icon { get; set; }
        public ConditionDefinition Condition { get; set; }
        public List<EffectDefinition> Effects { get; set; } = new List<EffectDefinition>();
    }

    public class ConditionDefinition
    {
        public string Type { get; set; } // COMPARISON, AND, OR
        public string Property { get; set; }
        public string Operator { get; set; } // >=, <=, >, <, ==, !=
        public int Value { get; set; }
        public List<ConditionDefinition> Conditions { get; set; } // Pentru AND / OR
    }

    public class EffectDefinition
    {
        public string Type { get; set; } // ADD, SET
        public string Property { get; set; }
        public int Value { get; set; }
    }
}