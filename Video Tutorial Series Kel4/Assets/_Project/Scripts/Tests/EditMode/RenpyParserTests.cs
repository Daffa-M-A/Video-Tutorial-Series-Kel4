using NUnit.Framework;

namespace HouseOfSecret.Tests
{
    public class RenpyParserTests
    {
        private const string SampleScript = @"
label start:
    scene ballroom_real with fade
    ""Narasi pembuka.""
    if route == Johan:
        show nora neutral at center with dissolve
        nora ""Jangan percaya bayanganmu.""
    else:
        show johan neutral at left with dissolve
        johan ""Bukan aku targetnya.""
    hide nora with dissolve
    show voss neutral at center
    voss ""Aku di ruang kerjaku."" # contradiction
    menu:
        ""[Logika] Tanyakan cermin"" if has_clue(""Clue_MirrorAngle""):
            add_composure -25
            show voss shocked with shake
            jump next_label
        ""[Empati] Tenangkan Voss"" (empathy=true):
            add_composure -10
            jump next_label
label next_label:
    end_turn
";

        [Test]
        public void Parse_ValidRenpyVnScript_ProducesZeroErrorsAndExpectedCommands()
        {
            var result = RenpyScriptParser.Parse(SampleScript, "test.vn");
            Assert.IsTrue(result.Success, string.Join("\n", result.Errors));
            Assert.IsTrue(result.Script.Labels.ContainsKey("start"));
            Assert.IsTrue(result.Script.Labels.ContainsKey("next_label"));

            var validationErrors = RenpyScriptParser.Validate(result.Script);
            Assert.AreEqual(0, validationErrors.Count, string.Join("\n", validationErrors));
        }

        [Test]
        public void Validate_DetectsMissingJumpTarget()
        {
            string badScript = "label start:\n    jump does_not_exist\n";
            var parsed = RenpyScriptParser.Parse(badScript, "bad.vn");
            var errors = RenpyScriptParser.Validate(parsed.Script);
            Assert.Greater(errors.Count, 0);
        }
    }
}
